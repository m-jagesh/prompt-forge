/**
 * Rate Limit Error Handler
 * FEATURE_027: Handles 429 Too Many Requests errors with exponential backoff
 */

import { logger } from '@core/utils/logger';
import { toast } from '@shared/ui/sonner';
import { AxiosError, AxiosInstance, InternalAxiosRequestConfig } from 'axios';

// ============================================================================
// Types
// ============================================================================

interface RateLimitInfo {
  limit: number;
  remaining: number;
  retryAfter: number;
}

interface RateLimitError {
  error: string;
  message: string;
  retryAfter: number;
  limit: number;
  remaining: number;
}

// ============================================================================
// Rate Limit Tracking
// ============================================================================

const retryCount = new Map<string, number>();
const MAX_RETRIES = 3;
const BASE_DELAY = 1000; // 1 second

/**
 * Extract rate limit information from response headers
 */
export function extractRateLimitInfo(error: AxiosError): RateLimitInfo | null {
  const headers = error.response?.headers;
  if (!headers) return null;

  const limit = parseInt(headers['x-ratelimit-limit'] as string, 10);
  const remaining = parseInt(headers['x-ratelimit-remaining'] as string, 10);
  const retryAfter = parseInt(headers['retry-after'] as string, 10);

  if (isNaN(retryAfter)) return null;

  return {
    limit: isNaN(limit) ? 0 : limit,
    remaining: isNaN(remaining) ? 0 : remaining,
    retryAfter,
  };
}

/**
 * Parse rate limit error from response body
 */
export function parseRateLimitError(error: AxiosError): RateLimitError | null {
  const data = error.response?.data as any;
  if (!data) return null;

  return {
    error: data.error || 'Rate limit exceeded',
    message: data.message || 'Too many requests',
    retryAfter: data.retryAfter || 60,
    limit: data.limit || 0,
    remaining: data.remaining || 0,
  };
}

/**
 * Calculate exponential backoff delay
 */
function calculateBackoffDelay(attempt: number, retryAfter?: number): number {
  if (retryAfter) {
    return retryAfter * 1000; // Convert seconds to milliseconds
  }

  // Exponential backoff: 1s, 2s, 4s, 8s, etc.
  return Math.min(BASE_DELAY * Math.pow(2, attempt), 30000); // Max 30 seconds
}

/**
 * Get request key for tracking retries
 */
function getRequestKey(config: InternalAxiosRequestConfig): string {
  return `${config.method}:${config.url}`;
}

/**
 * Sleep for specified milliseconds
 */
function sleep(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms));
}

/**
 * Show rate limit toast notification
 */
function showRateLimitToast(message: string, retryAfter: number) {
  const retryTime =
    retryAfter > 60
      ? `${Math.ceil(retryAfter / 60)} minute${retryAfter > 120 ? 's' : ''}`
      : `${retryAfter} second${retryAfter !== 1 ? 's' : ''}`;

  toast.error(`Rate Limit Exceeded: ${message || `Please try again in ${retryTime}.`}`, {
    duration: Math.min(retryAfter * 1000, 5000), // Show toast for duration or 5s max
  });
}

// ============================================================================
// Rate Limit Interceptor
// ============================================================================

/**
 * Add rate limit handling interceptor to Axios instance
 */
export function addRateLimitInterceptor(client: AxiosInstance): void {
  client.interceptors.response.use(
    // Success response - pass through
    (response) => response,

    // Error response - handle 429
    async (error: AxiosError) => {
      const config = error.config;

      // Check if it's a 429 error
      if (error.response?.status !== 429 || !config) {
        return Promise.reject(error);
      }

      // Extract rate limit info
      const rateLimitInfo = extractRateLimitInfo(error);
      const rateLimitError = parseRateLimitError(error);
      const retryAfter = rateLimitInfo?.retryAfter || rateLimitError?.retryAfter || 60;

      // Get request key and retry count
      const requestKey = getRequestKey(config);
      const currentRetryCount = retryCount.get(requestKey) || 0;

      // Check if we should retry
      if (currentRetryCount >= MAX_RETRIES) {
        // Max retries exceeded - show error and reject
        logger.warn(`[RateLimit] Max retries (${MAX_RETRIES}) exceeded for ${requestKey}`);

        showRateLimitToast(
          rateLimitError?.message || 'Too many requests. Please try again later.',
          retryAfter
        );

        // Clear retry count
        retryCount.delete(requestKey);

        return Promise.reject(error);
      }

      // Calculate delay with exponential backoff
      const delay = calculateBackoffDelay(currentRetryCount, retryAfter);

      // Log retry attempt
      logger.log(
        `[RateLimit] Request rate limited (${requestKey}). Retrying in ${delay}ms (attempt ${currentRetryCount + 1}/${MAX_RETRIES})`
      );

      // Show toast notification (only on first retry)
      if (currentRetryCount === 0) {
        showRateLimitToast(
          rateLimitError?.message || 'Request rate limited. Retrying automatically...',
          Math.ceil(delay / 1000)
        );
      }

      // Increment retry count
      retryCount.set(requestKey, currentRetryCount + 1);

      // Wait for delay
      await sleep(delay);

      // Clear retry count on successful retry
      try {
        const response = await client.request(config);
        retryCount.delete(requestKey);
        return response;
      } catch (retryError) {
        // If retry also fails with 429, let interceptor handle it again
        if ((retryError as AxiosError).response?.status === 429) {
          return Promise.reject(retryError);
        }

        // Different error - clear retry count and reject
        retryCount.delete(requestKey);
        return Promise.reject(retryError);
      }
    }
  );
}

// ============================================================================
// Manual Retry Function
// ============================================================================

/**
 * Manually retry a request after rate limit
 * Useful for user-initiated retries
 */
export async function retryAfterRateLimit<T>(
  requestFn: () => Promise<T>,
  retryAfter: number = 5
): Promise<T> {
  const delay = retryAfter * 1000;

  logger.log(`[RateLimit] Waiting ${retryAfter}s before retrying request...`);

  // Show toast
  toast.info(`Retrying request in ${retryAfter} seconds...`, {
    duration: delay,
  });

  await sleep(delay);

  return requestFn();
}

// ============================================================================
// Utility Functions
// ============================================================================

/**
 * Check if error is a rate limit error (429)
 */
export function isRateLimitError(error: unknown): boolean {
  return (error as AxiosError)?.response?.status === 429;
}

/**
 * Get remaining requests from response headers
 */
export function getRemainingRequests(headers: Record<string, string>): number | null {
  const remaining = headers['x-ratelimit-remaining'];
  if (!remaining) return null;

  const value = parseInt(remaining, 10);
  return isNaN(value) ? null : value;
}

/**
 * Get rate limit from response headers
 */
export function getRateLimit(headers: Record<string, string>): number | null {
  const limit = headers['x-ratelimit-limit'];
  if (!limit) return null;

  const value = parseInt(limit, 10);
  return isNaN(value) ? null : value;
}

/**
 * Check if user is approaching rate limit (< 20% remaining)
 */
export function isApproachingRateLimit(headers: Record<string, string>): boolean {
  const limit = getRateLimit(headers);
  const remaining = getRemainingRequests(headers);

  if (limit === null || remaining === null) return false;

  const percentageRemaining = (remaining / limit) * 100;
  return percentageRemaining < 20;
}
