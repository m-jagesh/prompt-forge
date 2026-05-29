import type { ModerationAnalyticsResponse } from '@core/api/moderation';
import {
  Area,
  AreaChart,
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

interface ModerationAnalyticsProps {
  data: ModerationAnalyticsResponse;
}

const CHART_COLORS = [
  '#3b82f6', // blue-500
  '#ef4444', // red-500
  '#f59e0b', // amber-500
  '#10b981', // green-500
  '#8b5cf6', // violet-500
  '#ec4899', // pink-500
  '#06b6d4', // cyan-500
];

export const ModerationAnalytics = ({ data }: ModerationAnalyticsProps) => {
  // Format daily data for area chart
  const dailyData = (data.dailyFlagCounts ?? []).map((item) => ({
    date: new Date(item.date).toLocaleDateString('en-US', {
      month: 'short',
      day: 'numeric',
    }),
    count: item.count,
  }));

  // Format reason data for pie chart
  const reasonData = (data.flagsByReason ?? []).map((item, index) => ({
    name: item.reason,
    value: item.count,
    percentage: item.percentage ?? 0,
    fill: CHART_COLORS[index % CHART_COLORS.length],
  }));

  // Format moderator data for bar chart
  const moderatorData = (data.moderatorActivities ?? []).map((mod) => ({
    name: mod.moderatorName.substring(0, 20), // Truncate long names
    resolved: mod.resolved,
    dismissed: mod.dismissed,
  }));

  return (
    <div className="space-y-6">
      {/* Summary Stats - Horizontal Bar */}
      <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
        <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-5 gap-4">
          <div>
            <div className="text-xs text-muted-foreground mb-1">Total Flags</div>
            <div className="text-2xl md:text-3xl font-bold">{data.totalFlags}</div>
          </div>
          <div>
            <div className="text-xs text-muted-foreground mb-1">Pending</div>
            <div className="text-2xl md:text-3xl font-bold text-amber-600">{data.pendingFlags}</div>
          </div>
          <div>
            <div className="text-xs text-muted-foreground mb-1">Resolved</div>
            <div className="text-2xl md:text-3xl font-bold text-green-600">
              {data.resolvedFlags}
            </div>
          </div>
          <div>
            <div className="text-xs text-muted-foreground mb-1">Resolution Rate</div>
            <div className="text-2xl md:text-3xl font-bold">
              {(data.resolutionRatePercentage ?? 0).toFixed(1)}%
            </div>
          </div>
          {data.averageResolutionTimeHours !== null &&
            data.averageResolutionTimeHours !== undefined && (
              <div>
                <div className="text-xs text-muted-foreground mb-1">Avg Resolution Time</div>
                <div className="text-2xl md:text-3xl font-bold">
                  {data.averageResolutionTimeHours.toFixed(1)}h
                </div>
              </div>
            )}
        </div>
      </div>

      {/* Daily Flag Volume Chart */}
      <div className="border-t border-border/50 pt-6">
        <h3 className="text-base md:text-lg font-semibold mb-4">Flag Submission Trend</h3>
        <ResponsiveContainer width="100%" height={280}>
          <AreaChart data={dailyData}>
            <CartesianGrid strokeDasharray="3 3" className="opacity-30" />
            <XAxis
              dataKey="date"
              tick={{ fontSize: 11 }}
              angle={-45}
              textAnchor="end"
              height={70}
            />
            <YAxis tick={{ fontSize: 11 }} />
            <Tooltip
              contentStyle={{
                backgroundColor: 'hsl(var(--background))',
                border: '1px solid hsl(var(--border))',
                borderRadius: '6px',
                fontSize: '12px',
              }}
            />
            <Area
              type="monotone"
              dataKey="count"
              stroke="#3b82f6"
              fill="#3b82f6"
              fillOpacity={0.6}
            />
          </AreaChart>
        </ResponsiveContainer>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Flag Reasons Distribution */}
        {reasonData.length > 0 && (
          <div className="border-t border-border/50 pt-6">
            <h3 className="text-base md:text-lg font-semibold mb-4">Flags by Reason</h3>
            <ResponsiveContainer width="100%" height={280}>
              <PieChart>
                <Pie
                  data={reasonData}
                  cx="50%"
                  cy="50%"
                  labelLine={false}
                  label={(entry) => `${entry.name}: ${(entry.percentage ?? 0).toFixed(1)}%`}
                  outerRadius={80}
                  fill="#8884d8"
                  dataKey="value"
                >
                  {reasonData.map((entry, index) => (
                    <Cell key={`cell-${index}`} fill={entry.fill} />
                  ))}
                </Pie>
                <Tooltip
                  contentStyle={{
                    backgroundColor: 'hsl(var(--background))',
                    border: '1px solid hsl(var(--border))',
                    borderRadius: '6px',
                    fontSize: '12px',
                  }}
                />
                <Legend wrapperStyle={{ fontSize: '12px' }} />
              </PieChart>
            </ResponsiveContainer>
          </div>
        )}

        {/* Moderator Activity */}
        {moderatorData.length > 0 && (
          <div className="border-t border-border/50 pt-6">
            <h3 className="text-base md:text-lg font-semibold mb-4">Moderator Activity</h3>
            <ResponsiveContainer width="100%" height={280}>
              <BarChart data={moderatorData}>
                <CartesianGrid strokeDasharray="3 3" className="opacity-30" />
                <XAxis
                  dataKey="name"
                  tick={{ fontSize: 11 }}
                  angle={-45}
                  textAnchor="end"
                  height={70}
                />
                <YAxis tick={{ fontSize: 11 }} />
                <Tooltip
                  contentStyle={{
                    backgroundColor: 'hsl(var(--background))',
                    border: '1px solid hsl(var(--border))',
                    borderRadius: '6px',
                    fontSize: '12px',
                  }}
                />
                <Legend wrapperStyle={{ fontSize: '12px' }} />
                <Bar dataKey="resolved" fill="#10b981" name="Resolved" />
                <Bar dataKey="dismissed" fill="#ef4444" name="Dismissed" />
              </BarChart>
            </ResponsiveContainer>
          </div>
        )}
      </div>

      {/* Moderator Details Table */}
      {data.moderatorActivities.length > 0 && (
        <div className="border-t border-border/50 pt-6">
          <h3 className="text-base md:text-lg font-semibold mb-4">Moderator Performance</h3>
          <div className="overflow-x-auto">
            <table className="w-full text-sm border-t border-border/50">
              <thead className="bg-muted/20">
                <tr className="text-left border-b border-border/50">
                  <th className="py-3 px-4 font-semibold text-xs">Moderator</th>
                  <th className="py-3 px-4 font-semibold text-xs text-right">Total Reviewed</th>
                  <th className="py-3 px-4 font-semibold text-xs text-right">Resolved</th>
                  <th className="py-3 px-4 font-semibold text-xs text-right">Dismissed</th>
                  <th className="py-3 px-4 font-semibold text-xs text-right">Avg Review Time</th>
                </tr>
              </thead>
              <tbody>
                {data.moderatorActivities.map((mod, index) => (
                  <tr
                    key={mod.moderatorUserId}
                    className={`border-b border-border/30 last:border-0 hover:bg-muted/20 transition-colors ${
                      index % 2 === 0 ? 'bg-muted/5' : ''
                    }`}
                  >
                    <td className="py-3 px-4 text-sm">{mod.moderatorName}</td>
                    <td className="py-3 px-4 text-sm text-right">{mod.totalReviewed}</td>
                    <td className="py-3 px-4 text-sm text-right text-green-600 font-medium">
                      {mod.resolved}
                    </td>
                    <td className="py-3 px-4 text-sm text-right text-red-600 font-medium">
                      {mod.dismissed}
                    </td>
                    <td className="py-3 px-4 text-sm text-right text-muted-foreground">
                      {mod.averageReviewTimeHours !== null &&
                      mod.averageReviewTimeHours !== undefined
                        ? `${mod.averageReviewTimeHours.toFixed(1)}h`
                        : 'N/A'}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
};
