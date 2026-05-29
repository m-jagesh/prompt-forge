import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { AlertCircle, ArrowRight, CheckCircle } from '@shared/icons';
import { Link } from 'react-router-dom';

interface ModerationQueueCardProps {
  pendingCount: number;
  resolvedCount: number;
  isLoading?: boolean;
}

export function ModerationQueueCard({
  pendingCount,
  resolvedCount,
  isLoading,
}: ModerationQueueCardProps) {
  if (isLoading) {
    return (
      <div className="p-6 border border-border rounded-lg">
        <div className="flex items-center gap-3 mb-4">
          <div className="w-10 h-10 bg-muted rounded-lg animate-pulse" />
          <div className="flex-1 space-y-2">
            <div className="h-5 bg-muted rounded animate-pulse w-1/3" />
            <div className="h-4 bg-muted rounded animate-pulse w-2/3" />
          </div>
        </div>
      </div>
    );
  }

  const hasPendingFlags = pendingCount > 0;

  return (
    <div>
      <h2 className="text-xl font-semibold mb-4 text-foreground">Moderation Queue</h2>

      {hasPendingFlags ? (
        <div className="p-6 border border-orange-500/30 bg-orange-500/5 rounded-lg">
          <div className="flex items-start gap-4 mb-4">
            <AlertCircle className="h-6 w-6 text-orange-600 flex-shrink-0 mt-1" />
            <div className="flex-1">
              <h3 className="text-lg font-semibold text-foreground mb-1">
                {pendingCount} {pendingCount === 1 ? 'Flag' : 'Flags'} Pending Review
              </h3>
              <p className="text-sm text-muted-foreground">
                Content flagged for review requires your attention
              </p>
            </div>
            <Badge variant="destructive" className="text-lg px-3 py-1">
              {pendingCount}
            </Badge>
          </div>
          <Link to="/admin/moderation">
            <Button variant="default" className="w-full" size="lg">
              Review Pending Flags
              <ArrowRight className="h-4 w-4 ml-2" />
            </Button>
          </Link>
        </div>
      ) : (
        <div className="p-6 border border-green-500/30 bg-green-500/5 rounded-lg text-center">
          <CheckCircle className="h-12 w-12 text-green-600 mx-auto mb-3" />
          <h3 className="text-lg font-semibold text-foreground mb-1">All Clear! ✅</h3>
          <p className="text-sm text-muted-foreground mb-4">
            No pending flags. The moderation queue is empty. Great job!
          </p>
          {resolvedCount > 0 && (
            <p className="text-xs text-muted-foreground mb-4">
              You've resolved {resolvedCount} {resolvedCount === 1 ? 'flag' : 'flags'}
            </p>
          )}
          <Link to="/admin/moderation">
            <Button variant="outline" size="sm">
              View Moderation History
              <ArrowRight className="h-3 w-3 ml-2" />
            </Button>
          </Link>
        </div>
      )}
    </div>
  );
}
