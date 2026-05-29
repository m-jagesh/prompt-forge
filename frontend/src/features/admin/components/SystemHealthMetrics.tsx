import { Tooltip, TooltipContent, TooltipProvider, TooltipTrigger } from '@shared/ui/tooltip';
import { AdminDashboardStats } from '@shared/lib/api/admin';
import { AlertCircle, FileText, HelpCircle, TrendingDown, TrendingUp, Users } from '@shared/icons';

interface SystemHealthMetricsProps {
  stats: AdminDashboardStats | null;
  isLoading?: boolean;
}

export function SystemHealthMetrics({ stats, isLoading }: SystemHealthMetricsProps) {
  if (isLoading || !stats) {
    return (
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {[1, 2, 3].map((i) => (
          <div key={i} className="flex items-center gap-4 p-4 border border-border rounded-lg">
            <div className="w-12 h-12 bg-muted rounded-lg animate-pulse" />
            <div className="flex-1 space-y-2">
              <div className="h-4 bg-muted rounded animate-pulse" />
              <div className="h-6 bg-muted rounded animate-pulse" />
              <div className="h-3 bg-muted rounded animate-pulse w-2/3" />
            </div>
          </div>
        ))}
      </div>
    );
  }

  // Calculate trends (simplified - in production, backend should provide historical data)
  const userTrend =
    stats.newUsersToday > 0 ? { direction: 'up' as const, value: stats.newUsersToday } : null;
  const promptTrend =
    stats.newPromptsToday > 0 ? { direction: 'up' as const, value: stats.newPromptsToday } : null;
  const flagTrend =
    stats.pendingFlags > stats.resolvedFlags
      ? { direction: 'up' as const, value: stats.pendingFlags }
      : stats.pendingFlags < stats.resolvedFlags
        ? { direction: 'down' as const, value: stats.resolvedFlags - stats.pendingFlags }
        : null;

  // Calculate growth percentages (using simple daily comparison)
  const userGrowth =
    stats.totalUsers > 0 ? ((stats.newUsersToday / stats.totalUsers) * 100).toFixed(1) : null;
  const promptGrowth =
    stats.totalPrompts > 0 ? ((stats.newPromptsToday / stats.totalPrompts) * 100).toFixed(1) : null;
  const flagResolutionRate =
    stats.totalFlags > 0 ? ((stats.resolvedFlags / stats.totalFlags) * 100).toFixed(0) : null;

  // Show only critical metrics for profile page overview
  const metrics = [
    {
      label: 'Total Users',
      value: stats.totalUsers.toLocaleString(),
      subtext: `${stats.activeUsers} active`,
      tooltip: `Total registered users on the platform. ${stats.activeUsers} active, ${stats.suspendedUsers} suspended.`,
      trend: userTrend,
      trendText: userTrend ? `+${userTrend.value} today` : undefined,
      comparison: userGrowth ? `${userGrowth}% growth today` : undefined,
      icon: Users,
      color: 'text-blue-600 dark:text-blue-400',
      bgColor: 'bg-blue-100 dark:bg-blue-950',
    },
    {
      label: 'Total Prompts',
      value: stats.totalPrompts.toLocaleString(),
      subtext: `${stats.publicPrompts} public`,
      tooltip: `Total prompts submitted to the platform. ${stats.publicPrompts} visible, ${stats.hiddenPrompts} hidden by moderators.`,
      trend: promptTrend,
      trendText: promptTrend ? `+${promptTrend.value} today` : undefined,
      comparison: promptGrowth ? `${promptGrowth}% growth today` : undefined,
      icon: FileText,
      color: 'text-green-600 dark:text-green-400',
      bgColor: 'bg-green-100 dark:bg-green-950',
    },
    {
      label: 'Pending Flags',
      value: stats.pendingFlags.toString(),
      subtext: stats.pendingFlags > 0 ? 'Needs attention' : 'All clear',
      tooltip: `Content flagged for moderation review. ${stats.pendingFlags} pending, ${stats.resolvedFlags} resolved, ${stats.totalFlags} total.`,
      trend: flagTrend,
      trendText: flagTrend ? `${flagTrend.value} resolved` : undefined,
      comparison: flagResolutionRate ? `${flagResolutionRate}% resolved` : undefined,
      icon: AlertCircle,
      color:
        stats.pendingFlags > 0
          ? 'text-red-600 dark:text-red-400'
          : 'text-green-600 dark:text-green-400',
      bgColor:
        stats.pendingFlags > 0 ? 'bg-red-100 dark:bg-red-950' : 'bg-green-100 dark:bg-green-950',
    },
  ];

  return (
    <TooltipProvider>
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {metrics.map((metric) => (
          <Tooltip key={metric.label}>
            <TooltipTrigger asChild>
              <div className="flex items-center gap-4 p-4 border border-border rounded-lg hover:bg-accent/50 transition-colors cursor-help">
                <div className={`p-3 rounded-lg ${metric.bgColor}`}>
                  <metric.icon className={`h-6 w-6 ${metric.color}`} />
                </div>
                <div className="flex-1 min-w-0">
                  <div className="flex items-center gap-1">
                    <p className="text-sm font-medium text-muted-foreground">{metric.label}</p>
                    <HelpCircle className="h-3 w-3 text-muted-foreground/50" />
                  </div>
                  <div className="flex items-baseline gap-2">
                    <p className={`text-2xl font-bold ${metric.color}`}>{metric.value}</p>
                    {metric.trend && (
                      <span
                        className={`flex items-center gap-0.5 text-xs font-medium ${
                          metric.trend.direction === 'up'
                            ? 'text-green-600 dark:text-green-400'
                            : 'text-blue-600 dark:text-blue-400'
                        }`}
                      >
                        {metric.trend.direction === 'up' ? (
                          <TrendingUp className="h-3 w-3" />
                        ) : (
                          <TrendingDown className="h-3 w-3" />
                        )}
                        {metric.trendText}
                      </span>
                    )}
                  </div>
                  <div className="flex items-center justify-between gap-2">
                    <p className="text-xs text-muted-foreground truncate">{metric.subtext}</p>
                    {metric.comparison && (
                      <span className="text-[10px] font-medium bg-primary/10 text-primary px-1.5 py-0.5 rounded whitespace-nowrap">
                        {metric.comparison}
                      </span>
                    )}
                  </div>
                </div>
              </div>
            </TooltipTrigger>
            <TooltipContent side="top" className="max-w-xs">
              <p className="text-sm">{metric.tooltip}</p>
            </TooltipContent>
          </Tooltip>
        ))}
      </div>
    </TooltipProvider>
  );
}
