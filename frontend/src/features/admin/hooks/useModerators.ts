/**
 * React Query hook for fetching moderators list with activity metrics
 *
 * @module features/admin/hooks/useModerators
 */

import { moderatorApiV2 } from '@core/api/moderators-v2';
import { useQuery } from '@tanstack/react-query';

/**
 * Hook to fetch list of all moderators with activity metrics
 *
 * Fetches moderators filtered by optional search term.
 * Activity metrics include flags reviewed and action counts from last 30 days.
 *
 * @param searchTerm - Optional search filter by name or email (case-insensitive)
 * @returns Query result with list of moderators and total count
 *
 * @example
 * ```tsx
 * // Get all moderators
 * const { data, isLoading, error } = useModerators();
 *
 * // Search by name or email
 * const { data: filtered } = useModerators('alice');
 * ```
 */
export function useModerators(searchTerm?: string) {
  return useQuery({
    queryKey: ['admin', 'moderators', searchTerm],
    queryFn: () => moderatorApiV2.getModerators(searchTerm),
    // Keep data fresh for 1 minute
    staleTime: 60_000, // 1 minute
    // Don't refetch on window focus - moderator list doesn't change frequently
    refetchOnWindowFocus: false,
    // Retry on network failures
    retry: 2,
    retryDelay: 1000,
  });
}
