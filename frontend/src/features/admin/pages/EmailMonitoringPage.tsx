/**
 * EmailMonitoringPage Component
 * Admin dashboard for monitoring email delivery and queue status
 */
import type { EmailHistoryFilters } from '@core/api/admin-emails';
import * as emailsApi from '@core/api/admin-emails';
import { Header } from '@shared/components/Header';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@shared/ui/card';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@shared/ui/tabs';
import { useQuery } from '@tanstack/react-query';
import { Activity, AlertTriangle, CheckCircle2, Clock, Mail, RefreshCw } from '@shared/icons';
import { useState } from 'react';
import { EmailHistoryTable } from '../components/EmailHistoryTable';
import { EmailStatsCard } from '../components/EmailStatsCard';

/**
 * EmailMonitoringPage - Admin dashboard for email monitoring
 */
export function EmailMonitoringPage() {
  const [historyFilters, setHistoryFilters] = useState<EmailHistoryFilters>({
    skip: 0,
    take: 50,
  });

  // Fetch email history
  const {
    data: historyData,
    isLoading: historyLoading,
    error: historyError,
    refetch: refetchHistory,
  } = useQuery({
    queryKey: ['admin-email-history', historyFilters],
    queryFn: () => emailsApi.getEmailHistory(historyFilters),
    staleTime: 30 * 1000, // 30 seconds
  });

  // Fetch email stats
  const {
    data: statsData,
    isLoading: statsLoading,
    error: statsError,
    refetch: refetchStats,
  } = useQuery({
    queryKey: ['admin-email-stats'],
    queryFn: () => emailsApi.getEmailStats(),
    staleTime: 60 * 1000, // 1 minute
  });

  // Fetch queue status
  const {
    data: queueData,
    isLoading: queueLoading,
    error: queueError,
    refetch: refetchQueue,
  } = useQuery({
    queryKey: ['admin-email-queue'],
    queryFn: () => emailsApi.getQueueStatus(),
    staleTime: 10 * 1000, // 10 seconds
    refetchInterval: 30 * 1000, // Auto-refetch every 30 seconds
  });

  const handleRefreshAll = () => {
    refetchHistory();
    refetchStats();
    refetchQueue();
  };

  return (
    <div className="min-h-screen bg-background">
      <Header showSubmitButton={false} />

      <div className="container mx-auto px-4 py-8 space-y-6">
        {/* Page Header */}
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold flex items-center gap-3">
              <Mail className="h-8 w-8" />
              Email Monitoring
            </h1>
            <p className="text-muted-foreground mt-1">
              Monitor email delivery, queue status, and statistics
            </p>
          </div>
          <Button onClick={handleRefreshAll} variant="outline">
            <RefreshCw className="h-4 w-4 mr-2" />
            Refresh All
          </Button>
        </div>

        {/* Queue Status Alert */}
        {queueData && (
          <Card className="border-l-4 border-l-primary">
            <CardHeader className="pb-3">
              <CardTitle className="text-lg flex items-center gap-2">
                <Activity className="h-5 w-5" />
                Queue Status
                {queueData.processorRunning ? (
                  <Badge variant="default" className="ml-2">
                    <CheckCircle2 className="h-3 w-3 mr-1" />
                    Running
                  </Badge>
                ) : (
                  <Badge variant="destructive" className="ml-2">
                    <AlertTriangle className="h-3 w-3 mr-1" />
                    Stopped
                  </Badge>
                )}
              </CardTitle>
            </CardHeader>
            <CardContent>
              <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
                <div className="space-y-1">
                  <div className="flex items-center gap-2 text-sm text-muted-foreground">
                    <Clock className="h-4 w-4" />
                    Pending
                  </div>
                  <div className="text-2xl font-bold text-orange-600 dark:text-orange-400">
                    {queueData.pendingCount}
                  </div>
                </div>
                <div className="space-y-1">
                  <div className="flex items-center gap-2 text-sm text-muted-foreground">
                    <Activity className="h-4 w-4" />
                    Processing
                  </div>
                  <div className="text-2xl font-bold text-blue-600 dark:text-blue-400">
                    {queueData.processingCount}
                  </div>
                </div>
                <div className="space-y-1">
                  <div className="flex items-center gap-2 text-sm text-muted-foreground">
                    <RefreshCw className="h-4 w-4" />
                    Retry Queue
                  </div>
                  <div className="text-2xl font-bold text-yellow-600 dark:text-yellow-400">
                    {queueData.retryCount}
                  </div>
                </div>
                <div className="space-y-1">
                  <div className="text-sm text-muted-foreground">Last Sent</div>
                  <div className="text-sm font-medium">
                    {queueData.lastSentAt
                      ? new Date(queueData.lastSentAt).toLocaleTimeString()
                      : 'N/A'}
                  </div>
                </div>
              </div>

              {queueData.oldestPendingAt && queueData.pendingCount > 0 && (
                <Alert className="mt-4">
                  <AlertTriangle className="h-4 w-4" />
                  <AlertDescription>
                    Oldest pending email from {new Date(queueData.oldestPendingAt).toLocaleString()}{' '}
                    (
                    {Math.round(
                      (Date.now() - new Date(queueData.oldestPendingAt).getTime()) / 60000
                    )}{' '}
                    minutes ago)
                  </AlertDescription>
                </Alert>
              )}
            </CardContent>
          </Card>
        )}

        {queueError && (
          <Alert variant="destructive">
            <AlertTriangle className="h-4 w-4" />
            <AlertDescription>
              Failed to load queue status:{' '}
              {queueError instanceof Error ? queueError.message : 'Unknown error'}
            </AlertDescription>
          </Alert>
        )}

        {/* Main Content Tabs */}
        <Tabs defaultValue="history" className="space-y-4">
          <TabsList>
            <TabsTrigger value="history" className="flex items-center gap-2">
              <Mail className="h-4 w-4" />
              Email History
            </TabsTrigger>
            <TabsTrigger value="stats" className="flex items-center gap-2">
              <Activity className="h-4 w-4" />
              Statistics
            </TabsTrigger>
          </TabsList>

          <TabsContent value="history" className="space-y-4">
            {historyError && (
              <Alert variant="destructive">
                <AlertTriangle className="h-4 w-4" />
                <AlertDescription>
                  Failed to load email history:{' '}
                  {historyError instanceof Error ? historyError.message : 'Unknown error'}
                </AlertDescription>
              </Alert>
            )}

            <EmailHistoryTable
              emails={historyData?.items ?? []}
              totalCount={historyData?.totalCount ?? 0}
              filters={historyFilters}
              onFiltersChange={setHistoryFilters}
              isLoading={historyLoading}
            />
          </TabsContent>

          <TabsContent value="stats" className="space-y-4">
            {statsError && (
              <Alert variant="destructive">
                <AlertTriangle className="h-4 w-4" />
                <AlertDescription>
                  Failed to load statistics:{' '}
                  {statsError instanceof Error ? statsError.message : 'Unknown error'}
                </AlertDescription>
              </Alert>
            )}

            {statsData && <EmailStatsCard stats={statsData} isLoading={statsLoading} />}
          </TabsContent>
        </Tabs>
      </div>
    </div>
  );
}
