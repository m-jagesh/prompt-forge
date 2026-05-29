import { useAuth } from '@core/contexts/AuthContext';
import { getTokenExpiry } from '@core/storage/authStorage';
import { logger } from '@core/utils/logger';
import { useCallback, useEffect, useRef } from 'react';

/**
 * Hook to automatically refresh access token before it expires
 * FEATURE_027: Updated to refresh 2 minutes before expiry with activity tracking
 *
 * Automatically refreshes tokens when:
 * - User is authenticated
 * - Token is within 2 minutes of expiry
 * - User has been active (mouse/keyboard events)
 */
export function useTokenRefresh() {
  const { isAuthenticated, refreshAuth, logout } = useAuth();
  const refreshTimerRef = useRef<NodeJS.Timeout>();
  const isRefreshingRef = useRef(false);
  const lastActivityRef = useRef<number>(Date.now());

  // Track user activity
  const updateActivity = useCallback(() => {
    lastActivityRef.current = Date.now();
  }, []);

  // Set up activity listeners
  useEffect(() => {
    if (!isAuthenticated) {
      return;
    }

    const activityEvents = ['mousedown', 'keydown', 'scroll', 'touchstart', 'click'];
    activityEvents.forEach((event) => {
      window.addEventListener(event, updateActivity, { passive: true });
    });

    return () => {
      activityEvents.forEach((event) => {
        window.removeEventListener(event, updateActivity);
      });
    };
  }, [isAuthenticated, updateActivity]);

  // Check if user has been active in the last 30 minutes
  const isUserActive = useCallback((): boolean => {
    const INACTIVITY_TIMEOUT = 30 * 60 * 1000; // 30 minutes
    const timeSinceActivity = Date.now() - lastActivityRef.current;
    return timeSinceActivity < INACTIVITY_TIMEOUT;
  }, []);

  useEffect(() => {
    if (!isAuthenticated) {
      // Clear any existing timer when not authenticated
      if (refreshTimerRef.current) {
        clearTimeout(refreshTimerRef.current);
        refreshTimerRef.current = undefined;
      }
      isRefreshingRef.current = false;
      return;
    }

    const scheduleRefresh = () => {
      const expiryDate = getTokenExpiry();
      if (!expiryDate) {
        logger.warn('[Token Refresh] No token expiry found in storage');
        return;
      }

      logger.log(
        `[Token Refresh] Current time: ${new Date().toISOString()}, Token expires at: ${expiryDate.toISOString()}`
      );

      const now = new Date();
      const timeUntilExpiry = expiryDate.getTime() - now.getTime();

      // FEATURE_027: Refresh 2 minutes before expiry (120,000 ms)
      const refreshBuffer = 2 * 60 * 1000;
      const refreshTime = timeUntilExpiry - refreshBuffer;

      // Only schedule if there's time left and refresh point is in the future
      if (refreshTime > 0) {
        logger.log(
          `[Token Refresh] Scheduling refresh in ${Math.round(refreshTime / 1000 / 60)} minutes`
        );

        refreshTimerRef.current = setTimeout(async () => {
          // Prevent concurrent refresh requests
          if (isRefreshingRef.current) {
            logger.log('[Token Refresh] Already refreshing, skipping');
            return;
          }

          // Only refresh if user has been active
          const userActive = isUserActive();
          const inactiveMinutes = Math.floor((Date.now() - lastActivityRef.current) / 60000);

          if (!userActive) {
            logger.warn(
              `[Token Refresh] User inactive for ${inactiveMinutes} minutes, skipping auto-refresh. Warning modal will handle expiry.`
            );
            // Don't return - let the warning modal handle it
            // The SessionTimeoutWarning component will show a modal and give user option to extend
            return;
          }

          logger.log(`[Token Refresh] User active (last activity ${inactiveMinutes} minutes ago)`);

          logger.log('[Token Refresh] User active, attempting refresh...');
          isRefreshingRef.current = true;

          try {
            const success = await refreshAuth();

            if (success) {
              logger.log('[Token Refresh] Success, scheduling next refresh');
              // Schedule next refresh after successful refresh
              scheduleRefresh();
            } else {
              logger.log('[Token Refresh] Failed, logging out');
              // Refresh failed, log out user
              await logout();
            }
          } finally {
            isRefreshingRef.current = false;
          }
        }, refreshTime);
      } else if (timeUntilExpiry > 0) {
        // Token is expiring soon (less than 2 minutes), refresh immediately if user is active
        if (isUserActive()) {
          logger.log('[Token Refresh] Token expiring soon and user active, refreshing now');

          if (!isRefreshingRef.current) {
            isRefreshingRef.current = true;
            refreshAuth().then((success) => {
              isRefreshingRef.current = false;
              if (success) {
                scheduleRefresh();
              } else {
                logout();
              }
            });
          }
        } else {
          logger.log('[Token Refresh] Token expiring soon but user inactive, allowing expiry');
        }
      }
    };

    // Initial schedule
    scheduleRefresh();

    // Also check on visibility change (when user returns to tab)
    const handleVisibilityChange = () => {
      if (document.visibilityState === 'visible') {
        logger.log('[Token Refresh] Tab became visible, checking token status');
        const expiryDate = getTokenExpiry();
        if (expiryDate) {
          const timeUntilExpiry = expiryDate.getTime() - new Date().getTime();
          // If token expires soon and user is active, refresh immediately
          if (timeUntilExpiry < 2 * 60 * 1000 && timeUntilExpiry > 0 && isUserActive()) {
            if (!isRefreshingRef.current) {
              isRefreshingRef.current = true;
              refreshAuth().then((success) => {
                isRefreshingRef.current = false;
                if (success) {
                  scheduleRefresh();
                }
              });
            }
          }
        }
      }
    };

    document.addEventListener('visibilitychange', handleVisibilityChange);

    // Cleanup on unmount or when dependencies change
    return () => {
      if (refreshTimerRef.current) {
        clearTimeout(refreshTimerRef.current);
        refreshTimerRef.current = undefined;
      }
      document.removeEventListener('visibilitychange', handleVisibilityChange);
      isRefreshingRef.current = false;
    };
  }, [isAuthenticated, refreshAuth, logout, isUserActive]);
}
