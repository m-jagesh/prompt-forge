/**
 * GrowthChart Component
 * Displays growth trends for users, prompts, and comments
 * Modern minimal design - no Card wrapper, uses subtle backgrounds
 */

import type { GrowthAnalyticsDto } from '@core/api/admin-v2';
import {
  ChartContainer,
  ChartLegend,
  ChartLegendContent,
  ChartTooltip,
  ChartTooltipContent,
  type ChartConfig,
} from '@shared/ui/chart';
import { format } from 'date-fns';
import { TrendingUp } from '@shared/icons';
import { CartesianGrid, Line, LineChart, XAxis, YAxis } from 'recharts';

export interface GrowthChartProps {
  /** Growth analytics data */
  data: GrowthAnalyticsDto;
  /** Optional className */
  className?: string;
}

// Chart configuration with distinct colors for each metric
const chartConfig: ChartConfig = {
  users: {
    label: 'Users',
    color: '#3b82f6', // blue-500
  },
  prompts: {
    label: 'Prompts',
    color: '#10b981', // green-500
  },
  comments: {
    label: 'Comments',
    color: '#8b5cf6', // violet-500
  },
};

/**
 * GrowthChart - Line chart showing user, prompt, and comment growth over time
 * Follows modern minimal design: no card wrapper, subtle backgrounds, clean sections
 */
export function GrowthChart({ data, className = '' }: GrowthChartProps) {
  // Merge all time series data into a single array
  const chartData = data.users.map((userPoint, index) => ({
    date: userPoint.date,
    users: userPoint.count,
    prompts: data.prompts[index]?.count || 0,
    comments: data.comments[index]?.count || 0,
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

  // Calculate totals and growth for display
  const latestData = chartData[chartData.length - 1];
  const firstData = chartData[0];
  const totalUsers = latestData?.users || 0;
  const totalPrompts = latestData?.prompts || 0;
  const totalComments = latestData?.comments || 0;

  // Calculate growth percentages
  const userGrowth = firstData?.users
    ? Math.round(((totalUsers - firstData.users) / firstData.users) * 100)
    : 0;
  const promptGrowth = firstData?.prompts
    ? Math.round(((totalPrompts - firstData.prompts) / firstData.prompts) * 100)
    : 0;
  const commentGrowth = firstData?.comments
    ? Math.round(((totalComments - firstData.comments) / firstData.comments) * 100)
    : 0;

  return (
    <div className={`space-y-4 ${className}`}>
      {/* Summary Stats Bar - Modern minimal design with subtle background */}
      <div className="bg-muted/30 border border-border/50 rounded-lg p-4 md:p-5">
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
          {/* Users Stat */}
          <div className="flex items-start gap-3">
            <div className="h-10 w-10 rounded-lg bg-blue-500/10 flex items-center justify-center flex-shrink-0">
              <TrendingUp className="h-5 w-5 text-blue-600 dark:text-blue-400" />
            </div>
            <div className="flex-1 min-w-0">
              <p className="text-xs text-muted-foreground">Total Users</p>
              <div className="flex items-baseline gap-2 mt-0.5">
                <p className="text-2xl font-bold">{totalUsers.toLocaleString()}</p>
                {userGrowth > 0 && (
                  <span className="text-xs text-green-600 dark:text-green-400">+{userGrowth}%</span>
                )}
              </div>
            </div>
          </div>

          {/* Prompts Stat */}
          <div className="flex items-start gap-3">
            <div className="h-10 w-10 rounded-lg bg-green-500/10 flex items-center justify-center flex-shrink-0">
              <TrendingUp className="h-5 w-5 text-green-600 dark:text-green-400" />
            </div>
            <div className="flex-1 min-w-0">
              <p className="text-xs text-muted-foreground">Total Prompts</p>
              <div className="flex items-baseline gap-2 mt-0.5">
                <p className="text-2xl font-bold">{totalPrompts.toLocaleString()}</p>
                {promptGrowth > 0 && (
                  <span className="text-xs text-green-600 dark:text-green-400">
                    +{promptGrowth}%
                  </span>
                )}
              </div>
            </div>
          </div>

          {/* Comments Stat */}
          <div className="flex items-start gap-3">
            <div className="h-10 w-10 rounded-lg bg-violet-500/10 flex items-center justify-center flex-shrink-0">
              <TrendingUp className="h-5 w-5 text-violet-600 dark:text-violet-400" />
            </div>
            <div className="flex-1 min-w-0">
              <p className="text-xs text-muted-foreground">Total Comments</p>
              <div className="flex items-baseline gap-2 mt-0.5">
                <p className="text-2xl font-bold">{totalComments.toLocaleString()}</p>
                {commentGrowth > 0 && (
                  <span className="text-xs text-green-600 dark:text-green-400">
                    +{commentGrowth}%
                  </span>
                )}
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Chart Section - Subtle background, no heavy card */}
      <div className="bg-muted/10 border border-border/50 rounded-lg p-4 md:p-5">
        <div className="mb-4">
          <p className="text-sm font-medium text-foreground">Growth Trends</p>
          <p className="text-xs text-muted-foreground mt-0.5">
            {chartData.length} data points over time
          </p>
        </div>

        {/* Line Chart */}
        <ChartContainer config={chartConfig} className="h-[400px] w-full">
          <LineChart data={chartData}>
            <CartesianGrid strokeDasharray="3 3" className="stroke-border/50" opacity={0.3} />
            <XAxis
              dataKey="date"
              tickFormatter={formatXAxis}
              className="text-xs"
              stroke="hsl(var(--muted-foreground))"
              fontSize={12}
            />
            <YAxis className="text-xs" stroke="hsl(var(--muted-foreground))" fontSize={12} />
            <ChartTooltip content={<ChartTooltipContent />} />
            <ChartLegend content={<ChartLegendContent />} />
            <Line
              type="monotone"
              dataKey="users"
              stroke="var(--color-users)"
              strokeWidth={2}
              dot={false}
            />
            <Line
              type="monotone"
              dataKey="prompts"
              stroke="var(--color-prompts)"
              strokeWidth={2}
              dot={false}
            />
            <Line
              type="monotone"
              dataKey="comments"
              stroke="var(--color-comments)"
              strokeWidth={2}
              dot={false}
            />
          </LineChart>
        </ChartContainer>
      </div>
    </div>
  );
}
