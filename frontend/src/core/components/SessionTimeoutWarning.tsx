/**
 * Session Timeout Warning Modal
 * FEATURE_027: Security Enhancements - Authentication Improvements
 *
 * Shows a warning modal 5 minutes before session expires
 * Allows user to extend session by refreshing token
 */
import { useAuth } from '@core/contexts/AuthContext';
import { getTokenExpiry } from '@core/storage/authStorage';
import { logger } from '@core/utils/logger';
import { Button } from '@shared/ui/button';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@shared/ui/dialog';
import { AlertTriangle, Clock } from 'lucide-react';
import { useCallback, useEffect, useState } from 'react';

export function SessionTimeoutWarning() {
  const { isAuthenticated, refreshAuth, logout } = useAuth();
  const [showWarning, setShowWarning] = useState(false);
  const [timeRemaining, setTimeRemaining] = useState(0);
  const [isExtending, setIsExtending] = useState(false);

  const formatTime = (seconds: number): string => {
    const minutes = Math.floor(seconds / 60);
    const secs = seconds % 60;
    return `${minutes}:${secs.toString().padStart(2, '0')}`;
  };

  const handleExtendSession = async () => {
    setIsExtending(true);
    try {
      const success = await refreshAuth();
      if (success) {
        setShowWarning(false);
        logger.log('[SessionTimeout] Session extended successfully');
      } else {
        // If refresh fails, logout
        await logout();
      }
    } catch (error) {
      logger.error('[SessionTimeout] Failed to extend session:', error);
      await logout();
    } finally {
      setIsExtending(false);
    }
  };

  const handleLogout = async () => {
    setShowWarning(false);
    await logout();
  };

  const checkTokenExpiry = useCallback(() => {
    if (!isAuthenticated) {
      setShowWarning(false);
      return;
    }

    const tokenExpiry = getTokenExpiry();
    if (!tokenExpiry) {
      logger.warn('[SessionTimeoutWarning] No token expiry found');
      return;
    }

    const now = new Date();
    const timeUntilExpiry = tokenExpiry.getTime() - now.getTime();
    const timeUntilExpirySec = Math.floor(timeUntilExpiry / 1000);
    const timeUntilExpiryMin = Math.floor(timeUntilExpirySec / 60);

    // Show warning if 5 minutes or less remaining
    const warningThreshold = 5 * 60; // 5 minutes in seconds

    if (timeUntilExpirySec > 0 && timeUntilExpirySec <= warningThreshold) {
      if (!showWarning) {
        logger.warn(
          `[SessionTimeoutWarning] Token expires in ${timeUntilExpiryMin} minutes, showing warning`
        );
      }
      setShowWarning(true);
      setTimeRemaining(timeUntilExpirySec);
    } else if (timeUntilExpirySec <= 0) {
      // Token expired
      logger.error('[SessionTimeoutWarning] Token expired, logging out');
      setShowWarning(false);
      logout();
    } else {
      if (showWarning) {
        logger.log('[SessionTimeoutWarning] Token no longer in warning window, hiding warning');
      }
      setShowWarning(false);
    }
  }, [isAuthenticated, logout, showWarning]);

  // Check token expiry every 5 seconds (more frequent to catch expiry before API calls do)
  useEffect(() => {
    if (!isAuthenticated) {
      return;
    }

    // Initial check
    checkTokenExpiry();

    // Set up interval - check every 5 seconds instead of 10
    const interval = setInterval(checkTokenExpiry, 5000); // Check every 5 seconds

    return () => clearInterval(interval);
  }, [isAuthenticated, checkTokenExpiry]);

  // Update countdown every second when warning is shown
  useEffect(() => {
    if (!showWarning) {
      return;
    }

    const interval = setInterval(() => {
      setTimeRemaining((prev) => {
        const newTime = prev - 1;
        if (newTime <= 0) {
          // Time's up, logout
          logout();
          return 0;
        }
        return newTime;
      });
    }, 1000);

    return () => clearInterval(interval);
  }, [showWarning, logout]);

  if (!isAuthenticated || !showWarning) {
    return null;
  }

  return (
    <Dialog open={showWarning} onOpenChange={(open) => !open && handleLogout()}>
      <DialogContent className="sm:max-w-[425px]">
        <DialogHeader>
          <div className="flex items-center gap-2">
            <AlertTriangle className="h-6 w-6 text-yellow-500" />
            <DialogTitle>Session Expiring Soon</DialogTitle>
          </div>
          <DialogDescription className="space-y-2 pt-2">
            <div className="flex items-center gap-2 text-base">
              <Clock className="h-5 w-5" />
              <span className="font-mono font-bold text-lg">{formatTime(timeRemaining)}</span>
            </div>
            <p>
              Your session will expire soon for security reasons. Would you like to stay logged in?
            </p>
          </DialogDescription>
        </DialogHeader>

        <DialogFooter className="gap-2 sm:gap-0">
          <Button type="button" variant="outline" onClick={handleLogout} disabled={isExtending}>
            Logout
          </Button>
          <Button type="button" onClick={handleExtendSession} disabled={isExtending}>
            {isExtending ? 'Extending...' : 'Stay Logged In'}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
