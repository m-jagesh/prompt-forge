import type { TopContributorDto } from '@core/api/admin-v2';
import { TrendingUp, Users } from '@shared/icons';

interface MostActiveUsersProps {
  contributors: TopContributorDto[];
  className?: string;
}

/**
 * MostActiveUsers Widget
 * Displays top contributors with their activity statistics
 * Modern minimal design without heavy card usage
 */
export function MostActiveUsers({ contributors, className = '' }: MostActiveUsersProps) {
  if (!contributors || contributors.length === 0) {
    return (
      <div className={`p-6 bg-muted/10 rounded-lg border border-border/50 ${className}`}>
        <div className="flex items-center gap-3 mb-4">
          <Users className="h-5 w-5 text-primary" />
          <h3 className="text-lg font-semibold">Most Active Users</h3>
        </div>
        <p className="text-sm text-muted-foreground">No active users in this period</p>
      </div>
    );
  }

  return (
    <div className={`p-6 bg-muted/10 rounded-lg border border-border/50 ${className}`}>
      {/* Header */}
      <div className="flex items-center justify-between mb-4">
        <div className="flex items-center gap-3">
          <Users className="h-5 w-5 text-primary" />
          <h3 className="text-lg font-semibold">Most Active Users</h3>
        </div>
        <span className="text-xs text-muted-foreground">
          Top {contributors.length} contributors
        </span>
      </div>

      {/* Contributors List */}
      <div className="space-y-3">
        {contributors.map((contributor, index) => (
          <div
            key={contributor.userId}
            className="flex items-center justify-between p-3 bg-background/50 rounded-md border border-border/30 hover:border-border/60 transition-colors"
          >
            {/* Left: Rank & User Info */}
            <div className="flex items-center gap-3 flex-1 min-w-0">
              {/* Rank Badge */}
              <div
                className={`flex-shrink-0 w-6 h-6 rounded-full flex items-center justify-center text-xs font-semibold ${
                  index === 0
                    ? 'bg-yellow-100 text-yellow-700 dark:bg-yellow-900/30 dark:text-yellow-400'
                    : index === 1
                      ? 'bg-gray-100 text-gray-700 dark:bg-gray-800 dark:text-gray-300'
                      : index === 2
                        ? 'bg-orange-100 text-orange-700 dark:bg-orange-900/30 dark:text-orange-400'
                        : 'bg-muted text-muted-foreground'
                }`}
              >
                {index + 1}
              </div>

              {/* User Info */}
              <div className="flex-1 min-w-0">
                <div className="flex items-center gap-2">
                  <p className="font-medium truncate">
                    {contributor.userName || contributor.email}
                  </p>
                </div>
                <div className="flex items-center gap-3 text-xs text-muted-foreground mt-0.5">
                  <span>{contributor.promptsCreated} prompts</span>
                  <span>·</span>
                  <span>{contributor.commentsPosted} comments</span>
                  <span>·</span>
                  <span>{contributor.upvotesReceived} upvotes</span>
                </div>
              </div>
            </div>

            {/* Right: Total Activity */}
            <div className="flex items-center gap-2 ml-4">
              <TrendingUp className="h-4 w-4 text-green-600 dark:text-green-400" />
              <div className="text-right">
                <p className="text-sm font-semibold">{contributor.totalContributions}</p>
                <p className="text-xs text-muted-foreground">total</p>
              </div>
            </div>
          </div>
        ))}
      </div>

      {/* Footer Stats */}
      {contributors.length > 0 && (
        <div className="mt-4 pt-4 border-t border-border/50">
          <div className="grid grid-cols-3 gap-4 text-center">
            <div>
              <p className="text-xs text-muted-foreground">Total Prompts</p>
              <p className="text-sm font-semibold mt-1">
                {contributors.reduce((sum, c) => sum + c.promptsCreated, 0)}
              </p>
            </div>
            <div>
              <p className="text-xs text-muted-foreground">Total Comments</p>
              <p className="text-sm font-semibold mt-1">
                {contributors.reduce((sum, c) => sum + c.commentsPosted, 0)}
              </p>
            </div>
            <div>
              <p className="text-xs text-muted-foreground">Total Upvotes</p>
              <p className="text-sm font-semibold mt-1">
                {contributors.reduce((sum, c) => sum + c.upvotesReceived, 0)}
              </p>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
