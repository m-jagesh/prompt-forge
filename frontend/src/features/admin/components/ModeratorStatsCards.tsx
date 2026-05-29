/**
 * ModeratorStatsCards Component
 * Displays aggregate moderator statistics in horizontal bar format
 */

import type { ModeratorDashboardStatsResponse } from '@core/api/types.generated';
import { Skeleton } from '@shared/ui/skeleton';
import { CheckCircle, Clock, Shield, ShieldAlert } from '@shared/icons';

export interface ModeratorStatsCardsProps {
  /** Moderator statistics data */
  stats: ModeratorDashboardStatsResponse | undefined;
  /** Whether stats are loading */
  isLoading: boolean;
}

/**
 * ModeratorStatsCards - Displays stats in a horizontal bar format
 * Following Modern Minimal Design pattern (similar to rating stats bar)
 */
export function ModeratorStatsCards({ stats, isLoading }: ModeratorStatsCardsProps) {
  if (isLoading) {
    return (
      <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
        <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
          <Skeleton className="h-16 w-full" />
          <Skeleton className="h-16 w-full" />
          <Skeleton className="h-16 w-full" />
          <Skeleton className="h-16 w-full" />
        </div>
      </div>
    );
  }

  // Format average response time
  const avgResponseTime = stats?.averageResponseTimeHours
    ? `${stats.averageResponseTimeHours.toFixed(1)}h`
    : 'N/A';

  // Get top performer name
  const topPerformerName = stats?.topPerformer?.userName || 'N/A';
  const topPerformerCount = stats?.topPerformer?.flagsReviewed || 0;

  return (
    <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
      <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
        {/* Total Moderators */}
        <div className="flex flex-col">
          <div className="flex items-center gap-2 mb-2">
            <div className="h-8 w-8 rounded-lg bg-blue-500/10 flex items-center justify-center">
              <Shield className="h-4 w-4 text-blue-600 dark:text-blue-400" />
            </div>
            <p className="text-sm font-medium text-muted-foreground">Total Moderators</p>
          </div>
          <div className="flex items-baseline gap-2">
            <span className="text-3xl font-bold">{stats?.totalModerators || 0}</span>
            <span className="text-xs text-muted-foreground">active</span>
          </div>
        </div>

        {/* Flags Reviewed */}
        <div className="flex flex-col">
          <div className="flex items-center gap-2 mb-2">
            <div className="h-8 w-8 rounded-lg bg-green-500/10 flex items-center justify-center">
              <CheckCircle className="h-4 w-4 text-green-600 dark:text-green-400" />
            </div>
            <p className="text-sm font-medium text-muted-foreground">Flags Reviewed</p>
          </div>
          <div className="flex items-baseline gap-2">
            <span className="text-3xl font-bold">{stats?.totalFlagsReviewed || 0}</span>
            <span className="text-xs text-muted-foreground">last 30 days</span>
          </div>
        </div>

        {/* Average Response Time */}
        <div className="flex flex-col">
          <div className="flex items-center gap-2 mb-2">
            <div className="h-8 w-8 rounded-lg bg-orange-500/10 flex items-center justify-center">
              <Clock className="h-4 w-4 text-orange-600 dark:text-orange-400" />
            </div>
            <p className="text-sm font-medium text-muted-foreground">Avg Response Time</p>
          </div>
          <div className="flex items-baseline gap-2">
            <span className="text-3xl font-bold">{avgResponseTime}</span>
            <span className="text-xs text-muted-foreground">to review</span>
          </div>
        </div>

        {/* Top Performer */}
        <div className="flex flex-col">
          <div className="flex items-center gap-2 mb-2">
            <div className="h-8 w-8 rounded-lg bg-purple-500/10 flex items-center justify-center">
              <ShieldAlert className="h-4 w-4 text-purple-600 dark:text-purple-400" />
            </div>
            <p className="text-sm font-medium text-muted-foreground">Top Performer</p>
          </div>
          <div className="flex flex-col">
            <span className="text-lg font-bold truncate">{topPerformerName}</span>
            <span className="text-xs text-muted-foreground">
              {topPerformerCount > 0 ? `${topPerformerCount} flags` : 'No activity yet'}
            </span>
          </div>
        </div>
      </div>
    </div>
  );
}
