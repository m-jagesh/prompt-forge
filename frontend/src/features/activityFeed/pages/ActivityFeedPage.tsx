/**
 * ActivityFeedPage Component
 * FEATURE_026: Activity feed page showing activities from followed users
 */

import { logger } from '@core/utils/logger';
import { getActivityFeed, markFeedAsRead } from '@core/api/activityFeed';
import { useAuth } from '@core/contexts/AuthContext';
import { Filter, Loader2, RefreshCw, X } from '@shared/icons';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import {
  DropdownMenu,
  DropdownMenuCheckboxItem,
  DropdownMenuContent,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@shared/ui/dropdown-menu';
import { useQuery } from '@tanstack/react-query';
import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { ActivityItem } from '../components/ActivityItem';

type ActivityType = 'PromptCreated' | 'CommentPosted' | 'BadgeEarned' | 'All';

const ACTIVITY_TYPE_LABELS: Record<ActivityType, string> = {
  All: 'All Activities',
  PromptCreated: 'Prompts',
  CommentPosted: 'Comments',
  BadgeEarned: 'Badges',
};

export function ActivityFeedPage() {
  const { user } = useAuth();
  const [searchParams, setSearchParams] = useSearchParams();
  const [page, setPage] = useState(1);
  const pageSize = 20;

  // Get activity type from URL params (single filter)
  const getSelectedType = (): ActivityType => {
    const type = searchParams.get('type');
    if (type && ['PromptCreated', 'CommentPosted', 'BadgeEarned'].includes(type)) {
      return type as ActivityType;
    }
    return 'All';
  };

  const [selectedType, setSelectedType] = useState<ActivityType>(getSelectedType());

  // Update URL params when filter changes
  useEffect(() => {
    if (selectedType !== 'All') {
      searchParams.set('type', selectedType);
    } else {
      searchParams.delete('type');
    }
    setSearchParams(searchParams, { replace: true });
    setPage(1); // Reset to page 1 when filter changes
  }, [selectedType]);

  const { data, isLoading, error, refetch, isFetching } = useQuery({
    queryKey: ['activityFeed', page, selectedType],
    queryFn: () =>
      getActivityFeed(page, pageSize, selectedType !== 'All' ? selectedType : undefined),
    enabled: !!user,
  });

  // Mark feed as read when user views the page
  useEffect(() => {
    if (user && data?.items.length) {
      const timer = setTimeout(() => {
        markFeedAsRead().catch(console.error);
      }, 2000); // Mark as read after 2 seconds

      return () => clearTimeout(timer);
    }
  }, [user, data]);

  if (!user) {
    return (
      <div className="container max-w-4xl mx-auto py-8 px-4">
        <div className="text-center">
          <h1 className="text-2xl font-bold mb-4">Activity Feed</h1>
          <p className="text-muted-foreground">Please sign in to view your activity feed.</p>
        </div>
      </div>
    );
  }

  if (isLoading) {
    return (
      <div className="container max-w-4xl mx-auto py-8 px-4">
        <div className="flex justify-center items-center h-64">
          <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="container max-w-4xl mx-auto py-8 px-4">
        <div className="text-center">
          <h1 className="text-2xl font-bold mb-4">Error</h1>
          <p className="text-destructive mb-4">Failed to load activity feed. Please try again.</p>
          <Button onClick={() => refetch()}>
            <RefreshCw className="mr-2 h-4 w-4" />
            Retry
          </Button>
        </div>
      </div>
    );
  }

  const activities = data?.items || [];
  const hasMore = data?.hasMore || false;

  if (activities.length === 0) {
    return (
      <div className="container max-w-4xl mx-auto py-8 px-4">
        <h1 className="text-3xl font-bold mb-6">Activity Feed</h1>
        <div className="text-center py-12">
          <p className="text-muted-foreground text-lg">
            No activities yet. Follow users to see their activities here!
          </p>
        </div>
      </div>
    );
  }

  return (
    <div className="container max-w-4xl mx-auto py-8 px-4">
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-3xl font-bold">Activity Feed</h1>
        <div className="flex items-center gap-2">
          {/* Filter Dropdown */}
          <DropdownMenu>
            <DropdownMenuTrigger asChild>
              <Button variant="outline" size="sm">
                <Filter className="h-4 w-4 mr-2" />
                Filter
                {selectedType !== 'All' && (
                  <Badge variant="secondary" className="ml-2">
                    1
                  </Badge>
                )}
              </Button>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="end" className="w-48">
              <DropdownMenuLabel>Activity Type</DropdownMenuLabel>
              <DropdownMenuSeparator />
              {(Object.keys(ACTIVITY_TYPE_LABELS) as ActivityType[]).map((type) => (
                <DropdownMenuCheckboxItem
                  key={type}
                  checked={selectedType === type}
                  onCheckedChange={() => setSelectedType(type)}
                >
                  {ACTIVITY_TYPE_LABELS[type]}
                </DropdownMenuCheckboxItem>
              ))}
            </DropdownMenuContent>
          </DropdownMenu>

          {/* Clear Filter */}
          {selectedType !== 'All' && (
            <Button variant="ghost" size="sm" onClick={() => setSelectedType('All')}>
              <X className="h-4 w-4 mr-1" />
              Clear
            </Button>
          )}

          {/* Refresh Button */}
          <Button variant="outline" size="sm" onClick={() => refetch()} disabled={isFetching}>
            {isFetching ? (
              <Loader2 className="h-4 w-4 animate-spin" />
            ) : (
              <RefreshCw className="h-4 w-4" />
            )}
            <span className="ml-2">Refresh</span>
          </Button>
        </div>
      </div>

      {/* Active Filter Badge */}
      {selectedType !== 'All' && (
        <div className="mb-4">
          <Badge variant="secondary" className="text-sm">
            Showing: {ACTIVITY_TYPE_LABELS[selectedType]}
          </Badge>
        </div>
      )}

      <div className="space-y-4">
        {activities.map((activity) => (
          <ActivityItem key={activity.id} activity={activity} />
        ))}
      </div>

      {/* Pagination */}
      {(page > 1 || hasMore) && (
        <div className="flex justify-center gap-2 mt-8">
          <Button
            variant="outline"
            onClick={() => setPage((p) => Math.max(1, p - 1))}
            disabled={page === 1 || isFetching}
          >
            Previous
          </Button>
          <span className="flex items-center px-4 text-sm text-muted-foreground">Page {page}</span>
          <Button
            variant="outline"
            onClick={() => setPage((p) => p + 1)}
            disabled={!hasMore || isFetching}
          >
            Next
          </Button>
        </div>
      )}
    </div>
  );
}
