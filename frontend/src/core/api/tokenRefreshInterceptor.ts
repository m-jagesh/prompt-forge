/**
 * Token Refresh Interceptor
 * FEATURE_027: Security Enhancements - Authentication Improvements
 * SECURITY FIX (CRITICAL-001): Updated to use secure storage
 *
 * Automatically handles 401 errors by:
 * 1. Detecting 401 responses
 * 2. Attempting token refresh
 * 3. Retrying original request with new token
 * 4. Redirecting to login on refresh failure
 */
import { clearAuthData, setAuthData } from '@core/storage/authStorage';
import { logger } from '@core/utils/logger';
import { AxiosError, AxiosInstance, InternalAxiosRequestConfig } from 'axios';
import { refreshToken } from './auth';

let isRefreshing = false;
let refreshPromise: Promise<string | null> | null = null;

/**
 * Queue of failed requests waiting for token refresh
 */
const failedQueue: Array<{
  resolve: (value: string) => void;
  reject: (error: any) => void;
}> = [];

/**
 * Process queued requests after token refresh
 */
function processQueue(error: any, token: string | null = null) {
  failedQueue.forEach((promise) => {
    if (error) {
      promise.reject(error);
    } else if (token) {
      promise.resolve(token);
    }
  });

  failedQueue.length = 0;
}

/**
 * Add token refresh interceptor to axios client
 */
export function addTokenRefreshInterceptor(client: AxiosInstance) {
  client.interceptors.response.use(
    (response) => response,
    async (error: AxiosError) => {
      const originalRequest = error.config as InternalAxiosRequestConfig & { _retry?: boolean };

      // Only handle 401 errors
      if (error.response?.status !== 401) {
        return Promise.reject(error);
      }

      logger.warn('[TokenRefresh] 401 Unauthorized detected', {
        url: originalRequest.url,
        method: originalRequest.method,
        timestamp: new Date().toISOString(),
      });

      // Don't retry auth endpoints
      if (
        originalRequest.url?.includes('/auth/login') ||
        originalRequest.url?.includes('/auth/refresh') ||
        originalRequest.url?.includes('/auth/register')
      ) {
        logger.warn('[TokenRefresh] 401 on auth endpoint, not retrying');
        return Promise.reject(error);
      }

      // Prevent infinite retry loop
      if (originalRequest._retry) {
        logger.error('[TokenRefresh] Retry failed after refresh attempt, redirecting to login', {
          url: originalRequest.url,
          status: error.response?.status,
          message: error.message,
        });

        // Clear auth state using secure storage
        clearAuthData();

        // Redirect to login
        window.location.href =
          '/auth/login?returnUrl=' + encodeURIComponent(window.location.pathname);

        return Promise.reject(error);
      }

      originalRequest._retry = true;

      // If already refreshing, queue this request
      if (isRefreshing) {
        return new Promise((resolve, reject) => {
          failedQueue.push({ resolve, reject });
        })
          .then((token) => {
            originalRequest.headers.set('Authorization', `Bearer ${token}`);
            return client(originalRequest);
          })
          .catch((err) => {
            return Promise.reject(err);
          });
      }

      logger.log('[TokenRefresh] Token expired, attempting refresh...', {
        url: originalRequest.url,
        hasRefreshCookie: document.cookie.includes('refreshToken'),
      });
      isRefreshing = true;

      // Create refresh promise if it doesn't exist
      if (!refreshPromise) {
        refreshPromise = (async () => {
          try {
            logger.log('[TokenRefresh] Calling refresh token API...');
            const response = await refreshToken();

            // Store new token using secure storage
            setAuthData({
              accessToken: response.accessToken,
              expiresAt: response.expiresAt,
              user: response.user,
            });

            logger.log('[TokenRefresh] Token refreshed successfully');

            // Process queued requests with new token
            processQueue(null, response.accessToken);

            return response.accessToken;
          } catch (refreshError: any) {
            logger.error('[TokenRefresh] Refresh failed - logging out user', {
              error: refreshError?.message || 'Unknown error',
              status: refreshError?.response?.status,
              data: refreshError?.response?.data,
              hasRefreshCookie: document.cookie.includes('refreshToken'),
              timestamp: new Date().toISOString(),
            });

            // Clear auth state using secure storage
            clearAuthData();

            // Process queued requests with error
            processQueue(refreshError, null);

            // Redirect to login
            window.location.href =
              '/auth/login?returnUrl=' + encodeURIComponent(window.location.pathname);

            return null;
          } finally {
            isRefreshing = false;
            refreshPromise = null;
          }
        })();
      }

      try {
        const token = await refreshPromise;

        if (token) {
          // Retry original request with new token
          originalRequest.headers.set('Authorization', `Bearer ${token}`);
          return client(originalRequest);
        } else {
          return Promise.reject(error);
        }
      } catch (refreshError) {
        return Promise.reject(refreshError);
      }
    }
  );
}

/**
 * Reset the refresh state (for testing)
 */
export function resetRefreshState() {
  isRefreshing = false;
  refreshPromise = null;
  failedQueue.length = 0;
}
