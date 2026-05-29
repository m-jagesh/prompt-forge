/**
 * AccountRestorationBanner Component
 * FEATURE_026: Show restoration banner for deleted accounts
 */

import { getAccountDeletionStatus, restoreAccount } from '@core/api/account';
import { useAuth } from '@core/contexts/AuthContext';
import { toast } from '@shared/hooks/use-toast';
import { AlertTriangle, Loader2, RefreshCw } from '@shared/icons';
import { Alert, AlertDescription, AlertTitle } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { useMutation, useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';

/**
 * Banner shown when user logs in with a deleted account
 * Shows countdown and restore option
 * Only fetches when user is authenticated
 */
export function AccountRestorationBanner() {
  const navigate = useNavigate();
  const [dismissed, setDismissed] = useState(false);
  const { isAuthenticated } = useAuth();

  const { data: status, isLoading } = useQuery({
    queryKey: ['account-deletion-status'],
    queryFn: getAccountDeletionStatus,
    enabled: isAuthenticated, // Only fetch when user is authenticated
    retry: 1,
  });

  const { mutate: restore, isPending } = useMutation({
    mutationFn: restoreAccount,
    onSuccess: () => {
      toast({
        title: 'Account Restored',
        description: 'Your account has been successfully restored!',
      });
      setDismissed(true);
      // Refresh the page to update user state
      setTimeout(() => {
        window.location.reload();
      }, 1000);
    },
    onError: (error: any) => {
      toast({
        title: 'Error',
        description:
          error.response?.data?.message || 'Failed to restore account. Please try again.',
        variant: 'destructive',
      });
    },
  });

  // Don't show if loading, not deleted, or dismissed
  if (isLoading || !status?.isDeleted || dismissed) {
    return null;
  }

  const daysRemaining = status.daysRemaining ?? 0;
  const isUrgent = daysRemaining <= 7;

  return (
    <Alert
      className={`mb-4 ${isUrgent ? 'border-destructive bg-destructive/10' : 'border-orange-500 bg-orange-50 dark:bg-orange-950'}`}
    >
      <AlertTriangle
        className={isUrgent ? 'h-5 w-5 text-destructive' : 'h-5 w-5 text-orange-500'}
      />
      <AlertTitle className="font-bold">
        {isUrgent ? '⚠️ Account Deletion Imminent' : 'Account Scheduled for Deletion'}
      </AlertTitle>
      <AlertDescription className="mt-2 space-y-3">
        <p>
          Your account is scheduled for permanent deletion.{' '}
          {daysRemaining > 0 ? (
            <>
              You have{' '}
              <span className="font-bold">
                {daysRemaining} {daysRemaining === 1 ? 'day' : 'days'}
              </span>{' '}
              remaining to restore it.
            </>
          ) : (
            <span className="font-bold text-destructive">
              Your account will be permanently deleted today.
            </span>
          )}
        </p>

        <div className="flex flex-wrap gap-2">
          <Button
            size="sm"
            onClick={() => restore()}
            disabled={isPending}
            className="bg-primary hover:bg-primary/90"
          >
            {isPending ? (
              <>
                <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                Restoring...
              </>
            ) : (
              <>
                <RefreshCw className="mr-2 h-4 w-4" />
                Restore My Account
              </>
            )}
          </Button>

          <Button
            size="sm"
            variant="outline"
            onClick={() => setDismissed(true)}
            disabled={isPending}
          >
            Dismiss
          </Button>
        </div>

        <p className="text-xs text-muted-foreground">
          After the grace period expires, your personal information will be permanently removed and
          cannot be recovered.
        </p>
      </AlertDescription>
    </Alert>
  );
}
