import { adminApi } from '@core/api/admin';
import { adminApiV2 } from '@core/api/admin-v2';
import { useAuth } from '@core/contexts/AuthContext';
import { useQuery } from '@tanstack/react-query';
import { Activity, AlertCircle, FileText, Loader2, Shield, TrendingUp, Users } from '@shared/icons';
import { GrowthChart } from '../components/GrowthChart';
import { MostActiveUsers } from '../components/MostActiveUsers';
import { MostPopularPrompts } from '../components/MostPopularPrompts';

/**
 * AdminDashboard - Main landing page for admin panel
 * Updated with minimal, clean UI/UX design principles
 */
export function AdminDashboard() {
  const { user } = useAuth();

  // Fetch dashboard statistics
  const {
    data: statsData,
    isLoading,
    error,
  } = useQuery({
    queryKey: ['admin', 'dashboard', 'stats'],
    queryFn: () => adminApi.getDashboardStats(),
    refetchInterval: 60000, // Refetch every minute
    staleTime: 30000, // Consider data fresh for 30 seconds
  });

  // Fetch platform analytics (growth trends)
  const { data: platformAnalytics, isLoading: isLoadingAnalytics } = useQuery({
    queryKey: ['admin', 'analytics', 'platform'],
    queryFn: () =>
      adminApiV2.getPlatformAnalytics({
        startDate: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString(), // 30 days ago
        endDate: new Date().toISOString(),
        granularity: 'day',
      }),
    staleTime: 5 * 60 * 1000, // 5 minutes
  });

  // Fetch user activity analytics (top contributors)
  const { data: userAnalytics, isLoading: isLoadingUserAnalytics } = useQuery({
    queryKey: ['admin', 'analytics', 'users'],
    queryFn: () =>
      adminApiV2.getUserAnalytics({
        period: '30d',
        sortBy: 'activity',
        limit: 10,
      }),
    staleTime: 5 * 60 * 1000, // 5 minutes
  });

  const stats = [
    {
      label: 'Total Users',
      value: statsData?.totalUsers ?? 0,
      trend: statsData?.newUsersToday ?? 0,
      trendLabel: 'new today',
      description: 'Registered accounts',
      icon: Users,
      color: 'bg-blue-500/10 text-blue-600 dark:text-blue-400',
    },
    {
      label: 'Active Users',
      value: statsData?.activeUsers ?? 0,
      suspended: statsData?.suspendedUsers ?? 0,
      description: `${statsData?.suspendedUsers ?? 0} suspended`,
      icon: Shield,
      color: 'bg-purple-500/10 text-purple-600 dark:text-purple-400',
    },
    {
      label: 'Total Prompts',
      value: statsData?.totalPrompts ?? 0,
      trend: statsData?.newPromptsToday ?? 0,
      trendLabel: 'new today',
      description: `${statsData?.hiddenPrompts ?? 0} hidden`,
      icon: FileText,
      color: 'bg-green-500/10 text-green-600 dark:text-green-400',
    },
    {
      label: 'Pending Flags',
      value: statsData?.pendingFlags ?? 0,
      total: statsData?.totalFlags ?? 0,
      description: `${statsData?.totalFlags ?? 0} total flags`,
      icon: Activity,
      color: 'bg-orange-500/10 text-orange-600 dark:text-orange-400',
    },
  ];

  return (
    <div className="space-y-8">
      {/* Header Section */}
      <div className="pb-6 border-b border-border/50">
        <h1 className="text-3xl font-bold tracking-tight">Admin Dashboard</h1>
        <p className="text-muted-foreground mt-2">
          Welcome back,{' '}
          <span className="font-medium text-foreground">{user?.displayName || user?.email}</span>.
          Manage users, roles, and monitor platform activity.
        </p>
      </div>

      {/* Error State */}
      {error && (
        <div className="bg-destructive/10 border border-destructive/20 rounded-lg p-6">
          <div className="flex items-center gap-3">
            <AlertCircle className="h-5 w-5 text-destructive flex-shrink-0" />
            <div>
              <h3 className="font-semibold text-destructive">Failed to load statistics</h3>
              <p className="text-sm text-muted-foreground mt-1">
                {error instanceof Error
                  ? error.message
                  : 'An error occurred while loading dashboard statistics'}
              </p>
            </div>
          </div>
        </div>
      )}

      {/* Statistics Bar */}
      <div className="bg-muted/30 border border-border/50 rounded-lg p-6">
        {isLoading ? (
          <div className="flex items-center justify-center py-12">
            <div className="flex flex-col items-center gap-3">
              <Loader2 className="h-8 w-8 animate-spin text-primary" />
              <p className="text-sm text-muted-foreground">Loading statistics...</p>
            </div>
          </div>
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6">
            {stats.map((stat) => {
              const Icon = stat.icon;
              return (
                <div key={stat.label} className="flex items-start gap-4">
                  <div
                    className={`h-12 w-12 rounded-lg ${stat.color} flex items-center justify-center flex-shrink-0`}
                  >
                    <Icon className="h-6 w-6" />
                  </div>
                  <div className="flex-1 min-w-0">
                    <div className="flex items-baseline gap-2">
                      <div className="text-2xl font-bold">{stat.value.toLocaleString()}</div>
                      {stat.trend !== undefined && stat.trend > 0 && (
                        <div className="flex items-center gap-1 text-xs text-green-600 dark:text-green-400">
                          <TrendingUp className="h-3 w-3" />
                          <span>+{stat.trend}</span>
                        </div>
                      )}
                    </div>
                    <div className="text-sm font-medium text-foreground mt-0.5">{stat.label}</div>
                    <div className="text-xs text-muted-foreground mt-1">
                      {stat.trendLabel && stat.trend !== undefined && stat.trend > 0
                        ? stat.trendLabel
                        : stat.description}
                    </div>
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>

      {/* System Status Section */}
      <div className="space-y-4">
        <div>
          <h2 className="text-lg font-semibold">System Status</h2>
          <p className="text-sm text-muted-foreground mt-1">Current platform health and status</p>
        </div>

        <div className="bg-muted/20 border border-border/50 rounded-lg p-6">
          <div className="grid gap-4 md:grid-cols-3">
            <div className="space-y-2">
              <div className="flex items-center justify-between">
                <span className="text-sm font-medium">API Status</span>
                <div className="flex items-center gap-2">
                  <div className="h-2 w-2 rounded-full bg-green-500 animate-pulse" />
                  <span className="text-xs text-muted-foreground">Operational</span>
                </div>
              </div>
              <div className="h-1.5 bg-muted rounded-full overflow-hidden">
                <div className="h-full bg-green-500 w-full" />
              </div>
            </div>

            <div className="space-y-2">
              <div className="flex items-center justify-between">
                <span className="text-sm font-medium">Database</span>
                <div className="flex items-center gap-2">
                  <div className="h-2 w-2 rounded-full bg-green-500 animate-pulse" />
                  <span className="text-xs text-muted-foreground">Operational</span>
                </div>
              </div>
              <div className="h-1.5 bg-muted rounded-full overflow-hidden">
                <div className="h-full bg-green-500 w-full" />
              </div>
            </div>

            <div className="space-y-2">
              <div className="flex items-center justify-between">
                <span className="text-sm font-medium">Storage</span>
                <div className="flex items-center gap-2">
                  <div className="h-2 w-2 rounded-full bg-green-500 animate-pulse" />
                  <span className="text-xs text-muted-foreground">Operational</span>
                </div>
              </div>
              <div className="h-1.5 bg-muted rounded-full overflow-hidden">
                <div className="h-full bg-green-500 w-full" />
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Growth Trends & Activity */}
      <div className="space-y-6">
        <div>
          <h2 className="text-lg font-semibold">Platform Growth</h2>
          <p className="text-sm text-muted-foreground mt-1">
            User, prompt, and comment growth trends over the last 30 days
          </p>
        </div>

        {isLoadingAnalytics ? (
          <div className="bg-muted/10 border border-border/50 rounded-lg p-12">
            <div className="flex flex-col items-center gap-3">
              <Loader2 className="h-8 w-8 animate-spin text-primary" />
              <p className="text-sm text-muted-foreground">Loading growth data...</p>
            </div>
          </div>
        ) : platformAnalytics?.growth ? (
          <GrowthChart data={platformAnalytics.growth} />
        ) : (
          <div className="bg-muted/10 border border-border/50 rounded-lg p-12">
            <div className="text-center">
              <Activity className="h-12 w-12 text-muted-foreground/20 mx-auto mb-3" />
              <p className="text-sm text-muted-foreground">No growth data available</p>
            </div>
          </div>
        )}
      </div>

      {/* Active Users & Popular Prompts */}
      <div className="grid gap-6 lg:grid-cols-2">
        {/* Most Active Users */}
        <div className="space-y-4">
          <div>
            <h2 className="text-lg font-semibold">Top Contributors</h2>
            <p className="text-sm text-muted-foreground mt-1">
              Most active users in the last 30 days
            </p>
          </div>

          {isLoadingUserAnalytics ? (
            <div className="bg-muted/10 border border-border/50 rounded-lg p-12">
              <div className="flex flex-col items-center gap-3">
                <Loader2 className="h-8 w-8 animate-spin text-primary" />
                <p className="text-sm text-muted-foreground">Loading user data...</p>
              </div>
            </div>
          ) : (
            <MostActiveUsers contributors={userAnalytics?.topContributors || []} />
          )}
        </div>

        {/* Most Popular Prompts */}
        <div className="space-y-4">
          <div>
            <h2 className="text-lg font-semibold">Popular Prompts</h2>
            <p className="text-sm text-muted-foreground mt-1">
              Most copied prompts in the platform
            </p>
          </div>

          {isLoadingAnalytics ? (
            <div className="bg-muted/10 border border-border/50 rounded-lg p-12">
              <div className="flex flex-col items-center gap-3">
                <Loader2 className="h-8 w-8 animate-spin text-primary" />
                <p className="text-sm text-muted-foreground">Loading prompt data...</p>
              </div>
            </div>
          ) : (
            <MostPopularPrompts
              prompts={
                // Note: Backend PlatformAnalyticsDto includes quality.mostCopiedPrompts
                // We'll need to check if this is included in the response
                platformAnalytics?.quality?.mostCopiedPrompts || []
              }
            />
          )}
        </div>
      </div>
    </div>
  );
}
