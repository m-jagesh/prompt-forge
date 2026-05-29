/**
 * EmailStatsCard Component
 * Displays email delivery statistics with visual indicators
 */
import type { EmailStatsResponse } from '@core/api/admin-emails';
import { Badge } from '@shared/ui/badge';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import { Progress } from '@shared/ui/progress';
import {
  Activity,
  CheckCircle2,
  Clock,
  Mail,
  TrendingDown,
  TrendingUp,
  XCircle,
} from '@shared/icons';

export interface EmailStatsCardProps {
  /** Email statistics data */
  stats: EmailStatsResponse;
  /** Whether data is loading */
  isLoading?: boolean;
}

/**
 * EmailStatsCard - Displays comprehensive email delivery statistics
 */
export function EmailStatsCard({ stats, isLoading = false }: EmailStatsCardProps) {
  if (isLoading) {
    return (
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Activity className="h-5 w-5" />
            Email Statistics
          </CardTitle>
        </CardHeader>
        <CardContent>
          <div className="text-center py-8 text-muted-foreground">Loading statistics...</div>
        </CardContent>
      </Card>
    );
  }

  const hasData = stats.totalQueued > 0;

  return (
    <Card>
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <Activity className="h-5 w-5" />
          Email Statistics
        </CardTitle>
        {(stats.fromDate || stats.toDate) && (
          <CardDescription>
            {stats.fromDate && `From ${new Date(stats.fromDate).toLocaleDateString()}`}
            {stats.fromDate && stats.toDate && ' • '}
            {stats.toDate && `To ${new Date(stats.toDate).toLocaleDateString()}`}
          </CardDescription>
        )}
      </CardHeader>
      <CardContent className="space-y-6">
        {/* Overview Cards */}
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
          {/* Total Queued */}
          <div className="space-y-2">
            <div className="flex items-center gap-2 text-sm text-muted-foreground">
              <Mail className="h-4 w-4" />
              Total Queued
            </div>
            <div className="text-2xl font-bold">{stats.totalQueued.toLocaleString()}</div>
          </div>

          {/* Total Sent */}
          <div className="space-y-2">
            <div className="flex items-center gap-2 text-sm text-green-600 dark:text-green-400">
              <CheckCircle2 className="h-4 w-4" />
              Sent
            </div>
            <div className="text-2xl font-bold text-green-600 dark:text-green-400">
              {stats.totalSent.toLocaleString()}
            </div>
          </div>

          {/* Total Failed */}
          <div className="space-y-2">
            <div className="flex items-center gap-2 text-sm text-red-600 dark:text-red-400">
              <XCircle className="h-4 w-4" />
              Failed
            </div>
            <div className="text-2xl font-bold text-red-600 dark:text-red-400">
              {stats.totalFailed.toLocaleString()}
            </div>
          </div>

          {/* Total Pending */}
          <div className="space-y-2">
            <div className="flex items-center gap-2 text-sm text-orange-600 dark:text-orange-400">
              <Clock className="h-4 w-4" />
              Pending
            </div>
            <div className="text-2xl font-bold text-orange-600 dark:text-orange-400">
              {stats.totalPending.toLocaleString()}
            </div>
          </div>
        </div>

        {/* Success/Failure Rates */}
        {hasData && (
          <div className="space-y-4 pt-4 border-t">
            <div className="space-y-2">
              <div className="flex items-center justify-between text-sm">
                <span className="flex items-center gap-2 text-green-600 dark:text-green-400">
                  <TrendingUp className="h-4 w-4" />
                  Success Rate
                </span>
                <span className="font-semibold">{stats.successRate.toFixed(2)}%</span>
              </div>
              <Progress value={stats.successRate} className="h-2 bg-green-100 dark:bg-green-950">
                <div
                  className="h-full bg-green-600 dark:bg-green-400 transition-all"
                  style={{ width: `${stats.successRate}%` }}
                />
              </Progress>
            </div>

            <div className="space-y-2">
              <div className="flex items-center justify-between text-sm">
                <span className="flex items-center gap-2 text-red-600 dark:text-red-400">
                  <TrendingDown className="h-4 w-4" />
                  Failure Rate
                </span>
                <span className="font-semibold">{stats.failureRate.toFixed(2)}%</span>
              </div>
              <Progress value={stats.failureRate} className="h-2 bg-red-100 dark:bg-red-950">
                <div
                  className="h-full bg-red-600 dark:bg-red-400 transition-all"
                  style={{ width: `${stats.failureRate}%` }}
                />
              </Progress>
            </div>

            <div className="flex items-center justify-between text-sm pt-2 border-t">
              <span className="text-muted-foreground">Average Attempts</span>
              <span className="font-semibold">{stats.averageAttempts.toFixed(2)}</span>
            </div>
          </div>
        )}

        {/* Breakdown by Type */}
        {Object.keys(stats.countsByType).length > 0 && (
          <div className="space-y-3 pt-4 border-t">
            <h4 className="text-sm font-semibold">By Email Type</h4>
            <div className="flex flex-wrap gap-2">
              {Object.entries(stats.countsByType)
                .sort(([, a], [, b]) => b - a)
                .slice(0, 8)
                .map(([type, count]) => (
                  <Badge key={type} variant="outline" className="flex items-center gap-2">
                    <span className="font-mono text-xs">{type}</span>
                    <span className="font-semibold">{count.toLocaleString()}</span>
                  </Badge>
                ))}
            </div>
          </div>
        )}

        {/* Breakdown by Status */}
        {Object.keys(stats.countsByStatus).length > 0 && (
          <div className="space-y-3 pt-4 border-t">
            <h4 className="text-sm font-semibold">By Status</h4>
            <div className="grid grid-cols-2 md:grid-cols-4 gap-2">
              {Object.entries(stats.countsByStatus).map(([status, count]) => (
                <div
                  key={status}
                  className="flex flex-col items-center gap-1 p-3 rounded-lg border border-border bg-muted/30"
                >
                  <span className="text-xs text-muted-foreground">{status}</span>
                  <span className="text-lg font-bold">{count.toLocaleString()}</span>
                </div>
              ))}
            </div>
          </div>
        )}

        {!hasData && (
          <div className="text-center py-8 text-muted-foreground">
            No email data available for the selected period
          </div>
        )}
      </CardContent>
    </Card>
  );
}
