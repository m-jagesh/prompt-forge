import type { ModerationAnalyticsResponse } from '@core/api/moderation';
import { moderationApi } from '@core/api/moderation';
import { logger } from '@core/utils/logger';
import { ModerationAnalytics } from '@features/admin/components/ModerationAnalytics';
import { AlertCircle, Calendar, Loader2 } from '@shared/icons';
import { Button } from '@shared/ui/button';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { useEffect, useState } from 'react';

type DateRangePreset = '7days' | '30days' | '90days' | 'custom';

export const ModerationAnalyticsPage = () => {
  const [analytics, setAnalytics] = useState<ModerationAnalyticsResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [preset, setPreset] = useState<DateRangePreset>('30days');
  const [startDate, setStartDate] = useState<string>('');
  const [endDate, setEndDate] = useState<string>('');

  const getDateRange = (preset: DateRangePreset): { start: Date; end: Date } => {
    const end = new Date();
    const start = new Date();

    switch (preset) {
      case '7days':
        start.setDate(end.getDate() - 7);
        break;
      case '30days':
        start.setDate(end.getDate() - 30);
        break;
      case '90days':
        start.setDate(end.getDate() - 90);
        break;
      case 'custom':
        // Use custom dates
        return {
          start: startDate
            ? new Date(startDate)
            : new Date(end.getTime() - 30 * 24 * 60 * 60 * 1000),
          end: endDate ? new Date(endDate) : end,
        };
    }

    return { start, end };
  };

  const loadAnalytics = async () => {
    try {
      setLoading(true);
      setError(null);

      const { start, end } = getDateRange(preset);

      logger.log('Loading analytics:', {
        preset,
        startDate: start.toISOString(),
        endDate: end.toISOString(),
      });

      const data = await moderationApi.getAnalytics({
        startDate: start.toISOString(),
        endDate: end.toISOString(),
      });

      logger.log('Analytics loaded successfully:', data);
      setAnalytics(data);
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : 'Failed to load analytics';
      logger.error('Error loading analytics:', err);
      setError(errorMessage);
      setAnalytics(null);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadAnalytics();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [preset]);

  const handlePresetChange = (value: DateRangePreset) => {
    setPreset(value);
  };

  const handleCustomDateApply = () => {
    if (preset === 'custom') {
      loadAnalytics();
    }
  };

  // Format date for input display (YYYY-MM-DD)
  const formatDateForInput = (date: Date): string => {
    return date.toISOString().split('T')[0];
  };

  // Get current date range for display
  const getCurrentDateRange = (): string => {
    const { start, end } = getDateRange(preset);
    const startStr = start.toLocaleDateString('en-US', {
      month: 'short',
      day: 'numeric',
      year: 'numeric',
    });
    const endStr = end.toLocaleDateString('en-US', {
      month: 'short',
      day: 'numeric',
      year: 'numeric',
    });
    return `${startStr} - ${endStr}`;
  };

  return (
    <div className="space-y-6">
      {/* Header Section */}
      <div className="pb-4 border-b border-border/50">
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2">
          <div>
            <h1 className="text-2xl md:text-3xl font-bold mb-1">Moderation Analytics</h1>
            <p className="text-sm text-muted-foreground">
              Platform health metrics and moderation activity overview
            </p>
          </div>
          {!loading && analytics && (
            <div className="text-xs text-muted-foreground sm:text-right">
              <div className="font-medium">{getCurrentDateRange()}</div>
            </div>
          )}
        </div>
      </div>

      {/* Date Range Selector - Optimized Design */}
      <div className="bg-muted/20 border border-border/50 rounded-lg p-3 md:p-4">
        <div className="flex flex-col sm:flex-row gap-3">
          {/* Preset Selector */}
          <div className="flex-1 min-w-[160px] max-w-[240px]">
            <label className="text-xs font-medium mb-1.5 block text-muted-foreground">
              Time Period
            </label>
            <Select value={preset} onValueChange={handlePresetChange}>
              <SelectTrigger className="h-9 text-sm">
                <Calendar className="w-3.5 h-3.5 mr-2 flex-shrink-0" />
                <SelectValue placeholder="Select date range" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="7days">Last 7 Days</SelectItem>
                <SelectItem value="30days">Last 30 Days</SelectItem>
                <SelectItem value="90days">Last 90 Days</SelectItem>
                <SelectItem value="custom">Custom Range</SelectItem>
              </SelectContent>
            </Select>
          </div>

          {/* Custom Date Inputs */}
          {preset === 'custom' && (
            <>
              <div className="flex-1 min-w-[140px]">
                <label
                  htmlFor="start-date"
                  className="text-xs font-medium mb-1.5 block text-muted-foreground"
                >
                  From
                </label>
                <input
                  id="start-date"
                  type="date"
                  value={startDate}
                  onChange={(e) => setStartDate(e.target.value)}
                  max={endDate || formatDateForInput(new Date())}
                  className="w-full h-9 px-3 py-1.5 text-sm border border-input rounded-md bg-background focus:outline-none focus:ring-2 focus:ring-ring focus:ring-offset-2"
                />
              </div>

              <div className="flex-1 min-w-[140px]">
                <label
                  htmlFor="end-date"
                  className="text-xs font-medium mb-1.5 block text-muted-foreground"
                >
                  To
                </label>
                <input
                  id="end-date"
                  type="date"
                  value={endDate}
                  onChange={(e) => setEndDate(e.target.value)}
                  min={startDate}
                  max={formatDateForInput(new Date())}
                  className="w-full h-9 px-3 py-1.5 text-sm border border-input rounded-md bg-background focus:outline-none focus:ring-2 focus:ring-ring focus:ring-offset-2"
                />
              </div>
            </>
          )}

          {/* Action Buttons */}
          <div className="flex items-end gap-2">
            {preset === 'custom' ? (
              <Button
                onClick={handleCustomDateApply}
                size="sm"
                className="h-9 px-4"
                disabled={loading || !startDate || !endDate}
              >
                Apply
              </Button>
            ) : (
              <Button
                onClick={loadAnalytics}
                variant="outline"
                size="sm"
                className="h-9 px-4"
                disabled={loading}
              >
                <svg
                  className={`w-3.5 h-3.5 mr-1.5 ${loading ? 'animate-spin' : ''}`}
                  fill="none"
                  viewBox="0 0 24 24"
                >
                  <path
                    stroke="currentColor"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"
                  />
                </svg>
                Refresh
              </Button>
            )}
          </div>
        </div>
      </div>

      {/* Loading State */}
      {loading && (
        <div className="flex items-center justify-center py-16">
          <Loader2 className="w-6 h-6 animate-spin text-primary" />
          <span className="ml-2 text-sm text-muted-foreground">Loading analytics...</span>
        </div>
      )}

      {/* Error State */}
      {error && (
        <div className="bg-destructive/10 border border-destructive/30 rounded-lg p-4">
          <div className="flex items-start gap-3">
            <AlertCircle className="w-5 h-5 text-destructive mt-0.5 flex-shrink-0" />
            <div className="flex-1">
              <div className="text-sm font-semibold text-destructive mb-1">
                Error Loading Analytics
              </div>
              <div className="text-sm text-destructive/90">{error}</div>
              <Button onClick={loadAnalytics} className="mt-3" variant="outline" size="sm">
                Retry
              </Button>
            </div>
          </div>
        </div>
      )}

      {/* Analytics Display */}
      {!loading && !error && analytics && <ModerationAnalytics data={analytics} />}

      {/* No Data State */}
      {!loading && !error && !analytics && (
        <div className="bg-muted/20 border border-border/50 rounded-lg p-8 text-center">
          <p className="text-sm text-muted-foreground">
            No analytics data available for the selected date range.
          </p>
        </div>
      )}
    </div>
  );
};
