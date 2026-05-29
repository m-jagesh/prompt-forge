import { getFeed, getUserActivity, type ActivityType } from '@core/api/activity-feed';
import { useInfiniteQuery, useQuery } from '@tanstack/react-query';

/**
 * Custom hooks for activity feed
 * FEATURE_026: Activity feed for followed users
 */

// Query keys
export const activityFeedKeys = {
  all: ['activityFeed'] as const,
  feed: (filters?: { activityType?: ActivityType }) =>
    [...activityFeedKeys.all, 'feed', filters] as const,
  userActivity: (userId: string) => [...activityFeedKeys.all, 'user', userId] as const,
};

/**
 * Hook to fetch the user's activity feed (infinite scroll)
 */
export function useActivityFeed(activityType?: ActivityType) {
  return useInfiniteQuery({
    queryKey: activityFeedKeys.feed({ activityType }),
    queryFn: ({ pageParam = 1 }) =>
      getFeed({
        page: pageParam,
        pageSize: 20,
        activityType,
      }),
    getNextPageParam: (lastPage) => (lastPage.hasMore ? lastPage.page + 1 : undefined),
    initialPageParam: 1,
    staleTime: 2 * 60 * 1000, // 2 minutes
  });
}

/**
 * Hook to fetch a user's activity history
 */
export function useUserActivity(userId: string, page: number = 1) {
  return useQuery({
    queryKey: [...activityFeedKeys.userActivity(userId), page],
    queryFn: () =>
      getUserActivity({
        userId,
        page,
        pageSize: 20,
      }),
    enabled: !!userId,
    staleTime: 5 * 60 * 1000, // 5 minutes
  });
}
