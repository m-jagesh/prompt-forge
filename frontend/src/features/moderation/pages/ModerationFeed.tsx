/**
 * ModerationFeed Page
 * Main moderation interface for reviewing and acting on flagged content
 */

import type { ModerationFeedItemDto, UnifiedModerationFeedQuery } from '@core/api/moderation-v2';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import { Skeleton } from '@shared/ui/skeleton';
import { AlertCircle, AlertTriangle, CheckCircle, EyeOff, Shield } from '@shared/icons';
import { useState } from 'react';
import { BulkActions } from '../components/BulkActions';
import { FeedFilters } from '../components/FeedFilters';
import { FeedItem } from '../components/FeedItem';
import {
  useBulkModerate,
  useDismissFlag,
  useHideContent,
  useModerationFeed,
  useResolveFlag,
} from '../hooks/useModerationFeed';

export function ModerationFeed() {
  // Filter state
  const [filters, setFilters] = useState<UnifiedModerationFeedQuery>({
    type: 'all',
    status: 'pending',
    contentType: 'all',
    sortBy: 'priority',
    page: 1,
    pageSize: 20,
  });

  // Selection state
  const [selectedFlagIds, setSelectedFlagIds] = useState<string[]>([]);

  // Fetch feed
  const {
    data: feed,
    isLoading: isFeedLoading,
    error: feedError,
  } = useModerationFeed(filters, {
    refetchInterval: 30_000, // Refetch every 30 seconds
  });

  // Mutations
  const bulkModerateMutation = useBulkModerate();
  const resolveMutation = useResolveFlag();
  const dismissMutation = useDismissFlag();
  const hideMutation = useHideContent();

  const isLoading =
    isFeedLoading ||
    bulkModerateMutation.isPending ||
    resolveMutation.isPending ||
    dismissMutation.isPending ||
    hideMutation.isPending;

  // Handlers
  const handleSelectionChange = (itemId: string, selected: boolean) => {
    setSelectedFlagIds((prev) =>
      selected ? [...prev, itemId] : prev.filter((id) => id !== itemId)
    );
  };

  const handleClearSelection = () => {
    setSelectedFlagIds([]);
  };

  const handleBulkResolve = () => {
    bulkModerateMutation.mutate(
      {
        flagIds: selectedFlagIds,
        action: 'resolve',
        reason: 'Bulk resolved - no violations found',
      },
      {
        onSuccess: () => setSelectedFlagIds([]),
      }
    );
  };

  const handleBulkDismiss = () => {
    bulkModerateMutation.mutate(
      {
        flagIds: selectedFlagIds,
        action: 'dismiss',
        reason: 'Bulk dismissed - false reports',
      },
      {
        onSuccess: () => setSelectedFlagIds([]),
      }
    );
  };

  const handleBulkHideContent = () => {
    bulkModerateMutation.mutate(
      {
        flagIds: selectedFlagIds,
        action: 'hide_content',
        reason: 'Content violates community guidelines',
      },
      {
        onSuccess: () => setSelectedFlagIds([]),
      }
    );
  };

  const handleResolve = (item: ModerationFeedItemDto) => {
    resolveMutation.mutate({
      flagId: item.id,
      notes: 'Reviewed - no violation',
    });
  };

  const handleDismiss = (item: ModerationFeedItemDto) => {
    dismissMutation.mutate({
      flagId: item.id,
      notes: 'False report',
    });
  };

  const handleHideContent = (item: ModerationFeedItemDto) => {
    if (!confirm('Are you sure you want to hide this content?')) {
      return;
    }
    hideMutation.mutate({
      flagId: item.id,
      reason: 'Violates community guidelines',
    });
  };

  const handlePageChange = (newPage: number) => {
    setFilters((prev) => ({ ...prev, page: newPage }));
    setSelectedFlagIds([]); // Clear selection on page change
  };

  return (
    <div className="container mx-auto py-6 space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-3xl font-bold flex items-center gap-2">
          <Shield className="h-8 w-8" />
          Moderation Feed
        </h1>
        <p className="text-muted-foreground mt-1">
          Review flagged content, hidden items, and recent moderation actions
        </p>
      </div>

      {/* Summary Cards */}
      {feed?.summary && (
        <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
          <Card>
            <CardHeader className="pb-3">
              <CardDescription>Pending Flags</CardDescription>
              <CardTitle className="text-3xl flex items-center gap-2">
                <AlertTriangle className="h-6 w-6 text-yellow-600" />
                {feed.summary.pendingFlags}
              </CardTitle>
            </CardHeader>
          </Card>

          <Card>
            <CardHeader className="pb-3">
              <CardDescription>Hidden Content</CardDescription>
              <CardTitle className="text-3xl flex items-center gap-2">
                <EyeOff className="h-6 w-6 text-red-600" />
                {feed.summary.hiddenContent}
              </CardTitle>
            </CardHeader>
          </Card>

          <Card>
            <CardHeader className="pb-3">
              <CardDescription>Actions Today</CardDescription>
              <CardTitle className="text-3xl flex items-center gap-2">
                <CheckCircle className="h-6 w-6 text-green-600" />
                {feed.summary.actionsToday}
              </CardTitle>
            </CardHeader>
          </Card>

          <Card>
            <CardHeader className="pb-3">
              <CardDescription>Avg Response Time</CardDescription>
              <CardTitle className="text-3xl flex items-center gap-2">
                <AlertCircle className="h-6 w-6 text-blue-600" />
                {feed.summary.averageResponseTimeHours.toFixed(1)}h
              </CardTitle>
            </CardHeader>
          </Card>
        </div>
      )}

      {/* Filters */}
      <FeedFilters filters={filters} onFiltersChange={setFilters} isLoading={isLoading} />

      {/* Bulk Actions */}
      <BulkActions
        selectedFlagIds={selectedFlagIds}
        onClearSelection={handleClearSelection}
        onBulkResolve={handleBulkResolve}
        onBulkDismiss={handleBulkDismiss}
        onBulkHideContent={handleBulkHideContent}
        isLoading={isLoading}
      />

      {/* Feed Items */}
      <Card>
        <CardHeader>
          <CardTitle>Feed Items</CardTitle>
          <CardDescription>
            {feed ? (
              <>
                Showing {((filters.page || 1) - 1) * (filters.pageSize || 20) + 1}-
                {Math.min(
                  (filters.page || 1) * (filters.pageSize || 20),
                  feed.pagination.totalCount
                )}{' '}
                of {feed.pagination.totalCount} items
              </>
            ) : (
              'Loading...'
            )}
          </CardDescription>
        </CardHeader>
        <CardContent>
          {/* Loading State */}
          {isFeedLoading && (
            <div className="space-y-4">
              <Skeleton className="h-32 w-full" />
              <Skeleton className="h-32 w-full" />
              <Skeleton className="h-32 w-full" />
            </div>
          )}

          {/* Error State */}
          {feedError && (
            <Alert variant="destructive">
              <AlertCircle className="h-4 w-4" />
              <AlertDescription>Failed to load moderation feed. Please try again.</AlertDescription>
            </Alert>
          )}

          {/* Empty State */}
          {!isFeedLoading && !feedError && feed && feed.items.length === 0 && (
            <div className="text-center py-12">
              <CheckCircle className="mx-auto h-12 w-12 text-muted-foreground" />
              <h3 className="mt-4 text-lg font-semibold">No items found</h3>
              <p className="text-muted-foreground">
                Try adjusting your filters to see more results
              </p>
            </div>
          )}

          {/* Feed Items */}
          {!isFeedLoading && !feedError && feed && feed.items.length > 0 && (
            <div className="space-y-4">
              {feed.items.map((item) => (
                <FeedItem
                  key={item.id}
                  item={item}
                  isSelected={selectedFlagIds.includes(item.id)}
                  onSelectionChange={handleSelectionChange}
                  onResolve={handleResolve}
                  onDismiss={handleDismiss}
                  onHideContent={handleHideContent}
                  isLoading={isLoading}
                />
              ))}
            </div>
          )}

          {/* Pagination */}
          {feed && feed.pagination.totalPages > 1 && (
            <div className="flex items-center justify-between mt-6 pt-6 border-t">
              <p className="text-sm text-muted-foreground">
                Page {feed.pagination.page} of {feed.pagination.totalPages}
              </p>
              <div className="flex gap-2">
                <Button
                  variant="outline"
                  size="sm"
                  onClick={() => handlePageChange((filters.page || 1) - 1)}
                  disabled={!feed.pagination.hasPrevious || isLoading}
                >
                  Previous
                </Button>
                <Button
                  variant="outline"
                  size="sm"
                  onClick={() => handlePageChange((filters.page || 1) + 1)}
                  disabled={!feed.pagination.hasNext || isLoading}
                >
                  Next
                </Button>
              </div>
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
