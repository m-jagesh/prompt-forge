/**
 * Axios API client with session management and error handling
 * Updated for v2 API
 * SECURITY ENHANCEMENT: Updated to use secure token storage
 */
import { ApiError, ProblemDetails } from '@/features/shared/types';
import { getAccessToken } from '@core/storage/authStorage';
import { getOrCreateSessionId } from '@core/storage/session';
import { logger } from '@core/utils/logger';
import axios, { AxiosError, AxiosInstance, AxiosResponse, InternalAxiosRequestConfig } from 'axios';
import { getCsrfToken } from './csrfToken';
import { addRateLimitInterceptor } from './rateLimitHandler';
import { addTokenRefreshInterceptor } from './tokenRefreshInterceptor';

// ============================================================================
// Configuration
// ============================================================================

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5118/api/v2';
const SESSION_STORAGE_KEY = 'promptvault_session_id';

// ============================================================================
// Session Management (Re-exported from storage module)
// ============================================================================

/**
 * Get or create session ID from localStorage
 * @deprecated Use getOrCreateSessionId from @core/storage/session instead
 */
export function getSessionId(): string {
  return getOrCreateSessionId();
}

/**
 * Clear current session (for logout/reset)
 * @deprecated Import from @core/storage/session instead
 */
export function clearSession(): void {
  localStorage.removeItem(SESSION_STORAGE_KEY);
}

/**
 * Check if user has an active session
 * @deprecated Import hasSession from @core/storage/session instead
 */
export function hasActiveSession(): boolean {
  return !!localStorage.getItem(SESSION_STORAGE_KEY);
}

// ============================================================================
// Axios Instance Configuration
// ============================================================================

/**
 * Create configured Axios instance
 */
function createApiClient(): AxiosInstance {
  const client = axios.create({
    baseURL: API_BASE_URL,
    timeout: 30000, // 30 seconds
    headers: {
      'Content-Type': 'application/json',
    },
    withCredentials: true, // Enable cookies for refresh token
  });

  // Request interceptor: Add session ID and access token headers
  client.interceptors.request.use(
    async (config: InternalAxiosRequestConfig) => {
      // Always add session ID header for v2 API
      const sessionId = getOrCreateSessionId();
      config.headers.set('X-Session-Id', sessionId);

      // Add Authorization header if access token exists (from secure storage)
      const accessToken = getAccessToken();
      if (accessToken) {
        config.headers.set('Authorization', `Bearer ${accessToken}`);
      }

      // SECURITY (MEDIUM-002): Add CSRF token for mutation requests - STRICT MODE
      // Fail the request if CSRF token is unavailable for mutations
      // EXCEPTION: Skip CSRF for auth endpoints (login, register, refresh, logout)
      const isAuthEndpoint =
        config.url?.includes('/auth/login') ||
        config.url?.includes('/auth/register') ||
        config.url?.includes('/auth/refresh') ||
        config.url?.includes('/auth/logout') ||
        config.url?.includes('/auth/verify-email') ||
        config.url?.includes('/auth/resend-verification');

      if (
        config.method &&
        ['post', 'put', 'patch', 'delete'].includes(config.method.toLowerCase()) &&
        !isAuthEndpoint
      ) {
        try {
          const csrfToken = await getCsrfToken();
          if (!csrfToken) {
            logger.error('[API] CSRF token unavailable - blocking mutation request');
            throw new Error('CSRF token is required for this operation');
          }
          config.headers.set('X-CSRF-TOKEN', csrfToken);
          logger.log('[API] CSRF token added to request');
        } catch (error) {
          logger.error('[API] Failed to get CSRF token - blocking request:', error);
          // SECURITY: Block the request instead of allowing it to proceed
          return Promise.reject(
            new Error('CSRF token validation failed. Please refresh the page and try again.')
          );
        }
      }

      // Log request in development
      logger.log(`[API] ${config.method?.toUpperCase()} ${config.url}`, {
        params: config.params,
        data: config.data,
        sessionId,
      });

      return config;
    },
    (error) => {
      logger.error('[API] Request error:', error);
      return Promise.reject(error);
    }
  );

  // Response interceptor: Handle errors and extract data
  client.interceptors.response.use(
    (response: AxiosResponse) => {
      // Log response in development
      logger.log(`[API] Response ${response.status} from ${response.config.url}`, response.data);

      return response;
    },
    (error: AxiosError<ProblemDetails>) => {
      // Log error in development
      logger.error('[API] Response error:', {
        status: error.response?.status,
        url: error.config?.url,
        data: error.response?.data,
      });

      // Convert Axios error to ApiError
      if (error.response) {
        // Server responded with error status
        const problemDetails = error.response.data || {
          title: 'An error occurred',
          status: error.response.status,
          detail: error.message,
        };

        throw new ApiError(error.response.status, problemDetails, error);
      } else if (error.request) {
        // Request was made but no response received
        throw new ApiError(
          0,
          {
            title: 'Network Error',
            status: 0,
            detail: 'Unable to reach the server. Please check your internet connection.',
          },
          error
        );
      } else {
        // Something else happened
        throw new ApiError(
          0,
          {
            title: 'Request Error',
            status: 0,
            detail: error.message,
          },
          error
        );
      }
    }
  );

  return client;
}

// ============================================================================
// Singleton API Client
// ============================================================================

export const apiClient = createApiClient();

// FEATURE_027: Add rate limit interceptor (Nov 15, 2025)
addRateLimitInterceptor(apiClient);

// FEATURE_027: Add token refresh interceptor (Nov 15, 2025)
addTokenRefreshInterceptor(apiClient);

// ============================================================================
// Helper Functions
// ============================================================================

/**
 * Build query string from params object
 */
export function buildQueryString(params: Record<string, any>): string {
  const searchParams = new URLSearchParams();

  Object.entries(params).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') {
      if (Array.isArray(value)) {
        value.forEach((item) => searchParams.append(key, String(item)));
      } else {
        searchParams.append(key, String(value));
      }
    }
  });

  const queryString = searchParams.toString();
  return queryString ? `?${queryString}` : '';
}

/**
 * Check if error is an ApiError
 */
export function isApiError(error: unknown): error is ApiError {
  return error instanceof ApiError;
}

/**
 * Extract error message from unknown error
 */
export function getErrorMessage(error: unknown): string {
  if (isApiError(error)) {
    return error.problemDetails.detail || error.problemDetails.title;
  }

  if (error instanceof Error) {
    return error.message;
  }

  return 'An unexpected error occurred';
}
