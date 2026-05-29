/**
 * EngagementChart Component
 * Displays engagement metrics including DAU and content metrics
 */

import type { EngagementAnalyticsDto } from '@core/api/admin-v2';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import {
  ChartContainer,
  ChartTooltip,
  ChartTooltipContent,
  type ChartConfig,
} from '@shared/ui/chart';
import { format } from 'date-fns';
import { Area, AreaChart, CartesianGrid, XAxis, YAxis } from 'recharts';

export interface EngagementChartProps {
  /** Engagement analytics data */
  data: EngagementAnalyticsDto;
  /** Optional className */
  className?: string;
}

// Chart configuration
const chartConfig: ChartConfig = {
  dau: {
    label: 'Daily Active Users',
    color: '#3b82f6', // blue-500
  },
  views: {
    label: 'Views',
    color: '#10b981', // green-500
  },
};

/**
 * EngagementChart - Area chart showing daily active users and views trend
 */
export function EngagementChart({ data, className }: EngagementChartProps) {
  // Merge DAU and views data
  const chartData = data.dailyActiveUsers.map((dauPoint, index) => ({
    date: dauPoint.date,
    dau: dauPoint.count,
    views: data.viewsTrend[index]?.views || 0,
  }));

  // Format date for display
  const formatXAxis = (dateStr: string) => {
    try {
      const date = new Date(dateStr);
      return format(date, 'MMM dd');
    } catch {
      return dateStr;
    }
  };

  // Calculate averages
  const avgDAU = chartData.reduce((sum, point) => sum + point.dau, 0) / chartData.length || 0;
  const avgViews = chartData.reduce((sum, point) => sum + point.views, 0) / chartData.length || 0;

  return (
    <Card className={className}>
      <CardHeader>
        <CardTitle>Engagement Metrics</CardTitle>
        <CardDescription>Daily active users and platform views</CardDescription>
      </CardHeader>
      <CardContent>
        {/* Summary Stats */}
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
          <div className="space-y-1">
            <p className="text-sm text-muted-foreground">Avg. DAU</p>
            <p className="text-2xl font-bold">{Math.round(avgDAU).toLocaleString()}</p>
          </div>
          <div className="space-y-1">
            <p className="text-sm text-muted-foreground">Avg. Views</p>
            <p className="text-2xl font-bold">{Math.round(avgViews).toLocaleString()}</p>
          </div>
          <div className="space-y-1">
            <p className="text-sm text-muted-foreground">Avg. Votes/Prompt</p>
            <p className="text-2xl font-bold">{data.averageVotesPerPrompt.toFixed(1)}</p>
          </div>
          <div className="space-y-1">
            <p className="text-sm text-muted-foreground">Avg. Comments/Prompt</p>
            <p className="text-2xl font-bold">{data.averageCommentsPerPrompt.toFixed(1)}</p>
          </div>
        </div>

        {/* Area Chart */}
        <ChartContainer config={chartConfig} className="h-[300px]">
          <AreaChart data={chartData}>
            <defs>
              <linearGradient id="colorDAU" x1="0" y1="0" x2="0" y2="1">
                <stop offset="5%" stopColor="var(--color-dau)" stopOpacity={0.3} />
                <stop offset="95%" stopColor="var(--color-dau)" stopOpacity={0} />
              </linearGradient>
              <linearGradient id="colorViews" x1="0" y1="0" x2="0" y2="1">
                <stop offset="5%" stopColor="var(--color-views)" stopOpacity={0.3} />
                <stop offset="95%" stopColor="var(--color-views)" stopOpacity={0} />
              </linearGradient>
            </defs>
            <CartesianGrid strokeDasharray="3 3" className="stroke-muted" />
            <XAxis dataKey="date" tickFormatter={formatXAxis} className="text-xs" />
            <YAxis yAxisId="left" className="text-xs" />
            <YAxis yAxisId="right" orientation="right" className="text-xs" />
            <ChartTooltip content={<ChartTooltipContent />} />
            <Area
              yAxisId="left"
              type="monotone"
              dataKey="dau"
              stroke="var(--color-dau)"
              fill="url(#colorDAU)"
              strokeWidth={2}
            />
            <Area
              yAxisId="right"
              type="monotone"
              dataKey="views"
              stroke="var(--color-views)"
              fill="url(#colorViews)"
              strokeWidth={2}
            />
          </AreaChart>
        </ChartContainer>
      </CardContent>
    </Card>
  );
}
