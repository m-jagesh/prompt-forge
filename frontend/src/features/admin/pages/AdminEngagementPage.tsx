import * as insightsApi from '@/core/api/insights';
import { useToast } from '@shared/hooks/use-toast';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Activity, AlertCircle, Calculator, Loader2, TrendingUp, Users } from '@shared/icons';
import { useState } from 'react';
import {
  Bar,
  BarChart,
  CartesianGrid,
  Cell,
  Legend,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts';

type ActivityLevelFilter = 'All' | 'Low' | 'Medium' | 'High' | 'PowerUser';

export default function AdminEngagementPage() {
  const [activityFilter, setActivityFilter] = useState<ActivityLevelFilter>('All');
  const [limit, setLimit] = useState<number>(50);
  const { toast } = useToast();
  const queryClient = useQueryClient();

  // Fetch engagement scores
  const {
    data: engagementScores,
    isLoading: scoresLoading,
    error: scoresError,
  } = useQuery({
    queryKey: ['engagement-scores', activityFilter, limit],
    queryFn: () =>
      insightsApi.getEngagementScores({
        activityLevel: activityFilter === 'All' ? undefined : activityFilter,
        limit,
      }),
  });

  // Fetch engagement distribution
  const { data: distribution, isLoading: distributionLoading } = useQuery({
    queryKey: ['engagement-distribution'],
    queryFn: insightsApi.getEngagementDistribution,
  });

  // Fetch top engaged users
  const { data: topUsers, isLoading: topUsersLoading } = useQuery({
    queryKey: ['top-engaged-users'],
    queryFn: () => insightsApi.getTopEngagedUsers(10),
  });

  // Calculate engagement scores mutation
  const calculateMutation = useMutation({
    mutationFn: insightsApi.calculateEngagementScores,
    onSuccess: (data) => {
      toast({
        title: 'Success',
        description: `Calculated engagement scores for ${data.scoresCalculated} users`,
      });
      queryClient.invalidateQueries({ queryKey: ['engagement-scores'] });
      queryClient.invalidateQueries({ queryKey: ['engagement-distribution'] });
      queryClient.invalidateQueries({ queryKey: ['top-engaged-users'] });
    },
    onError: (error: Error) => {
      toast({
        title: 'Error',
        description: error.message,
        variant: 'destructive',
      });
    },
  });

  // Get activity level color
  const getActivityLevelColor = (level: string): string => {
    switch (level) {
      case 'PowerUser':
        return 'bg-purple-500/10 text-purple-500 border-purple-500/20';
      case 'High':
        return 'bg-green-500/10 text-green-500 border-green-500/20';
      case 'Medium':
        return 'bg-blue-500/10 text-blue-500 border-blue-500/20';
      case 'Low':
        return 'bg-gray-500/10 text-gray-500 border-gray-500/20';
      default:
        return 'bg-gray-500/10 text-gray-500 border-gray-500/20';
    }
  };

  // Prepare chart data for distribution
  const chartData = distribution
    ? Object.entries(distribution.distribution).map(([level, count]) => ({
        name: level,
        value: count,
        percentage: ((count / distribution.totalUsers) * 100).toFixed(1),
      }))
    : [];

  // Chart colors
  const COLORS = {
    PowerUser: '#a855f7',
    High: '#22c55e',
    Medium: '#3b82f6',
    Low: '#6b7280',
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="pb-4 border-b border-border/50">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold tracking-tight">User Engagement Analytics</h1>
            <p className="text-muted-foreground mt-2">
              Monitor user activity and engagement scores
            </p>
          </div>
          <Button
            onClick={() => calculateMutation.mutate(undefined)}
            disabled={calculateMutation.isPending}
            size="sm"
          >
            {calculateMutation.isPending ? (
              <>
                <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                Calculating...
              </>
            ) : (
              <>
                <Calculator className="mr-2 h-4 w-4" />
                Recalculate Scores
              </>
            )}
          </Button>
        </div>
      </div>

      {/* Overview Stats - Horizontal Bar */}
      <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
        {distributionLoading ? (
          <div className="flex items-center justify-center py-8">
            <Loader2 className="h-6 w-6 animate-spin text-primary" />
          </div>
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-6">
            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-blue-500/10 text-blue-600 dark:text-blue-400 flex items-center justify-center flex-shrink-0">
                <Users className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold">{distribution?.totalUsers ?? 0}</div>
                <div className="text-sm font-medium text-foreground mt-0.5">Total Users</div>
                <div className="text-xs text-muted-foreground mt-1">With engagement scores</div>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-purple-500/10 text-purple-600 dark:text-purple-400 flex items-center justify-center flex-shrink-0">
                <TrendingUp className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold text-purple-600 dark:text-purple-400">
                  {distribution?.distribution.PowerUser ?? 0}
                </div>
                <div className="text-sm font-medium text-foreground mt-0.5">Power Users</div>
                <div className="text-xs text-muted-foreground mt-1">
                  {distribution
                    ? (
                        (distribution.distribution.PowerUser / distribution.totalUsers) *
                        100
                      ).toFixed(1)
                    : 0}
                  % of total
                </div>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-green-500/10 text-green-600 dark:text-green-400 flex items-center justify-center flex-shrink-0">
                <Activity className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold text-green-600 dark:text-green-400">
                  {distribution?.distribution.High ?? 0}
                </div>
                <div className="text-sm font-medium text-foreground mt-0.5">Highly Engaged</div>
                <div className="text-xs text-muted-foreground mt-1">
                  {distribution
                    ? ((distribution.distribution.High / distribution.totalUsers) * 100).toFixed(1)
                    : 0}
                  % of total
                </div>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-blue-500/10 text-blue-600 dark:text-blue-400 flex items-center justify-center flex-shrink-0">
                <Activity className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold text-blue-600 dark:text-blue-400">
                  {distribution?.distribution.Medium ?? 0}
                </div>
                <div className="text-sm font-medium text-foreground mt-0.5">Medium Activity</div>
                <div className="text-xs text-muted-foreground mt-1">
                  {distribution
                    ? ((distribution.distribution.Medium / distribution.totalUsers) * 100).toFixed(
                        1
                      )
                    : 0}
                  % of total
                </div>
              </div>
            </div>
          </div>
        )}
      </div>

      {/* Distribution Charts Section */}
      <div className="space-y-4">
        <div>
          <h2 className="text-lg font-semibold">Activity Level Distribution</h2>
          <p className="text-sm text-muted-foreground mt-1">
            Visual breakdown of user engagement across tiers
          </p>
        </div>

        <div className="grid gap-6 md:grid-cols-2">
          {/* Distribution Pie Chart */}
          <div className="space-y-4">
            <div>
              <h3 className="font-medium">Engagement Breakdown</h3>
              <p className="text-sm text-muted-foreground">Users by engagement level</p>
            </div>
            <div className="border border-border/50 rounded-lg p-6 bg-muted/10">
              {distributionLoading ? (
                <div className="flex items-center justify-center h-[300px]">
                  <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
                </div>
              ) : chartData.length > 0 ? (
                <ResponsiveContainer width="100%" height={300}>
                  <PieChart>
                    <Pie
                      data={chartData}
                      cx="50%"
                      cy="50%"
                      labelLine={false}
                      label={({ name, percentage }) => `${name}: ${percentage}%`}
                      outerRadius={80}
                      fill="#8884d8"
                      dataKey="value"
                    >
                      {chartData.map((entry) => (
                        <Cell
                          key={`cell-${entry.name}`}
                          fill={COLORS[entry.name as keyof typeof COLORS] || '#6b7280'}
                        />
                      ))}
                    </Pie>
                    <Tooltip
                      formatter={(value: number, name: string, props: any) => [
                        `${value} users (${props.payload.percentage}%)`,
                        name,
                      ]}
                    />
                    <Legend />
                  </PieChart>
                </ResponsiveContainer>
              ) : (
                <div className="flex items-center justify-center h-[300px] text-muted-foreground">
                  No data available
                </div>
              )}
            </div>
          </div>

          {/* Distribution Bar Chart */}
          <div className="space-y-4">
            <div>
              <h3 className="font-medium">User Count by Tier</h3>
              <p className="text-sm text-muted-foreground">Number of users at each level</p>
            </div>
            <div className="border border-border/50 rounded-lg p-6 bg-muted/10">
              {distributionLoading ? (
                <div className="flex items-center justify-center h-[300px]">
                  <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
                </div>
              ) : chartData.length > 0 ? (
                <ResponsiveContainer width="100%" height={300}>
                  <BarChart data={chartData}>
                    <CartesianGrid strokeDasharray="3 3" className="stroke-muted" />
                    <XAxis dataKey="name" className="text-xs" />
                    <YAxis className="text-xs" />
                    <Tooltip
                      formatter={(value: number, name: string, props: any) => [
                        `${value} users (${props.payload.percentage}%)`,
                        'Count',
                      ]}
                    />
                    <Bar dataKey="value" fill="#3b82f6" radius={[8, 8, 0, 0]}>
                      {chartData.map((entry) => (
                        <Cell
                          key={`cell-${entry.name}`}
                          fill={COLORS[entry.name as keyof typeof COLORS] || '#6b7280'}
                        />
                      ))}
                    </Bar>
                  </BarChart>
                </ResponsiveContainer>
              ) : (
                <div className="flex items-center justify-center h-[300px] text-muted-foreground">
                  No data available
                </div>
              )}
            </div>
          </div>
        </div>
      </div>

      {/* Top Engaged Users Section */}
      <div className="space-y-4">
        <div>
          <h2 className="text-lg font-semibold">Top 10 Most Engaged Users</h2>
          <p className="text-sm text-muted-foreground mt-1">
            Users with the highest engagement scores
          </p>
        </div>

        <div className="border border-border/50 rounded-lg overflow-hidden bg-muted/10">
          {topUsersLoading ? (
            <div className="flex items-center justify-center py-12">
              <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
          ) : topUsers && topUsers.length > 0 ? (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead className="w-[50px]">Rank</TableHead>
                  <TableHead>User</TableHead>
                  <TableHead>Score</TableHead>
                  <TableHead>Level</TableHead>
                  <TableHead className="text-right">Prompts</TableHead>
                  <TableHead className="text-right">Comments</TableHead>
                  <TableHead className="text-right">Votes</TableHead>
                  <TableHead className="text-right">Streak</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {topUsers.map((user, index) => (
                  <TableRow key={user.userId}>
                    <TableCell className="font-medium">#{index + 1}</TableCell>
                    <TableCell>
                      <div>
                        <div className="font-medium">{user.userName || 'Anonymous'}</div>
                        {user.userEmail && (
                          <div className="text-xs text-muted-foreground">{user.userEmail}</div>
                        )}
                      </div>
                    </TableCell>
                    <TableCell>
                      <div className="font-bold text-lg">{user.engagementScore.toFixed(1)}</div>
                    </TableCell>
                    <TableCell>
                      <Badge
                        variant="outline"
                        className={getActivityLevelColor(user.activityLevel)}
                      >
                        {user.activityLevel}
                      </Badge>
                    </TableCell>
                    <TableCell className="text-right">{user.promptsCount}</TableCell>
                    <TableCell className="text-right">{user.commentsCount}</TableCell>
                    <TableCell className="text-right">{user.votesGivenCount}</TableCell>
                    <TableCell className="text-right">
                      {user.currentStreak > 0 && (
                        <Badge variant="outline" className="bg-orange-500/10 text-orange-500">
                          🔥 {user.currentStreak}
                        </Badge>
                      )}
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          ) : (
            <div className="text-center py-12 text-muted-foreground">No data available</div>
          )}
        </div>
      </div>

      {/* All Engagement Scores Section */}
      <div className="space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <h2 className="text-lg font-semibold">All User Engagement Scores</h2>
            <p className="text-sm text-muted-foreground mt-1">
              Detailed breakdown of user engagement metrics
            </p>
          </div>
          <div className="flex items-center gap-3">
            <Select
              value={activityFilter}
              onValueChange={(value) => setActivityFilter(value as ActivityLevelFilter)}
            >
              <SelectTrigger className="w-[160px]">
                <SelectValue placeholder="Filter by level" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="All">All Levels</SelectItem>
                <SelectItem value="PowerUser">Power Users</SelectItem>
                <SelectItem value="High">High Activity</SelectItem>
                <SelectItem value="Medium">Medium Activity</SelectItem>
                <SelectItem value="Low">Low Activity</SelectItem>
              </SelectContent>
            </Select>

            <Select value={limit.toString()} onValueChange={(value) => setLimit(Number(value))}>
              <SelectTrigger className="w-[120px]">
                <SelectValue placeholder="Limit" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="25">25 users</SelectItem>
                <SelectItem value="50">50 users</SelectItem>
                <SelectItem value="100">100 users</SelectItem>
                <SelectItem value="250">250 users</SelectItem>
              </SelectContent>
            </Select>
          </div>
        </div>

        <div className="border border-border/50 rounded-lg overflow-hidden bg-muted/10">
          {scoresLoading ? (
            <div className="flex items-center justify-center py-12">
              <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
          ) : scoresError ? (
            <div className="flex items-center justify-center py-12 text-destructive">
              <AlertCircle className="mr-2 h-5 w-5" />
              <span>Error loading engagement scores</span>
            </div>
          ) : engagementScores && engagementScores.length > 0 ? (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>User</TableHead>
                  <TableHead>Score</TableHead>
                  <TableHead>Level</TableHead>
                  <TableHead className="text-right">Prompts</TableHead>
                  <TableHead className="text-right">Comments</TableHead>
                  <TableHead className="text-right">Votes</TableHead>
                  <TableHead className="text-right">Bookmarks</TableHead>
                  <TableHead className="text-right">Days Active</TableHead>
                  <TableHead className="text-right">Streak</TableHead>
                  <TableHead>Last Active</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {engagementScores.map((score) => (
                  <TableRow key={score.userId}>
                    <TableCell>
                      <div>
                        <div className="font-medium">{score.userName || 'Anonymous'}</div>
                        {score.userEmail && (
                          <div className="text-xs text-muted-foreground">{score.userEmail}</div>
                        )}
                      </div>
                    </TableCell>
                    <TableCell>
                      <div className="font-bold">{score.engagementScore.toFixed(1)}</div>
                    </TableCell>
                    <TableCell>
                      <Badge
                        variant="outline"
                        className={getActivityLevelColor(score.activityLevel)}
                      >
                        {score.activityLevel}
                      </Badge>
                    </TableCell>
                    <TableCell className="text-right">{score.promptsCount}</TableCell>
                    <TableCell className="text-right">{score.commentsCount}</TableCell>
                    <TableCell className="text-right">{score.votesGivenCount}</TableCell>
                    <TableCell className="text-right">{score.bookmarksCount}</TableCell>
                    <TableCell className="text-right">{score.daysActive}</TableCell>
                    <TableCell className="text-right">
                      {score.currentStreak > 0 ? (
                        <Badge variant="outline" className="bg-orange-500/10 text-orange-500">
                          🔥 {score.currentStreak}
                        </Badge>
                      ) : (
                        <span className="text-muted-foreground">-</span>
                      )}
                    </TableCell>
                    <TableCell>
                      {score.lastActivityDate
                        ? new Date(score.lastActivityDate).toLocaleDateString()
                        : 'Never'}
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          ) : (
            <div className="text-center py-12 text-muted-foreground">
              No engagement scores found. Click "Recalculate Scores" to generate them.
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
