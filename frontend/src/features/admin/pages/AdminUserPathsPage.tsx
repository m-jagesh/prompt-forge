import { RealtimeEventFeed } from '@/features/admin/components/RealtimeEventFeed';
import { SankeyDiagram } from '@/features/admin/components/SankeyDiagram';
import {
  getCleanupStatus,
  getSankeyData,
  getSessionMetrics,
  getTopPaths,
  triggerCleanup,
} from '@/lib/api/journeys';
import { useToast } from '@shared/hooks/use-toast';
import {
  Activity,
  BarChart3,
  Clock,
  Database,
  Loader2,
  Route,
  Trash2,
  TrendingDown,
  Users,
} from '@shared/icons';
import { parseUtcDate } from '@shared/lib/utils';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Skeleton } from '@shared/ui/skeleton';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';

/**
 * Admin User Paths Page
 * v1.5: User Journey Tracking - Phase 3 (Nov 8, 2025)
 */
export default function AdminUserPathsPage() {
  const [dateRange, setDateRange] = useState<number>(30); // days
  const { toast } = useToast();
  const queryClient = useQueryClient();

  // Format date for display
  const formatCleanupDate = (dateString: string | null | undefined) => {
    if (!dateString) return 'Never';
    try {
      const date = parseUtcDate(dateString);
      return date.toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
      });
    } catch {
      return 'Invalid date';
    }
  };

  // Fetch top paths
  const {
    data: paths,
    isLoading: pathsLoading,
    refetch: refetchPaths,
  } = useQuery({
    queryKey: ['user-paths', dateRange],
    queryFn: () => getTopPaths({ days: dateRange, limit: 10 }),
  });

  // Fetch session metrics
  const { data: metrics, isLoading: metricsLoading } = useQuery({
    queryKey: ['session-metrics', dateRange],
    queryFn: () => getSessionMetrics({ days: dateRange }),
  });

  // Fetch Sankey data
  const { data: sankeyData, isLoading: sankeyLoading } = useQuery({
    queryKey: ['sankey-data', dateRange],
    queryFn: () => getSankeyData({ days: dateRange, maxDepth: 5 }),
  });

  // Fetch cleanup status
  const { data: cleanupStatus, isLoading: cleanupLoading } = useQuery({
    queryKey: ['cleanup-status'],
    queryFn: getCleanupStatus,
    refetchInterval: 60000, // Refresh every minute
  });

  // Cleanup mutation
  const cleanupMutation = useMutation({
    mutationFn: triggerCleanup,
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['cleanup-status'] });
      toast({
        title: 'Cleanup Successful',
        description: data.message,
      });
    },
    onError: (error: any) => {
      toast({
        title: 'Cleanup Failed',
        description: error.response?.data?.message || 'Failed to trigger cleanup',
        variant: 'destructive',
      });
    },
  });

  const formatDuration = (seconds: number) => {
    if (seconds < 60) return `${Math.round(seconds)}s`;
    if (seconds < 3600) return `${Math.round(seconds / 60)}m`;
    return `${Math.round(seconds / 3600)}h`;
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold flex items-center gap-2">
            <Route className="h-8 w-8" />
            User Paths & Sessions
          </h1>
          <p className="text-muted-foreground mt-1">
            Analyze user journey paths and session behavior
          </p>
        </div>
      </div>

      {/* Controls */}
      <div className="space-y-4">
        <div>
          <h2 className="text-2xl font-semibold">Analysis Controls</h2>
          <p className="text-sm text-muted-foreground">Select time range to analyze</p>
        </div>
        <div className="flex gap-4">
          <div className="w-48">
            <label className="text-sm font-medium mb-2 block">Time Range</label>
            <Select value={dateRange.toString()} onValueChange={(v) => setDateRange(Number(v))}>
              <SelectTrigger>
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="7">Last 7 days</SelectItem>
                <SelectItem value="30">Last 30 days</SelectItem>
                <SelectItem value="90">Last 90 days</SelectItem>
              </SelectContent>
            </Select>
          </div>

          <div className="flex items-end">
            <Button size="sm" onClick={() => refetchPaths()} variant="outline">
              <BarChart3 className="h-4 w-4 mr-2" />
              Refresh
            </Button>
          </div>
        </div>
      </div>

      {/* Session Metrics Overview */}
      {metricsLoading ? (
        <Skeleton className="h-32 w-full" />
      ) : metrics ? (
        <>
          <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-4">
              <div className="flex items-center gap-3">
                <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
                  <Users className="h-5 w-5 text-muted-foreground" />
                </div>
                <div className="flex-1">
                  <div className="text-2xl font-bold">{metrics.totalSessions.toLocaleString()}</div>
                  <div className="text-sm font-medium text-muted-foreground">Total Sessions</div>
                  <div className="text-xs text-muted-foreground">Last {dateRange} days</div>
                </div>
              </div>

              <div className="flex items-center gap-3">
                <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
                  <Clock className="h-5 w-5 text-muted-foreground" />
                </div>
                <div className="flex-1">
                  <div className="text-2xl font-bold">
                    {formatDuration(metrics.averageSessionDuration)}
                  </div>
                  <div className="text-sm font-medium text-muted-foreground">
                    Avg Session Duration
                  </div>
                  <div className="text-xs text-muted-foreground">
                    Median: {formatDuration(metrics.medianSessionDuration)}
                  </div>
                </div>
              </div>

              <div className="flex items-center gap-3">
                <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
                  <Activity className="h-5 w-5 text-muted-foreground" />
                </div>
                <div className="flex-1">
                  <div className="text-2xl font-bold">{metrics.averagePageDepth.toFixed(1)}</div>
                  <div className="text-sm font-medium text-muted-foreground">Avg Page Depth</div>
                  <div className="text-xs text-muted-foreground">Pages per session</div>
                </div>
              </div>

              <div className="flex items-center gap-3">
                <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
                  <TrendingDown className="h-5 w-5 text-muted-foreground" />
                </div>
                <div className="flex-1">
                  <div className="text-2xl font-bold">{metrics.bounceRate}%</div>
                  <div className="text-sm font-medium text-muted-foreground">Bounce Rate</div>
                  <div className="text-xs text-muted-foreground">
                    {metrics.bouncedSessions.toLocaleString()} bounced
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* Duration & Depth Distributions */}
          <div className="grid gap-4 md:grid-cols-2">
            <div className="space-y-4">
              <div>
                <h3 className="text-lg font-semibold">Session Duration Distribution</h3>
                <p className="text-sm text-muted-foreground">Number of sessions by duration</p>
              </div>
              <div className="border border-border/50 rounded-lg p-6 bg-muted/10">
                <div className="space-y-3">
                  {Object.entries(metrics.durationDistribution).map(([range, count]) => {
                    const percentage =
                      metrics.totalSessions > 0 ? (count / metrics.totalSessions) * 100 : 0;

                    return (
                      <div key={range} className="space-y-1">
                        <div className="flex items-center justify-between text-sm">
                          <span className="font-medium">{range}</span>
                          <span className="text-muted-foreground">
                            {count.toLocaleString()} ({percentage.toFixed(1)}%)
                          </span>
                        </div>
                        <div className="h-2 bg-muted rounded-full overflow-hidden">
                          <div
                            className="h-full bg-blue-600 transition-all duration-500"
                            style={{ width: `${percentage}%` }}
                          />
                        </div>
                      </div>
                    );
                  })}
                </div>
              </div>
            </div>

            <div className="space-y-4">
              <div>
                <h3 className="text-lg font-semibold">Page Depth Distribution</h3>
                <p className="text-sm text-muted-foreground">Number of sessions by pages viewed</p>
              </div>
              <div className="border border-border/50 rounded-lg p-6 bg-muted/10">
                <div className="space-y-3">
                  {Object.entries(metrics.depthDistribution).map(([range, count]) => {
                    const percentage =
                      metrics.totalSessions > 0 ? (count / metrics.totalSessions) * 100 : 0;

                    return (
                      <div key={range} className="space-y-1">
                        <div className="flex items-center justify-between text-sm">
                          <span className="font-medium">{range}</span>
                          <span className="text-muted-foreground">
                            {count.toLocaleString()} ({percentage.toFixed(1)}%)
                          </span>
                        </div>
                        <div className="h-2 bg-muted rounded-full overflow-hidden">
                          <div
                            className="h-full bg-green-600 transition-all duration-500"
                            style={{ width: `${percentage}%` }}
                          />
                        </div>
                      </div>
                    );
                  })}
                </div>
              </div>
            </div>
          </div>
        </>
      ) : null}

      {/* Top Paths */}
      {pathsLoading ? (
        <Skeleton className="h-96 w-full" />
      ) : paths ? (
        <div className="space-y-4">
          <div>
            <h2 className="text-2xl font-semibold">Top User Paths</h2>
            <p className="text-sm text-muted-foreground">Most common page navigation sequences</p>
          </div>
          <div className="border border-border/50 rounded-lg p-6 bg-muted/10">
            <div className="space-y-4">
              {paths.topPaths.map((path, index) => (
                <div key={index} className="border rounded-lg p-4 space-y-3">
                  <div className="flex items-start justify-between">
                    <div className="flex-1">
                      <div className="flex items-center gap-2 mb-2">
                        <span className="text-lg font-bold text-muted-foreground">
                          #{index + 1}
                        </span>
                        <div className="flex items-center gap-2 flex-wrap">
                          {path.sequence.map((page, i) => (
                            <div key={i} className="flex items-center gap-2">
                              <span className="px-2 py-1 bg-blue-100 dark:bg-blue-900 text-blue-900 dark:text-blue-100 rounded text-sm font-mono">
                                {page}
                              </span>
                              {i < path.sequence.length - 1 && (
                                <span className="text-muted-foreground">→</span>
                              )}
                            </div>
                          ))}
                        </div>
                      </div>
                    </div>
                  </div>

                  <div className="grid grid-cols-3 gap-4 text-sm">
                    <div>
                      <span className="text-muted-foreground">Sessions:</span>
                      <span className="ml-2 font-semibold">{path.count.toLocaleString()}</span>
                    </div>
                    <div>
                      <span className="text-muted-foreground">% of Total:</span>
                      <span className="ml-2 font-semibold">{path.percentage}%</span>
                    </div>
                    <div>
                      <span className="text-muted-foreground">Avg Duration:</span>
                      <span className="ml-2 font-semibold">
                        {formatDuration(path.averageDuration)}
                      </span>
                    </div>
                  </div>

                  {/* Progress bar */}
                  <div className="h-2 bg-muted rounded-full overflow-hidden">
                    <div
                      className="h-full bg-gradient-to-r from-blue-600 to-blue-400 transition-all duration-500"
                      style={{ width: `${path.percentage}%` }}
                    />
                  </div>
                </div>
              ))}

              {paths.topPaths.length === 0 && (
                <div className="text-center py-12 text-muted-foreground">
                  No paths found. Users need to navigate through at least 2 pages to create a path.
                </div>
              )}
            </div>
          </div>
        </div>
      ) : null}

      {/* Sankey Diagram */}
      {sankeyLoading ? (
        <Skeleton className="h-[600px] w-full" />
      ) : sankeyData && sankeyData.nodes.length > 0 ? (
        <div className="space-y-4">
          <div>
            <h2 className="text-2xl font-semibold">Path Flow Visualization</h2>
            <p className="text-sm text-muted-foreground">
              Interactive Sankey diagram showing user navigation flows
            </p>
          </div>
          <div className="border border-border/50 rounded-lg p-6 bg-card">
            <SankeyDiagram data={sankeyData} />
            <div className="mt-4 pt-4 border-t text-sm text-muted-foreground space-y-1">
              <p>
                <strong>Nodes:</strong> {sankeyData.nodes.length} unique pages
              </p>
              <p>
                <strong>Links:</strong> {sankeyData.links.length} transitions
              </p>
              <p className="text-xs pt-2">
                💡 <strong>Tip:</strong> Hover over nodes and links to see detailed information.
                Thicker flows indicate more frequent transitions between pages.
              </p>
            </div>
          </div>
        </div>
      ) : (
        <div className="border border-border/50 rounded-lg p-12 text-center text-muted-foreground bg-muted/10">
          Not enough data to generate path flow visualization
        </div>
      )}

      {/* Real-time Event Feed (v1.5 Enhancement) */}
      <RealtimeEventFeed />

      {/* Data Retention & Cleanup (v1.5 Enhancement) */}
      <div className="space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <h2 className="text-2xl font-semibold flex items-center gap-2">
              <Database className="h-6 w-6" />
              Journey Data Retention & Cleanup
            </h2>
            <p className="text-sm text-muted-foreground">
              Automatic cleanup runs daily at 2 AM UTC. Events older than 90 days are automatically
              deleted.
            </p>
          </div>
          {cleanupStatus?.isScheduledServiceRunning && (
            <Badge variant="outline" className="bg-green-50 text-green-700 border-green-200">
              Service Running
            </Badge>
          )}
        </div>
        <div className="border border-border/50 rounded-lg p-6 bg-muted/10">
          {cleanupLoading ? (
            <Skeleton className="h-24 w-full" />
          ) : cleanupStatus ? (
            <div className="space-y-4">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div className="space-y-1">
                  <p className="text-sm text-muted-foreground">Last Cleanup</p>
                  <p className="text-lg font-semibold">
                    {formatCleanupDate(cleanupStatus.lastCleanupDate)}
                  </p>
                </div>
                <div className="space-y-1">
                  <p className="text-sm text-muted-foreground">Events Deleted</p>
                  <p className="text-lg font-semibold">
                    {cleanupStatus.lastDeletedCount?.toLocaleString() || 0}
                  </p>
                </div>
              </div>

              <div className="pt-4 border-t">
                <Button
                  onClick={() => cleanupMutation.mutate()}
                  disabled={cleanupMutation.isPending}
                  variant="destructive"
                  size="sm"
                  className="w-full md:w-auto"
                >
                  {cleanupMutation.isPending ? (
                    <>
                      <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                      Running Cleanup...
                    </>
                  ) : (
                    <>
                      <Trash2 className="mr-2 h-4 w-4" />
                      Trigger Cleanup Now
                    </>
                  )}
                </Button>
                <p className="text-xs text-muted-foreground mt-2">
                  Manually triggers cleanup of journey events older than the retention period.
                </p>
              </div>
            </div>
          ) : (
            <div className="text-center py-8 text-muted-foreground">
              Unable to load cleanup status
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
