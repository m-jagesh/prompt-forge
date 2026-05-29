import { analyzeFunnel, getFunnels } from '@/lib/api/journeys';
import { Button } from '@shared/ui/button';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Skeleton } from '@shared/ui/skeleton';
import { useQuery } from '@tanstack/react-query';
import { BarChart3, Clock, Target, TrendingDown, TrendingUp, Users } from '@shared/icons';
import { useState } from 'react';

/**
 * Admin Journey Funnels Page
 * v1.5: User Journey Tracking - Phase 2 (Nov 8, 2025)
 */
export default function AdminJourneyFunnelsPage() {
  const [selectedFunnelId, setSelectedFunnelId] = useState<string>('discovery-to-engagement');
  const [dateRange, setDateRange] = useState<number>(30); // days

  // Fetch available funnels
  const { data: funnels, isLoading: funnelsLoading } = useQuery({
    queryKey: ['funnels'],
    queryFn: getFunnels,
  });

  // Fetch funnel analysis
  const {
    data: analysis,
    isLoading: analysisLoading,
    refetch,
  } = useQuery({
    queryKey: ['funnel-analysis', selectedFunnelId, dateRange],
    queryFn: () => analyzeFunnel(selectedFunnelId, { days: dateRange }),
    enabled: !!selectedFunnelId,
  });

  if (funnelsLoading) {
    return (
      <div className="space-y-6">
        <Skeleton className="h-10 w-64" />
        <Skeleton className="h-96 w-full" />
      </div>
    );
  }

  const selectedFunnel = funnels?.find((f) => f.id === selectedFunnelId);

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold flex items-center gap-2">
            <Target className="h-8 w-8" />
            Conversion Funnels
          </h1>
          <p className="text-muted-foreground mt-1">
            Analyze user journey conversion rates and identify drop-off points
          </p>
        </div>
      </div>

      {/* Controls */}
      <div className="space-y-4">
        <div>
          <h2 className="text-2xl font-semibold">Analysis Controls</h2>
          <p className="text-sm text-muted-foreground">Select funnel and time range to analyze</p>
        </div>
        <div className="flex gap-4">
          <div className="flex-1">
            <label className="text-sm font-medium mb-2 block">Funnel</label>
            <Select value={selectedFunnelId} onValueChange={setSelectedFunnelId}>
              <SelectTrigger>
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {funnels?.map((funnel) => (
                  <SelectItem key={funnel.id} value={funnel.id}>
                    {funnel.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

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
            <Button size="sm" onClick={() => refetch()} variant="outline">
              <BarChart3 className="h-4 w-4 mr-2" />
              Refresh
            </Button>
          </div>
        </div>
      </div>

      {/* Funnel Description */}
      {selectedFunnel && (
        <div className="bg-muted/20 border border-border/50 rounded-lg p-4">
          <h3 className="text-lg font-semibold">{selectedFunnel.name}</h3>
          <p className="text-sm text-muted-foreground mt-1">{selectedFunnel.description}</p>
        </div>
      )}

      {analysisLoading ? (
        <div className="grid gap-6">
          <Skeleton className="h-32 w-full" />
          <Skeleton className="h-96 w-full" />
        </div>
      ) : analysis ? (
        <>
          {/* Overview Metrics */}
          <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-4">
              <div className="flex items-center gap-3">
                <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
                  <Users className="h-5 w-5 text-muted-foreground" />
                </div>
                <div className="flex-1">
                  <div className="text-2xl font-bold">{analysis.totalStarted.toLocaleString()}</div>
                  <div className="text-sm font-medium text-muted-foreground">Total Started</div>
                  <div className="text-xs text-muted-foreground">
                    Unique sessions entered funnel
                  </div>
                </div>
              </div>

              <div className="flex items-center gap-3">
                <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
                  <Target className="h-5 w-5 text-muted-foreground" />
                </div>
                <div className="flex-1">
                  <div className="text-2xl font-bold">
                    {analysis.totalCompleted.toLocaleString()}
                  </div>
                  <div className="text-sm font-medium text-muted-foreground">Completed</div>
                  <div className="text-xs text-muted-foreground">Reached final step</div>
                </div>
              </div>

              <div className="flex items-center gap-3">
                <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
                  {analysis.overallConversionRate >= 10 ? (
                    <TrendingUp className="h-5 w-5 text-green-600" />
                  ) : (
                    <TrendingDown className="h-5 w-5 text-red-600" />
                  )}
                </div>
                <div className="flex-1">
                  <div className="text-2xl font-bold">{analysis.overallConversionRate}%</div>
                  <div className="text-sm font-medium text-muted-foreground">Conversion Rate</div>
                  <div className="text-xs text-muted-foreground">Overall completion rate</div>
                </div>
              </div>

              <div className="flex items-center gap-3">
                <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
                  <Clock className="h-5 w-5 text-muted-foreground" />
                </div>
                <div className="flex-1">
                  <div className="text-sm font-semibold">{dateRange} days</div>
                  <div className="text-sm font-medium text-muted-foreground">Date Range</div>
                  <div className="text-xs text-muted-foreground">
                    {new Date(analysis.startDate).toLocaleDateString()} -{' '}
                    {new Date(analysis.endDate).toLocaleDateString()}
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* Funnel Visualization */}
          <div className="space-y-4">
            <div>
              <h2 className="text-2xl font-semibold">Funnel Flow</h2>
              <p className="text-sm text-muted-foreground">Step-by-step conversion breakdown</p>
            </div>
            <div className="border border-border/50 rounded-lg p-6 bg-muted/10">
              <div className="space-y-4">
                {analysis.stepResults.map((step, index) => {
                  const widthPercent =
                    analysis.totalStarted > 0 ? (step.count / analysis.totalStarted) * 100 : 0;

                  return (
                    <div key={index} className="space-y-2">
                      <div className="flex items-center justify-between text-sm">
                        <div className="flex items-center gap-2">
                          <span className="font-semibold">Step {index + 1}:</span>
                          <span>{step.stepName}</span>
                        </div>
                        <div className="flex items-center gap-4 text-xs">
                          <span className="font-medium">
                            {step.count.toLocaleString()} sessions
                          </span>
                          {step.averageTimeToReach && step.averageTimeToReach > 0 && (
                            <span className="text-muted-foreground">
                              ~{Math.round(step.averageTimeToReach)}s
                            </span>
                          )}
                        </div>
                      </div>

                      {/* Funnel bar */}
                      <div className="relative h-16 bg-muted rounded-lg overflow-hidden">
                        <div
                          className="absolute left-0 top-0 h-full bg-gradient-to-r from-blue-600 to-blue-400 transition-all duration-500 flex items-center justify-end pr-4"
                          style={{ width: `${widthPercent}%` }}
                        >
                          <span className="text-white font-semibold text-sm">
                            {step.percentOfTotal}%
                          </span>
                        </div>
                      </div>

                      {/* Metrics */}
                      <div className="flex gap-4 text-xs">
                        {index > 0 && (
                          <>
                            <div className="flex items-center gap-1">
                              <TrendingUp className="h-3 w-3 text-green-600" />
                              <span className="text-green-600 font-medium">
                                {step.conversionRate}% converted
                              </span>
                            </div>
                            <div className="flex items-center gap-1">
                              <TrendingDown className="h-3 w-3 text-red-600" />
                              <span className="text-red-600 font-medium">
                                {step.dropOffRate}% dropped off
                              </span>
                            </div>
                          </>
                        )}
                      </div>

                      {index < analysis.stepResults.length - 1 && (
                        <div className="flex justify-center py-1">
                          <div className="text-muted-foreground text-xl">↓</div>
                        </div>
                      )}
                    </div>
                  );
                })}
              </div>
            </div>
          </div>

          {/* Step Details Table */}
          <div className="space-y-4">
            <div>
              <h2 className="text-2xl font-semibold">Step Details</h2>
              <p className="text-sm text-muted-foreground">Detailed metrics for each funnel step</p>
            </div>
            <div className="border border-border/50 rounded-lg p-6 bg-muted/10">
              <div className="overflow-x-auto">
                <table className="w-full">
                  <thead>
                    <tr className="border-b">
                      <th className="text-left py-3 px-4 font-semibold">Step</th>
                      <th className="text-right py-3 px-4 font-semibold">Count</th>
                      <th className="text-right py-3 px-4 font-semibold">% of Total</th>
                      <th className="text-right py-3 px-4 font-semibold">Conversion</th>
                      <th className="text-right py-3 px-4 font-semibold">Drop-off</th>
                      <th className="text-right py-3 px-4 font-semibold">Avg Time</th>
                    </tr>
                  </thead>
                  <tbody>
                    {analysis.stepResults.map((step, index) => (
                      <tr key={index} className="border-b hover:bg-muted/50">
                        <td className="py-3 px-4">
                          <div className="font-medium">{step.stepName}</div>
                        </td>
                        <td className="py-3 px-4 text-right font-medium">
                          {step.count.toLocaleString()}
                        </td>
                        <td className="py-3 px-4 text-right">{step.percentOfTotal}%</td>
                        <td className="py-3 px-4 text-right">
                          {index > 0 ? (
                            <span className="text-green-600 font-medium">
                              {step.conversionRate}%
                            </span>
                          ) : (
                            <span className="text-muted-foreground">-</span>
                          )}
                        </td>
                        <td className="py-3 px-4 text-right">
                          {index > 0 ? (
                            <span className="text-red-600 font-medium">{step.dropOffRate}%</span>
                          ) : (
                            <span className="text-muted-foreground">-</span>
                          )}
                        </td>
                        <td className="py-3 px-4 text-right text-muted-foreground">
                          {step.averageTimeToReach && step.averageTimeToReach > 0
                            ? `${Math.round(step.averageTimeToReach)}s`
                            : '-'}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </>
      ) : (
        <div className="border border-border/50 rounded-lg p-12 text-center text-muted-foreground bg-muted/10">
          Select a funnel and time range to view analysis
        </div>
      )}
    </div>
  );
}
