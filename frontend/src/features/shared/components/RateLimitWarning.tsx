/**
 * Rate Limit Warning Component
 * FEATURE_027: Shows warning when user is approaching rate limit
 */

import { useRateLimitStatus } from '@core/hooks/useRateLimitStatus';
import { AlertTriangle, Clock } from '@shared/icons';
import { Alert, AlertDescription, AlertTitle } from '@shared/ui/alert';
import { Badge } from '@shared/ui/badge';
import { Progress } from '@shared/ui/progress';

export function RateLimitWarning() {
  const status = useRateLimitStatus();

  // Don't show if no rate limit info or not approaching limit
  if (!status.isApproaching || status.remaining === null || status.limit === null) {
    return null;
  }

  const percentageRemaining = status.percentageRemaining || 0;
  const isUrgent = percentageRemaining < 10; // Red warning for < 10%

  return (
    <Alert variant={isUrgent ? 'destructive' : 'default'} className="mb-4 border-2">
      <AlertTriangle className="h-4 w-4" />
      <AlertTitle className="flex items-center justify-between">
        <span>Rate Limit Warning</span>
        <Badge variant={isUrgent ? 'destructive' : 'secondary'}>
          {status.remaining}/{status.limit} requests remaining
        </Badge>
      </AlertTitle>
      <AlertDescription className="space-y-3">
        <p className="text-sm">
          You are approaching your rate limit.
          {isUrgent ? ' Please slow down your requests to avoid being temporarily blocked.' : ''}
        </p>

        <div className="space-y-2">
          <div className="flex items-center justify-between text-xs">
            <span className="flex items-center gap-1">
              <Clock className="h-3 w-3" />
              Resets in ~1 minute
            </span>
            <span className="font-medium">{percentageRemaining.toFixed(0)}% remaining</span>
          </div>

          <Progress
            value={percentageRemaining}
            className={`h-2 ${isUrgent ? '[&>div]:bg-destructive' : '[&>div]:bg-yellow-500'}`}
          />
        </div>

        <p className="text-xs text-muted-foreground">
          Tip: Wait a moment between requests to stay within limits.
        </p>
      </AlertDescription>
    </Alert>
  );
}
