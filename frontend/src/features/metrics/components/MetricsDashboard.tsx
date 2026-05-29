import { useAuth } from '@core/contexts/AuthContext';
import { getAuditStats, getMetrics } from '@shared/lib/api/audit';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { AlertCircle, ShieldAlert } from '@shared/icons';
import { useEffect, useState } from 'react';

interface MetricData {
  name: string;
  value: number | string;
  description: string;
}

export default function MetricsDashboard() {
  const { isAuthenticated, user } = useAuth();
  const [auditStats, setAuditStats] = useState<Record<string, number>>({});
  const [metricsText, setMetricsText] = useState<string>('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [startDate, setStartDate] = useState<string>('');
  const [endDate, setEndDate] = useState<string>('');

  const loadData = async () => {
    setLoading(true);
    setError(null);

    try {
      // Load audit stats
      const statsStartDate = startDate ? new Date(startDate).toISOString() : undefined;
      const statsEndDate = endDate ? new Date(endDate).toISOString() : undefined;
      const stats = await getAuditStats(statsStartDate, statsEndDate);
      setAuditStats(stats);

      // Load Prometheus metrics
      const metrics = await getMetrics();
      setMetricsText(metrics);
    } catch (err: any) {
      setError(err.message || 'Failed to load metrics');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (isAuthenticated) {
      loadData();
    } else {
      setLoading(false);
    }
  }, [isAuthenticated]);

  const handleRefresh = () => {
    loadData();
  };

  // Parse Prometheus metrics for display
  const parsePrometheusMetrics = (): MetricData[] => {
    const metrics: MetricData[] = [];

    if (!metricsText) return metrics;

    const lines = metricsText.split('\n');
    for (const line of lines) {
      if (line.startsWith('#')) continue;
      if (!line.trim()) continue;

      const match = line.match(/^([a-zA-Z_:][a-zA-Z0-9_:]*(?:\{[^}]+\})?)\s+(.+)$/);
      if (match) {
        const [, metricName, value] = match;

        // Extract just the metric name without labels
        const baseName = metricName.split('{')[0];

        // Skip if we already have this metric (simplified view)
        if (metrics.some((m) => m.name === baseName)) continue;

        metrics.push({
          name: baseName,
          value: value,
          description: getMetricDescription(baseName),
        });
      }
    }

    return metrics;
  };

  const getMetricDescription = (metricName: string): string => {
    const descriptions: Record<string, string> = {
      http_requests_received_total: 'Total HTTP requests received',
      http_requests_in_progress: 'HTTP requests currently in progress',
      process_cpu_seconds_total: 'Total CPU time consumed',
      process_working_set_bytes: 'Process working set size in bytes',
      process_private_memory_bytes: 'Process private memory size in bytes',
      dotnet_total_memory_bytes: 'Total memory used by .NET runtime',
      dotnet_gc_collections_total: 'Total number of garbage collections',
      aspnetcore_routing_match_attempts_total: 'Total routing match attempts',
    };
    return descriptions[metricName] || 'System metric';
  };

  const prometheusMetrics = parsePrometheusMetrics();

  // Check authentication and admin status
  if (!isAuthenticated) {
    return (
      <div className="max-w-2xl mx-auto">
        <div className="bg-muted/20 border border-border/50 rounded-lg p-8 text-center">
          <ShieldAlert className="h-16 w-16 mx-auto mb-4 text-muted-foreground" />
          <h2 className="text-2xl font-bold mb-2">Authentication Required</h2>
          <p className="text-muted-foreground mb-6">
            You must be logged in to access the metrics dashboard.
          </p>
          <Button asChild>
            <a href="/login">Sign In</a>
          </Button>
        </div>
      </div>
    );
  }

  // Check admin role
  const isAdmin = user?.roles?.includes('Admin');
  if (!isAdmin && !loading) {
    return (
      <div className="max-w-2xl mx-auto">
        <div className="bg-destructive/10 border border-destructive/50 rounded-lg p-8 text-center">
          <AlertCircle className="h-16 w-16 mx-auto mb-4 text-destructive" />
          <h2 className="text-2xl font-bold mb-2">Admin Access Required</h2>
          <p className="text-muted-foreground mb-6">
            You do not have permission to access the metrics dashboard. This page is restricted to
            administrators only.
          </p>
          <Button variant="outline" asChild>
            <a href="/">Return to Home</a>
          </Button>
        </div>
      </div>
    );
  }

  // Loading skeleton
  if (loading && Object.keys(auditStats).length === 0) {
    return (
      <div className="space-y-8">
        {/* Header Section */}
        <div className="pb-6 border-b border-border/50">
          <h1 className="text-3xl font-bold">Metrics Dashboard</h1>
          <p className="text-muted-foreground">System metrics and audit statistics</p>
        </div>

        {/* Filter Skeleton */}
        <div className="bg-muted/20 border border-border/50 rounded-lg p-6">
          <div className="h-6 w-20 bg-muted rounded animate-pulse mb-4" />
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="h-10 bg-muted rounded animate-pulse" />
            <div className="h-10 bg-muted rounded animate-pulse" />
            <div className="h-10 bg-muted rounded animate-pulse" />
          </div>
        </div>

        {/* Stats Skeleton */}
        <div className="border-t border-border/50 pt-6">
          <div className="h-7 w-48 bg-muted rounded animate-pulse mb-6" />
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {[1, 2, 3, 4, 5, 6].map((i) => (
              <div key={i} className="p-4 bg-muted/20 border border-border/50 rounded-lg">
                <div className="h-4 w-32 bg-muted rounded animate-pulse mb-2" />
                <div className="h-8 w-20 bg-muted rounded animate-pulse" />
              </div>
            ))}
          </div>
        </div>

        {/* Metrics Skeleton */}
        <div className="border-t border-border/50 pt-6">
          <div className="h-7 w-64 bg-muted rounded animate-pulse mb-6" />
          <div className="bg-muted/20 border border-border/50 rounded-lg p-6">
            <div className="space-y-4">
              {[1, 2, 3, 4, 5].map((i) => (
                <div key={i} className="h-16 bg-muted rounded animate-pulse" />
              ))}
            </div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-8">
      {/* Header Section */}
      <div className="pb-6 border-b border-border/50">
        <h1 className="text-3xl font-bold">Metrics Dashboard</h1>
        <p className="text-muted-foreground">System metrics and audit statistics</p>
      </div>

      {/* Date Filters - Horizontal Bar */}
      <div className="bg-muted/20 border border-border/50 rounded-lg p-6">
        <h2 className="text-lg font-semibold mb-4">Filters</h2>
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <Label htmlFor="startDate">Start Date</Label>
            <Input
              id="startDate"
              type="datetime-local"
              value={startDate}
              onChange={(e) => setStartDate(e.target.value)}
            />
          </div>
          <div>
            <Label htmlFor="endDate">End Date</Label>
            <Input
              id="endDate"
              type="datetime-local"
              value={endDate}
              onChange={(e) => setEndDate(e.target.value)}
            />
          </div>
          <div className="flex items-end">
            <Button onClick={handleRefresh} disabled={loading} className="w-full">
              {loading ? 'Refreshing...' : 'Refresh'}
            </Button>
          </div>
        </div>
      </div>

      {/* Error */}
      {error && (
        <Alert variant="destructive">
          <AlertDescription>{error}</AlertDescription>
        </Alert>
      )}

      {/* Audit Statistics Section */}
      <div className="border-t border-border/50 pt-6">
        <div className="mb-6">
          <h2 className="text-xl font-semibold">Audit Event Statistics</h2>
          <p className="text-sm text-muted-foreground">
            Event counts by type {startDate || endDate ? '(filtered)' : '(all time)'}
          </p>
        </div>

        {Object.keys(auditStats).length === 0 && !loading && (
          <div className="text-center py-8 text-muted-foreground bg-muted/20 border border-border/50 rounded-lg">
            No audit statistics available
          </div>
        )}

        {Object.keys(auditStats).length > 0 && (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {Object.entries(auditStats)
              .sort(([, a], [, b]) => b - a)
              .map(([eventType, count]) => (
                <div
                  key={eventType}
                  className="p-4 bg-muted/20 border border-border/50 rounded-lg hover:bg-muted/30 hover:border-primary/40 transition-colors"
                >
                  <div className="text-sm text-muted-foreground mb-1">{eventType}</div>
                  <div className="text-3xl font-bold">{count.toLocaleString()}</div>
                </div>
              ))}
          </div>
        )}
      </div>

      {/* Prometheus Metrics Section */}
      <div className="border-t border-border/50 pt-6">
        <div className="mb-6">
          <h2 className="text-xl font-semibold">System Metrics (Prometheus)</h2>
          <p className="text-sm text-muted-foreground">Runtime and application metrics</p>
        </div>

        {prometheusMetrics.length === 0 && !loading && (
          <div className="text-center py-8 text-muted-foreground bg-muted/20 border border-border/50 rounded-lg">
            No metrics available
          </div>
        )}

        {prometheusMetrics.length > 0 && (
          <div className="bg-muted/20 border border-border/50 rounded-lg p-6">
            <div className="space-y-1">
              {prometheusMetrics.slice(0, 10).map((metric) => (
                <div
                  key={metric.name}
                  className="py-3 px-3 rounded-lg border-l-2 border-transparent hover:bg-muted/30 hover:border-primary/40 transition-colors"
                >
                  <div className="flex justify-between items-start">
                    <div className="flex-1">
                      <div className="font-mono text-sm font-medium">{metric.name}</div>
                      <div className="text-sm text-muted-foreground">{metric.description}</div>
                    </div>
                    <div className="font-bold text-lg ml-4">{metric.value}</div>
                  </div>
                </div>
              ))}

              {prometheusMetrics.length > 10 && (
                <details className="mt-4 pt-4 border-t border-border/50">
                  <summary className="cursor-pointer text-sm text-primary hover:text-primary/80 font-medium">
                    Show all {prometheusMetrics.length} metrics
                  </summary>
                  <div className="mt-4 space-y-1">
                    {prometheusMetrics.slice(10).map((metric) => (
                      <div
                        key={metric.name}
                        className="py-3 px-3 rounded-lg border-l-2 border-transparent hover:bg-muted/30 hover:border-primary/40 transition-colors"
                      >
                        <div className="flex justify-between items-start">
                          <div className="flex-1">
                            <div className="font-mono text-sm font-medium">{metric.name}</div>
                            <div className="text-sm text-muted-foreground">
                              {metric.description}
                            </div>
                          </div>
                          <div className="font-bold text-lg ml-4">{metric.value}</div>
                        </div>
                      </div>
                    ))}
                  </div>
                </details>
              )}
            </div>

            {/* Raw Metrics */}
            {metricsText && (
              <details className="mt-6 pt-6 border-t border-border/50">
                <summary className="cursor-pointer text-sm text-primary hover:text-primary/80 font-medium">
                  View raw Prometheus metrics
                </summary>
                <pre className="mt-4 text-xs bg-background/50 border border-border/50 p-4 rounded overflow-x-auto max-h-96">
                  {metricsText}
                </pre>
              </details>
            )}
          </div>
        )}
      </div>
    </div>
  );
}
