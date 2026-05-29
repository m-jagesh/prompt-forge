/**
 * React Hook for Rate Limit Status
 * FEATURE_027: Track rate limit headers and warn users
 */

import { apiClient } from '@core/api/client';
import { AxiosResponse } from 'axios';
import { useEffect, useState } from 'react';

// ============================================================================
// Types
// ============================================================================

export interface RateLimitStatus {
  limit: number | null;
  remaining: number | null;
  isApproaching: boolean;
  percentageRemaining: number | null;
}

// ============================================================================
// Hook
// ============================================================================

/**
 * Hook to track rate limit status from API responses
 * Monitors X-RateLimit-* headers and provides warnings
 */
export function useRateLimitStatus() {
  const [status, setStatus] = useState<RateLimitStatus>({
    limit: null,
    remaining: null,
    isApproaching: false,
    percentageRemaining: null,
  });

  useEffect(() => {
    // Add response interceptor to track rate limit headers
    const interceptor = apiClient.interceptors.response.use(
      (response: AxiosResponse) => {
        updateStatus(response.headers as Record<string, string>);
        return response;
      },
      (error) => {
        // Also check error response headers
        if (error.response?.headers) {
          updateStatus(error.response.headers as Record<string, string>);
        }
        return Promise.reject(error);
      }
    );

    // Cleanup
    return () => {
      apiClient.interceptors.response.eject(interceptor);
    };
  }, []);

  function updateStatus(headers: Record<string, string>) {
    const limitHeader = headers['x-ratelimit-limit'];
    const remainingHeader = headers['x-ratelimit-remaining'];

    if (!limitHeader || !remainingHeader) {
      return; // No rate limit headers present
    }

    const limit = parseInt(limitHeader, 10);
    const remaining = parseInt(remainingHeader, 10);

    if (isNaN(limit) || isNaN(remaining)) {
      return; // Invalid headers
    }

    const percentageRemaining = (remaining / limit) * 100;
    const isApproaching = percentageRemaining < 20; // Warn when < 20%

    setStatus({
      limit,
      remaining,
      isApproaching,
      percentageRemaining,
    });
  }

  return status;
}
