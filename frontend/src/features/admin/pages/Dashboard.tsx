/**
 * Admin Dashboard (v2)
 * Main overview page for admins and moderators
 * Uses v2 API with DashboardStatsDto
 */

import { adminApiV2, type DashboardStatsDto } from '@core/api/admin-v2';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { useQuery } from '@tanstack/react-query';
import { AlertCircle } from '@shared/icons';
import { StatsCard } from '../components/StatsCard';
import { StatsSkeleton } from '../components/StatsSkeleton';

/**
 * Admin Dashboard Component
 * Displays 4 main sections: Users, Content, Moderation, Activity
 * Auto-refreshes every 5 minutes
 */
export function Dashboard() {
  const {
    data: stats,
    isLoading,
    error,
    refetch,
  } = useQuery<DashboardStatsDto>({
    queryKey: ['admin', 'dashboard', 'v2'],
    queryFn: () => adminApiV2.getDashboardStats(),
    refetchInterval: 300000, // 5 minutes (matches backend cache duration)
    staleTime: 240000, // 4 minutes (slightly less than refetch interval)
  });

  if (isLoading) {
    return (
      <div className="space-y-6">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Dashboard</h1>
          <p className="text-muted-foreground mt-2">Loading platform statistics...</p>
        </div>
        <StatsSkeleton />
      </div>
    );
  }

  if (error) {
    return (
      <div className="space-y-6">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Dashboard</h1>
          <p className="text-muted-foreground mt-2">Failed to load dashboard statistics</p>
        </div>
        <Alert variant="destructive">
          <AlertCircle className="h-4 w-4" />
          <AlertDescription className="flex items-center justify-between">
            <span>
              {error instanceof Error
                ? error.message
                : 'An error occurred while loading dashboard statistics'}
            </span>
            <Button variant="outline" size="sm" onClick={() => refetch()} className="ml-4">
              Retry
            </Button>
          </AlertDescription>
        </Alert>
      </div>
    );
  }

  if (!stats) {
    return null;
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-3xl font-bold tracking-tight">Dashboard</h1>
        <p className="text-muted-foreground mt-2">Platform overview and key metrics</p>
      </div>

      {/* User Statistics Section */}
      <div className="space-y-3">
        <h2 className="text-lg font-semibold">Users</h2>
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          <StatsCard
            title="Total Users"
            value={stats.users.total}
            icon="users"
            color="blue"
            subtitle={`${stats.users.new.today} new today`}
          />
          <StatsCard
            title="New This Week"
            value={stats.users.new.thisWeek}
            icon="user-plus"
            color="green"
            subtitle={`${stats.users.new.thisMonth} this month`}
          />
          <StatsCard
            title="Active This Week"
            value={stats.users.active.thisWeek}
            icon="activity"
            color="purple"
            subtitle={`${stats.users.active.today} active today`}
          />
          <StatsCard
            title="By Role"
            value={stats.users.byRole.User || 0}
            icon="shield"
            color="orange"
            subtitle={`${stats.users.byRole.Admin || 0} admins, ${stats.users.byRole.Moderator || 0} mods`}
          />
        </div>
      </div>

      {/* Content Statistics Section */}
      <div className="space-y-3">
        <h2 className="text-lg font-semibold">Content</h2>
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          <StatsCard
            title="Total Prompts"
            value={stats.content.prompts.total}
            icon="file-text"
            color="blue"
            subtitle={`${stats.content.prompts.visible} visible, ${stats.content.prompts.hidden} hidden`}
          />
          <StatsCard
            title="New Prompts Today"
            value={stats.content.prompts.new.today}
            icon="plus-circle"
            color="green"
            subtitle={`${stats.content.prompts.new.thisWeek} this week`}
          />
          <StatsCard
            title="Total Comments"
            value={stats.content.comments.total}
            icon="message-square"
            color="purple"
            subtitle={`${stats.content.comments.new.today} new today`}
          />
          <StatsCard
            title="Total Votes"
            value={stats.content.votes.total}
            icon="thumbs-up"
            color="orange"
            subtitle={`${stats.content.votes.upvotes} up, ${stats.content.votes.downvotes} down`}
          />
        </div>
      </div>

      {/* Moderation Statistics Section */}
      <div className="space-y-3">
        <h2 className="text-lg font-semibold">Moderation</h2>
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          <StatsCard
            title="Pending Flags"
            value={stats.moderation.flags.pending}
            icon="alert-circle"
            color="red"
            subtitle={`${stats.moderation.flags.total} total flags`}
            badge={
              stats.moderation.flags.pending > 0
                ? { text: 'Needs Attention', variant: 'destructive' }
                : undefined
            }
          />
          <StatsCard
            title="Resolved Flags"
            value={stats.moderation.flags.resolved}
            icon="check-circle"
            color="green"
            subtitle={`${stats.moderation.flags.dismissed} dismissed`}
          />
          <StatsCard
            title="Hidden Content"
            value={stats.moderation.hiddenContent.total}
            icon="eye-off"
            color="orange"
            subtitle={`${stats.moderation.hiddenContent.prompts} prompts, ${stats.moderation.hiddenContent.comments} comments`}
          />
          <StatsCard
            title="Moderation Actions"
            value={stats.moderation.flags.resolved + stats.moderation.flags.dismissed}
            icon="shield-alert"
            color="purple"
            subtitle="Total resolved + dismissed"
          />
        </div>
      </div>

      {/* Activity Section */}
      <div className="space-y-3">
        <h2 className="text-lg font-semibold">Recent Activity</h2>
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          <StatsCard
            title="Recent Users"
            value={stats.activity.recentUsers?.length || 0}
            icon="users"
            color="blue"
            subtitle="Last 10 registered"
          />
          <StatsCard
            title="Recent Prompts"
            value={stats.activity.recentPrompts?.length || 0}
            icon="file-text"
            color="green"
            subtitle="Last 10 created"
          />
          <StatsCard
            title="Last Updated"
            value={new Date(stats.generatedAt).toLocaleTimeString()}
            icon="clock"
            color="purple"
            subtitle={new Date(stats.generatedAt).toLocaleDateString()}
          />
        </div>
      </div>
    </div>
  );
}
