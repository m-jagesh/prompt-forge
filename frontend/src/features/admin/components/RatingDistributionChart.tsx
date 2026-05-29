import { Star } from '@shared/icons';
import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';

interface RatingDistributionChartProps {
  ratingDistribution: Record<number, number>;
  averageRating: number;
  className?: string;
}

/**
 * RatingDistributionChart Component
 * Displays histogram of prompt ratings (1-5 stars)
 * Modern minimal design with subtle backgrounds
 */
export function RatingDistributionChart({
  ratingDistribution,
  averageRating,
  className = '',
}: RatingDistributionChartProps) {
  // Transform rating distribution to chart data
  const chartData = [1, 2, 3, 4, 5].map((rating) => ({
    rating: `${rating} ★`,
    count: ratingDistribution[rating] || 0,
    percentage: 0,
  }));

  // Calculate total ratings and percentages
  const totalRatings = Object.values(ratingDistribution).reduce((sum, count) => sum + count, 0);

  chartData.forEach((item) => {
    const count =
      Object.entries(ratingDistribution).find(([rating]) => `${rating} ★` === item.rating)?.[1] ||
      0;
    item.percentage = totalRatings > 0 ? Math.round((count / totalRatings) * 100) : 0;
  });

  // Custom tooltip
  const CustomTooltip = ({ active, payload }: any) => {
    if (active && payload && payload.length) {
      const data = payload[0].payload;
      return (
        <div className="bg-background border border-border rounded-lg p-3 shadow-lg">
          <p className="font-semibold text-sm">{data.rating}</p>
          <p className="text-sm text-muted-foreground mt-1">
            {data.count.toLocaleString()} ratings ({data.percentage}%)
          </p>
        </div>
      );
    }
    return null;
  };

  return (
    <div className={`space-y-4 ${className}`}>
      {/* Header with Average Rating */}
      <div className="bg-muted/30 border border-border/50 rounded-lg p-4 md:p-5">
        <div className="flex items-center justify-between flex-wrap gap-4">
          <div>
            <p className="text-sm font-medium text-foreground">Rating Distribution</p>
            <p className="text-xs text-muted-foreground mt-0.5">
              {totalRatings.toLocaleString()} total ratings
            </p>
          </div>

          {/* Average Rating Display */}
          <div className="flex items-center gap-3">
            <div className="text-right">
              <p className="text-xs text-muted-foreground">Average Rating</p>
              <div className="flex items-center gap-2 mt-1">
                <Star className="h-5 w-5 fill-yellow-400 text-yellow-400" />
                <p className="text-2xl font-bold">{averageRating.toFixed(1)}</p>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Bar Chart */}
      <div className="bg-muted/10 border border-border/50 rounded-lg p-4 md:p-5">
        <ResponsiveContainer width="100%" height={300}>
          <BarChart data={chartData}>
            <CartesianGrid strokeDasharray="3 3" stroke="hsl(var(--border))" opacity={0.3} />
            <XAxis dataKey="rating" stroke="hsl(var(--muted-foreground))" fontSize={12} />
            <YAxis
              stroke="hsl(var(--muted-foreground))"
              fontSize={12}
              label={{
                value: 'Number of Ratings',
                angle: -90,
                position: 'insideLeft',
                style: {
                  fontSize: 12,
                  fill: 'hsl(var(--muted-foreground))',
                },
              }}
            />
            <Tooltip content={<CustomTooltip />} cursor={{ fill: 'hsl(var(--muted))' }} />
            <Bar dataKey="count" fill="#eab308" radius={[4, 4, 0, 0]} maxBarSize={80} />
          </BarChart>
        </ResponsiveContainer>

        {/* Rating Breakdown */}
        <div className="mt-6 space-y-2">
          {chartData.reverse().map((item) => {
            const count =
              Object.entries(ratingDistribution).find(
                ([rating]) => `${rating} ★` === item.rating
              )?.[1] || 0;
            const barWidth = totalRatings > 0 ? (count / totalRatings) * 100 : 0;

            return (
              <div key={item.rating} className="space-y-1">
                <div className="flex items-center justify-between text-sm">
                  <span className="text-muted-foreground">{item.rating}</span>
                  <span className="font-medium">
                    {count.toLocaleString()} ({item.percentage}%)
                  </span>
                </div>
                <div className="h-2 bg-muted rounded-full overflow-hidden">
                  <div
                    className="h-full bg-yellow-500 transition-all duration-300"
                    style={{ width: `${barWidth}%` }}
                  />
                </div>
              </div>
            );
          })}
        </div>
      </div>
    </div>
  );
}
