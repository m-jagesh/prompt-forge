import { apiClient } from '@core/api/client';
import type { PromptListResponse } from '@core/api/types.generated';
import type { SortMode } from '@features/shared/types';
import { useInfiniteQuery, type InfiniteData } from '@tanstack/react-query';

/**
 * Return type for useInfinitePrompts hook
 */
export interface UseInfinitePromptsResult {
  /** Query data containing pages of prompts */
  data: InfiniteData<PromptListResponse, number> | undefined;
  /** Function to fetch the next page */
  fetchNextPage: () => void;
  /** Whether there are more pages to load */
  hasNextPage: boolean;
  /** Whether the next page is currently being fetched */
  isFetchingNextPage: boolean;
  /** Whether the initial page is loading */
  isLoading: boolean;
  /** Error object if query failed */
  error: Error | null;
  /** Function to manually refetch */
  refetch: () => void;
  /** Whether the query has an error */
  isError: boolean;
}

/**
 * Custom hook for infinite scroll pagination of prompts using TanStack Query v5
 *
 * This hook implements infinite scrolling by fetching prompts in pages of 20 items.
 * Each sort mode has its own independent cache to ensure data consistency.
 *
 * **Cache Behavior:**
 * - staleTime: 30 seconds - Data remains fresh for 30s before being considered stale
 * - gcTime: 5 minutes - Cached data is kept in memory for 5 minutes after being unused
 * - Each sort mode has separate cache (queryKey includes sortMode)
 *
 * **Pagination:**
 * - Initial page: pageParam = 0, skip = 0, take = 20
 * - Page 2: pageParam = 1, skip = 20, take = 20
 * - Page 3: pageParam = 2, skip = 40, take = 20
 * - Last page detected when items.length < 20
 *
 * @param sortMode - Sort mode for prompts (recent, popular, topRated, mostViewed, mostCopied, mostDiscussed)
 * @returns Query result with data, loading states, and pagination controls
 *
 * @example
 * ```tsx
 * function PromptList() {
 *   const {
 *     data,
 *     fetchNextPage,
 *     hasNextPage,
 *     isFetchingNextPage
 *   } = useInfinitePrompts('recent');
 *
 *   const allPrompts = data?.pages.flatMap(page => page.items) ?? [];
 *
 *   return (
 *     <div>
 *       {allPrompts.map(prompt => (
 *         <PromptCard key={prompt.id} {...prompt} />
 *       ))}
 *       {hasNextPage && (
 *         <button onClick={() => fetchNextPage()}>Load More</button>
 *       )}
 *     </div>
 *   );
 * }
 * ```
 */
export function useInfinitePrompts(sortMode: SortMode = 'recent'): UseInfinitePromptsResult {
  const query = useInfiniteQuery<
    PromptListResponse,
    Error,
    InfiniteData<PromptListResponse, number>,
    string[],
    number
  >({
    // Unique query key per sort mode - changing sortMode creates new query and resets pagination
    queryKey: ['prompts', 'infinite', sortMode],

    // Query function that fetches a page of prompts
    queryFn: async ({ pageParam }: { pageParam: number }) => {
      // Build query parameters manually to use sort parameter
      const params = new URLSearchParams({
        skip: (pageParam * 20).toString(),
        take: '20',
        sort: sortMode,
      });

      // Use the API client to make authenticated requests with proper base URL
      const response = await apiClient.get<PromptListResponse>(`/prompts?${params.toString()}`);
      return response.data;
    },

    // Initial page parameter (0 = first page)
    initialPageParam: 0,

    // Calculate next page parameter
    // Returns undefined when no more pages (lastPage has < 20 items)
    getNextPageParam: (lastPage, allPages, lastPageParam) => {
      // If last page has fewer than 20 items, we've reached the end
      if (lastPage.items.length < 20) {
        return undefined;
      }
      // Otherwise, return next page number
      return lastPageParam + 1;
    },

    // Cache configuration
    staleTime: 30000, // 30 seconds - data stays fresh
    gcTime: 5 * 60 * 1000, // 5 minutes - cached data kept in memory

    // Refetch behavior
    refetchOnWindowFocus: false, // Don't refetch when window regains focus
    refetchOnMount: true, // Refetch on mount if data is stale (after deletions/invalidations)
  });

  return {
    data: query.data,
    fetchNextPage: query.fetchNextPage,
    hasNextPage: query.hasNextPage ?? false,
    isFetchingNextPage: query.isFetchingNextPage,
    isLoading: query.isLoading,
    error: query.error,
    refetch: query.refetch,
    isError: query.isError,
  };
}
