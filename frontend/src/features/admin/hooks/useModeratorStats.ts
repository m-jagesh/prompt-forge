/**
 * React Query hook for fetching moderator dashboard statistics
 *
 * @module features/admin/hooks/useModeratorStats
 */

import { moderatorApiV2 } from '@core/api/moderators-v2';
import { useQuery } from '@tanstack/react-query';

/**
 * Hook to fetch aggregate moderator statistics
 *
 * Fetches dashboard statistics including:
 * - Total moderators count
 * - Total flags reviewed (last 30 days)
 * - Average response time in hours
 * - Top performing moderator
 *
 * @returns Query result with moderator statistics
 *
 * @example
 * ```tsx
 * const { data: stats, isLoading, error } = useModeratorStats();
 *
 * if (isLoading) return <Spinner />;
 * if (error) return <Error message={error.message} />;
 *
 * return (
 *   <div>
 *     <p>Total Moderators: {stats.totalModerators}</p>
 *     <p>Flags Reviewed: {stats.totalFlagsReviewed}</p>
 *     <p>Avg Response: {stats.averageResponseTimeHours?.toFixed(1)}h</p>
 *     <p>Top Performer: {stats.topPerformer?.userName}</p>
 *   </div>
 * );
 * ```
 */
export function useModeratorStats() {
  return useQuery({
    queryKey: ['admin', 'moderators', 'stats'],
    queryFn: () => moderatorApiV2.getStats(),
    // Keep stats cached for 5 minutes (stats update less frequently than list)
    staleTime: 300_000, // 5 minutes
    // Don't refetch on window focus - stats are relatively static
    refetchOnWindowFocus: false,
    // Retry on network failures
    retry: 2,
    retryDelay: 1000,
  });
}
