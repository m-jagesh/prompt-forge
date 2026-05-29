import { adminApiV2 } from '@core/api/admin-v2';
import { Button } from '@shared/ui/button';
import { useQuery } from '@tanstack/react-query';
import { Activity, AlertCircle, Download, Loader2, TrendingUp } from '@shared/icons';
import { useState } from 'react';
import { GrowthChart } from '../components/GrowthChart';
import { MostActiveUsers } from '../components/MostActiveUsers';
import { MostPopularPrompts } from '../components/MostPopularPrompts';
import { RatingDistributionChart } from '../components/RatingDistributionChart';

/**
 * AnalyticsPage - Comprehensive analytics dashboard
 * Displays growth trends, rating distribution, top content, and user metrics
 */
export function AnalyticsPage() {
  const [dateRange] = useState({
    startDate: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString(),
    endDate: new Date().toISOString(),
  });

  // Fetch platform analytics (growth, engagement, quality)
  const {
    data: platformAnalytics,
    isLoading: isLoadingPlatform,
    error: platformError,
  } = useQuery({
    queryKey: ['admin', 'analytics', 'platform', dateRange],
    queryFn: () =>
      adminApiV2.getPlatformAnalytics({
        startDate: dateRange.startDate,
        endDate: dateRange.endDate,
        granularity: 'day',
      }),
    staleTime: 5 * 60 * 1000, // 5 minutes
  });

  // Fetch user activity analytics
  const { data: userAnalytics, isLoading: isLoadingUsers } = useQuery({
    queryKey: ['admin', 'analytics', 'users', '30d'],
    queryFn: () =>
      adminApiV2.getUserAnalytics({
        period: '30d',
        sortBy: 'activity',
        limit: 10,
      }),
    staleTime: 5 * 60 * 1000,
  });

  // Export to CSV function
  const handleExportCSV = () => {
    if (!platformAnalytics) return;

    // Prepare CSV data
    const csvRows = [];

    // Header
    csvRows.push(['Metric', 'Value'].join(','));

    // Growth data
    csvRows.push(
      [
        'Total Users',
        platformAnalytics.growth.users[platformAnalytics.growth.users.length - 1]?.count || 0,
      ].join(',')
    );
    csvRows.push(
      [
        'Total Prompts',
        platformAnalytics.growth.prompts[platformAnalytics.growth.prompts.length - 1]?.count || 0,
      ].join(',')
    );
    csvRows.push(
      [
        'Total Comments',
        platformAnalytics.growth.comments[platformAnalytics.growth.comments.length - 1]?.count || 0,
      ].join(',')
    );

    // Quality data
    if (platformAnalytics.quality) {
      csvRows.push(
        ['Average Rating', platformAnalytics.quality.averagePromptRating.toFixed(2)].join(',')
      );

      // Rating distribution
      csvRows.push(['', ''].join(','));
      csvRows.push(['Rating Distribution', 'Count'].join(','));
      Object.entries(platformAnalytics.quality.ratingDistribution).forEach(([rating, count]) => {
        csvRows.push([`${rating} Stars`, count].join(','));
      });
    }

    // Create CSV blob and download
    const csvContent = csvRows.join('\n');
    const blob = new Blob([csvContent], { type: 'text/csv' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `analytics-export-${new Date().toISOString().split('T')[0]}.csv`;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    window.URL.revokeObjectURL(url);
  };

  const isLoading = isLoadingPlatform || isLoadingUsers;

  return (
    <div className="space-y-8">
      {/* Header Section */}
      <div className="flex items-center justify-between pb-6 border-b border-border/50">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Advanced Analytics</h1>
          <p className="text-muted-foreground mt-2">
            Comprehensive insights into platform growth, content quality, and user engagement
          </p>
        </div>

        {/* Export Button */}
        <Button onClick={handleExportCSV} disabled={!platformAnalytics} variant="outline" size="sm">
          <Download className="h-4 w-4 mr-2" />
          Export CSV
        </Button>
      </div>

      {/* Error State */}
      {platformError && (
        <div className="bg-destructive/10 border border-destructive/20 rounded-lg p-6">
          <div className="flex items-center gap-3">
            <AlertCircle className="h-5 w-5 text-destructive flex-shrink-0" />
            <div>
              <h3 className="font-semibold text-destructive">Failed to load analytics</h3>
              <p className="text-sm text-muted-foreground mt-1">
                {platformError instanceof Error
                  ? platformError.message
                  : 'An error occurred while loading analytics data'}
              </p>
            </div>
          </div>
        </div>
      )}

      {/* Loading State */}
      {isLoading ? (
        <div className="flex items-center justify-center py-16">
          <div className="flex flex-col items-center gap-4">
            <Loader2 className="h-10 w-10 animate-spin text-primary" />
            <p className="text-sm text-muted-foreground">Loading analytics data...</p>
          </div>
        </div>
      ) : (
        <>
          {/* Platform Growth Section */}
          <div className="space-y-4">
            <div>
              <h2 className="text-lg font-semibold">Platform Growth</h2>
              <p className="text-sm text-muted-foreground mt-1">
                User, prompt, and comment growth trends over the last 30 days
              </p>
            </div>

            {platformAnalytics?.growth ? (
              <GrowthChart data={platformAnalytics.growth} />
            ) : (
              <div className="bg-muted/10 border border-border/50 rounded-lg p-12">
                <div className="text-center">
                  <Activity className="h-12 w-12 text-muted-foreground/20 mx-auto mb-3" />
                  <p className="text-sm text-muted-foreground">No growth data available</p>
                </div>
              </div>
            )}
          </div>

          {/* Rating Distribution Section */}
          {platformAnalytics?.quality && (
            <div className="space-y-4">
              <div>
                <h2 className="text-lg font-semibold">Content Quality</h2>
                <p className="text-sm text-muted-foreground mt-1">
                  Rating distribution and average ratings across all prompts
                </p>
              </div>

              <RatingDistributionChart
                ratingDistribution={platformAnalytics.quality.ratingDistribution}
                averageRating={platformAnalytics.quality.averagePromptRating}
              />
            </div>
          )}

          {/* Engagement Metrics */}
          {platformAnalytics?.engagement && (
            <div className="space-y-4">
              <div>
                <h2 className="text-lg font-semibold">Engagement Metrics</h2>
                <p className="text-sm text-muted-foreground mt-1">
                  User engagement and interaction patterns
                </p>
              </div>

              <div className="grid gap-4 md:grid-cols-3">
                <div className="bg-muted/20 border border-border/50 rounded-lg p-4 md:p-5">
                  <div className="flex items-start gap-3">
                    <div className="h-10 w-10 rounded-lg bg-blue-500/10 flex items-center justify-center flex-shrink-0">
                      <TrendingUp className="h-5 w-5 text-blue-600 dark:text-blue-400" />
                    </div>
                    <div>
                      <p className="text-xs text-muted-foreground">Avg. Votes per Prompt</p>
                      <p className="text-2xl font-bold mt-1">
                        {platformAnalytics.engagement.averageVotesPerPrompt.toFixed(1)}
                      </p>
                    </div>
                  </div>
                </div>

                <div className="bg-muted/20 border border-border/50 rounded-lg p-4 md:p-5">
                  <div className="flex items-start gap-3">
                    <div className="h-10 w-10 rounded-lg bg-green-500/10 flex items-center justify-center flex-shrink-0">
                      <TrendingUp className="h-5 w-5 text-green-600 dark:text-green-400" />
                    </div>
                    <div>
                      <p className="text-xs text-muted-foreground">Avg. Comments per Prompt</p>
                      <p className="text-2xl font-bold mt-1">
                        {platformAnalytics.engagement.averageCommentsPerPrompt.toFixed(1)}
                      </p>
                    </div>
                  </div>
                </div>

                <div className="bg-muted/20 border border-border/50 rounded-lg p-4 md:p-5">
                  <div className="flex items-start gap-3">
                    <div className="h-10 w-10 rounded-lg bg-violet-500/10 flex items-center justify-center flex-shrink-0">
                      <Activity className="h-5 w-5 text-violet-600 dark:text-violet-400" />
                    </div>
                    <div>
                      <p className="text-xs text-muted-foreground">Daily Active Users</p>
                      <p className="text-2xl font-bold mt-1">
                        {platformAnalytics.engagement.dailyActiveUsers[
                          platformAnalytics.engagement.dailyActiveUsers.length - 1
                        ]?.count || 0}
                      </p>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          )}

          {/* User Retention */}
          {userAnalytics?.retention && (
            <div className="space-y-4">
              <div>
                <h2 className="text-lg font-semibold">User Retention</h2>
                <p className="text-sm text-muted-foreground mt-1">
                  User retention rates over different time periods
                </p>
              </div>

              <div className="grid gap-4 md:grid-cols-4">
                <div className="bg-muted/20 border border-border/50 rounded-lg p-4 md:p-5">
                  <p className="text-xs text-muted-foreground">Day 1 Retention</p>
                  <p className="text-3xl font-bold mt-2">{userAnalytics.retention.day1}%</p>
                </div>

                <div className="bg-muted/20 border border-border/50 rounded-lg p-4 md:p-5">
                  <p className="text-xs text-muted-foreground">Day 7 Retention</p>
                  <p className="text-3xl font-bold mt-2">{userAnalytics.retention.day7}%</p>
                </div>

                <div className="bg-muted/20 border border-border/50 rounded-lg p-4 md:p-5">
                  <p className="text-xs text-muted-foreground">Day 30 Retention</p>
                  <p className="text-3xl font-bold mt-2">{userAnalytics.retention.day30}%</p>
                </div>

                <div className="bg-muted/20 border border-border/50 rounded-lg p-4 md:p-5">
                  <p className="text-xs text-muted-foreground">Returning Users</p>
                  <p className="text-3xl font-bold mt-2">
                    {userAnalytics.retention.returningUsers.toLocaleString()}
                  </p>
                </div>
              </div>
            </div>
          )}

          {/* Top Contributors & Popular Prompts */}
          <div className="grid gap-6 lg:grid-cols-2">
            {/* Most Active Users */}
            <div className="space-y-4">
              <div>
                <h2 className="text-lg font-semibold">Top Contributors</h2>
                <p className="text-sm text-muted-foreground mt-1">
                  Most active users in the last 30 days
                </p>
              </div>

              <MostActiveUsers contributors={userAnalytics?.topContributors || []} />
            </div>

            {/* Most Popular Prompts */}
            <div className="space-y-4">
              <div>
                <h2 className="text-lg font-semibold">Popular Prompts</h2>
                <p className="text-sm text-muted-foreground mt-1">
                  Most copied prompts on the platform
                </p>
              </div>

              <MostPopularPrompts prompts={platformAnalytics?.quality?.mostCopiedPrompts || []} />
            </div>
          </div>
        </>
      )}
    </div>
  );
}
