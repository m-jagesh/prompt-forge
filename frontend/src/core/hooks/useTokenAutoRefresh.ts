import { useAuth } from '@core/contexts/AuthContext';
import { logger } from '@core/utils/logger';
import { useCallback, useEffect, useRef } from 'react';

/**
 * Auto-refresh hook for token management
 * FEATURE_027: Security Enhancements - Authentication Improvements
 *
 * Features:
 * - Auto-refreshes token 2 minutes before expiry
 * - Handles concurrent refresh requests
 * - Cleans up timers on unmount
 * - Logs out on refresh failure
 */
export function useTokenAutoRefresh() {
  const { isAuthenticated, refreshAuth, logout } = useAuth();
  const refreshTimerRef = useRef<NodeJS.Timeout | null>(null);
  const isRefreshingRef = useRef(false);

  const scheduleRefresh = useCallback(() => {
    // Clear any existing timer
    if (refreshTimerRef.current) {
      clearTimeout(refreshTimerRef.current);
      refreshTimerRef.current = null;
    }

    const tokenExpiry = localStorage.getItem('tokenExpiry');
    if (!tokenExpiry) {
      return;
    }

    const expiryDate = new Date(tokenExpiry);
    const now = new Date();
    const timeUntilExpiry = expiryDate.getTime() - now.getTime();

    // Refresh 2 minutes before expiry (120,000 ms)
    const refreshBuffer = 2 * 60 * 1000;
    const refreshTime = timeUntilExpiry - refreshBuffer;

    // Only schedule if there's time left and refresh point is in the future
    if (refreshTime > 0) {
      logger.log(
        `[TokenAutoRefresh] Scheduling refresh in ${Math.round(refreshTime / 1000 / 60)} minutes`
      );

      refreshTimerRef.current = setTimeout(async () => {
        // Prevent concurrent refresh requests
        if (isRefreshingRef.current) {
          logger.log('[TokenAutoRefresh] Refresh already in progress, skipping');
          return;
        }

        logger.log('[TokenAutoRefresh] Refreshing token...');
        isRefreshingRef.current = true;

        try {
          const success = await refreshAuth();

          if (success) {
            logger.log('[TokenAutoRefresh] Token refreshed successfully');
            // Schedule next refresh
            scheduleRefresh();
          } else {
            logger.error('[TokenAutoRefresh] Token refresh failed, logging out');
            await logout();
          }
        } catch (error) {
          logger.error('[TokenAutoRefresh] Token refresh error:', error);
          await logout();
        } finally {
          isRefreshingRef.current = false;
        }
      }, refreshTime);
    } else if (timeUntilExpiry > 0) {
      // Token expiring soon, refresh immediately
      logger.log('[TokenAutoRefresh] Token expiring soon, refreshing immediately');

      setTimeout(async () => {
        if (!isRefreshingRef.current) {
          isRefreshingRef.current = true;
          try {
            const success = await refreshAuth();
            if (!success) {
              await logout();
            } else {
              scheduleRefresh();
            }
          } catch (error) {
            logger.error('[TokenAutoRefresh] Immediate refresh error:', error);
            await logout();
          } finally {
            isRefreshingRef.current = false;
          }
        }
      }, 0);
    }
  }, [refreshAuth, logout]);

  useEffect(() => {
    if (!isAuthenticated) {
      // Clear timer when not authenticated
      if (refreshTimerRef.current) {
        clearTimeout(refreshTimerRef.current);
        refreshTimerRef.current = null;
      }
      isRefreshingRef.current = false;
      return;
    }

    // Schedule initial refresh
    scheduleRefresh();

    // Cleanup on unmount or when dependencies change
    return () => {
      if (refreshTimerRef.current) {
        clearTimeout(refreshTimerRef.current);
        refreshTimerRef.current = null;
      }
      isRefreshingRef.current = false;
    };
  }, [isAuthenticated, scheduleRefresh]);

  // Return function to manually trigger refresh if needed
  return {
    scheduleRefresh,
    isRefreshing: isRefreshingRef.current,
  };
}
