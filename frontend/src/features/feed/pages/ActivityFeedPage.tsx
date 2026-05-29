import type { ActivityType } from '@core/api/activity-feed';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import { Skeleton } from '@shared/ui/skeleton';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@shared/ui/tabs';
import { AlertCircle, Loader2, Rss } from '@shared/icons';
import { useState } from 'react';
import { ActivityItem } from '../components/ActivityItem';
import { useActivityFeed } from '../hooks/useActivityFeed';

/**
 * Activity feed page showing updates from followed users
 * FEATURE_026: Activity feed for followed users
 */
export function ActivityFeedPage() {
  const [activeFilter, setActiveFilter] = useState<ActivityType | undefined>(undefined);

  const { data, fetchNextPage, hasNextPage, isFetchingNextPage, isLoading, error } =
    useActivityFeed(activeFilter);

  const allItems = data?.pages.flatMap((page) => page.items) ?? [];
  const totalCount = data?.pages[0]?.totalCount ?? 0;

  if (isLoading) {
    return <FeedSkeleton />;
  }

  if (error) {
    return (
      <div className="container max-w-4xl py-8">
        <Alert variant="destructive">
          <AlertCircle className="h-4 w-4" />
          <AlertDescription>Failed to load activity feed. Please try again later.</AlertDescription>
        </Alert>
      </div>
    );
  }

  return (
    <div className="container max-w-4xl py-8">
      <div className="mb-6">
        <div className="flex items-center gap-2 mb-2">
          <Rss className="h-6 w-6" />
          <h1 className="text-3xl font-bold">Activity Feed</h1>
        </div>
        <p className="text-muted-foreground">
          Stay updated with the latest activity from people you follow
        </p>
      </div>

      <Tabs
        value={activeFilter ?? 'all'}
        onValueChange={(v) => setActiveFilter(v === 'all' ? undefined : (v as ActivityType))}
      >
        <TabsList className="mb-4">
          <TabsTrigger value="all">All Activity</TabsTrigger>
          <TabsTrigger value="PromptCreated">Prompts</TabsTrigger>
          <TabsTrigger value="CommentPosted">Comments</TabsTrigger>
          <TabsTrigger value="BadgeEarned">Badges</TabsTrigger>
        </TabsList>

        <TabsContent value={activeFilter ?? 'all'} className="space-y-4">
          {allItems.length === 0 ? (
            <Card>
              <CardHeader>
                <CardTitle>No Activity Yet</CardTitle>
                <CardDescription>
                  Follow some users to see their activity here. You'll see when they create prompts,
                  post comments, earn badges, and more.
                </CardDescription>
              </CardHeader>
            </Card>
          ) : (
            <>
              <div className="text-sm text-muted-foreground mb-4">
                Showing {allItems.length} of {totalCount} activities
              </div>

              <div className="space-y-3">
                {allItems.map((item) => (
                  <ActivityItem key={item.id} activity={item} />
                ))}
              </div>

              {hasNextPage && (
                <div className="flex justify-center pt-4">
                  <Button
                    onClick={() => fetchNextPage()}
                    disabled={isFetchingNextPage}
                    variant="outline"
                    size="lg"
                  >
                    {isFetchingNextPage ? (
                      <>
                        <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                        Loading...
                      </>
                    ) : (
                      'Load More'
                    )}
                  </Button>
                </div>
              )}
            </>
          )}
        </TabsContent>
      </Tabs>
    </div>
  );
}

function FeedSkeleton() {
  return (
    <div className="container max-w-4xl py-8 space-y-4">
      <div>
        <Skeleton className="h-10 w-48 mb-2" />
        <Skeleton className="h-4 w-96" />
      </div>
      <Skeleton className="h-10 w-full" />
      {[1, 2, 3, 4, 5].map((i) => (
        <Card key={i}>
          <CardContent className="pt-6">
            <div className="flex items-start gap-3">
              <Skeleton className="h-10 w-10 rounded-full" />
              <div className="flex-1 space-y-2">
                <Skeleton className="h-4 w-3/4" />
                <Skeleton className="h-4 w-1/2" />
              </div>
            </div>
          </CardContent>
        </Card>
      ))}
    </div>
  );
}
