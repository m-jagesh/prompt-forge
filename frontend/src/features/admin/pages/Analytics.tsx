/**
 * Analytics Page (v2)
 * Platform analytics with growth trends and engagement metrics
 * Uses v2 API with PlatformAnalyticsDto
 */

import { adminApiV2, type PlatformAnalyticsDto } from '@core/api/admin-v2';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@shared/ui/card';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Skeleton } from '@shared/ui/skeleton';
import { useQuery } from '@tanstack/react-query';
import { format, subDays } from 'date-fns';
import { AlertCircle, FileText, MessageSquare, TrendingUp, Users } from '@shared/icons';
import { useEffect, useState } from 'react';
import type { DateRange } from 'react-day-picker';
import { DateRangePicker } from '../components/DateRangePicker';
import { EngagementChart } from '../components/EngagementChart';
import { GrowthChart } from '../components/GrowthChart';

type Granularity = 'hour' | 'day' | 'week' | 'month';

/**
 * Analytics Component
 * Displays platform analytics with customizable date range and granularity
 */
export function Analytics() {
  // Default to last 30 days
  const [dateRange, setDateRange] = useState<DateRange | undefined>({
    from: subDays(new Date(), 30),
    to: new Date(),
  });

  const [granularity, setGranularity] = useState<Granularity>('day');

  // Query params for API
  const queryParams = {
    startDate: dateRange?.from ? format(dateRange.from, 'yyyy-MM-dd') : '',
    endDate: dateRange?.to ? format(dateRange.to, 'yyyy-MM-dd') : '',
    granularity,
  };

  // Fetch analytics data
  const {
    data: analytics,
    isLoading,
    error,
    refetch,
  } = useQuery<PlatformAnalyticsDto>({
    queryKey: ['admin', 'analytics', 'platform', queryParams],
    queryFn: () => adminApiV2.getPlatformAnalytics(queryParams),
    enabled: !!dateRange?.from && !!dateRange?.to,
    staleTime: 300000, // 5 minutes
  });

  // Auto-select granularity based on date range
  useEffect(() => {
    if (!dateRange?.from || !dateRange?.to) return;

    const days = Math.ceil(
      (dateRange.to.getTime() - dateRange.from.getTime()) / (1000 * 60 * 60 * 24)
    );

    if (days <= 2) {
      setGranularity('hour');
    } else if (days <= 31) {
      setGranularity('day');
    } else if (days <= 90) {
      setGranularity('week');
    } else {
      setGranularity('month');
    }
  }, [dateRange]);

  // Loading skeleton
  if (isLoading) {
    return (
      <div className="space-y-6">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Platform Analytics</h1>
          <p className="text-muted-foreground mt-2">Loading analytics data...</p>
        </div>

        <div className="flex items-center gap-2">
          <Skeleton className="h-10 w-[150px]" />
          <Skeleton className="h-10 w-[300px]" />
          <Skeleton className="h-10 w-[120px]" />
        </div>

        <div className="space-y-4">
          <Skeleton className="h-[400px]" />
          <Skeleton className="h-[400px]" />
        </div>
      </div>
    );
  }

  // Error state
  if (error) {
    return (
      <div className="space-y-6">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Platform Analytics</h1>
          <p className="text-muted-foreground mt-2">Failed to load analytics data</p>
        </div>
        <Alert variant="destructive">
          <AlertCircle className="h-4 w-4" />
          <AlertDescription className="flex items-center justify-between">
            <span>
              {error instanceof Error ? error.message : 'An error occurred while loading analytics'}
            </span>
            <Button variant="outline" size="sm" onClick={() => refetch()} className="ml-4">
              Retry
            </Button>
          </AlertDescription>
        </Alert>
      </div>
    );
  }

  if (!analytics) {
    return null;
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-3xl font-bold tracking-tight">Platform Analytics</h1>
        <p className="text-muted-foreground mt-2">Growth trends and engagement metrics</p>
      </div>

      {/* Controls */}
      <div className="flex flex-col sm:flex-row items-start sm:items-center gap-4 p-4 border border-border rounded-lg bg-muted/50">
        <DateRangePicker
          dateRange={dateRange}
          onDateRangeChange={setDateRange}
          className="flex-1"
        />

        <div className="flex items-center gap-2">
          <span className="text-sm text-muted-foreground whitespace-nowrap">Granularity:</span>
          <Select value={granularity} onValueChange={(v) => setGranularity(v as Granularity)}>
            <SelectTrigger className="w-[120px]">
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="hour">Hourly</SelectItem>
              <SelectItem value="day">Daily</SelectItem>
              <SelectItem value="week">Weekly</SelectItem>
              <SelectItem value="month">Monthly</SelectItem>
            </SelectContent>
          </Select>
        </div>
      </div>

      {/* Summary Cards */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm font-medium">Data Points</CardTitle>
            <TrendingUp className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{analytics.period.dataPoints}</div>
            <p className="text-xs text-muted-foreground mt-1">
              {analytics.period.granularity} granularity
            </p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm font-medium">User Growth</CardTitle>
            <Users className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">
              {analytics.growth.users.length > 0
                ? analytics.growth.users[analytics.growth.users.length - 1].count.toLocaleString()
                : '0'}
            </div>
            <p className="text-xs text-muted-foreground mt-1">Total users at end of period</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm font-medium">Prompt Growth</CardTitle>
            <FileText className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">
              {analytics.growth.prompts.length > 0
                ? analytics.growth.prompts[
                    analytics.growth.prompts.length - 1
                  ].count.toLocaleString()
                : '0'}
            </div>
            <p className="text-xs text-muted-foreground mt-1">Total prompts at end of period</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm font-medium">Comment Growth</CardTitle>
            <MessageSquare className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">
              {analytics.growth.comments.length > 0
                ? analytics.growth.comments[
                    analytics.growth.comments.length - 1
                  ].count.toLocaleString()
                : '0'}
            </div>
            <p className="text-xs text-muted-foreground mt-1">Total comments at end of period</p>
          </CardContent>
        </Card>
      </div>

      {/* Charts */}
      <GrowthChart data={analytics.growth} />
      <EngagementChart data={analytics.engagement} />

      {/* Footer Info */}
      <Card>
        <CardContent className="pt-6">
          <p className="text-sm text-muted-foreground">
            Last updated: {new Date(analytics.generatedAt).toLocaleString()} • Period:{' '}
            {format(new Date(analytics.period.startDate), 'MMM dd, yyyy')} -{' '}
            {format(new Date(analytics.period.endDate), 'MMM dd, yyyy')}
          </p>
        </CardContent>
      </Card>
    </div>
  );
}
