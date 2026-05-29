import { apiClient } from '@core/api/client';
import type { PromptListResponse } from '@core/api/types.generated';
import type { SearchFilters } from '@features/shared/types';
import { useInfiniteQuery, type InfiniteData } from '@tanstack/react-query';

/**
 * Parameters for useInfiniteSearchPrompts hook
 */
export interface UseInfiniteSearchPromptsParams {
  /** Search term to filter prompts */
  searchTerm?: string;
  /** Active filters (models, languages, tags, type) */
  filters: SearchFilters;
  /** Sort order: newest, oldest, most-rated, best-rated, relevance */
  sortBy?: string;
}

/**
 * Return type for useInfiniteSearchPrompts hook
 */
export interface UseInfiniteSearchPromptsResult {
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
 * Custom hook for infinite scroll pagination of search results using TanStack Query v5
 *
 * This hook implements infinite scrolling for search results by fetching prompts in pages
 * of 20 items. Each unique combination of search term and filters has its own cache to
 * ensure data consistency.
 *
 * **Cache Behavior:**
 * - staleTime: 30 seconds - Data remains fresh for 30s before being considered stale
 * - gcTime: 5 minutes - Cached data is kept in memory for 5 minutes after being unused
 * - Separate cache per search term + filter combination
 *
 * **Pagination:**
 * - Initial page: pageParam = 0, skip = 0, take = 20
 * - Page 2: pageParam = 1, skip = 20, take = 20
 * - Page 3: pageParam = 2, skip = 40, take = 20
 * - Last page detected when items.length < 20
 *
 * **Query Key Structure:**
 * The query key includes all search/filter parameters to ensure proper cache isolation:
 * - ['prompts', 'search', 'infinite', searchTerm, promptType, targetModels, languages, useCaseTags]
 * - Changing any parameter creates a new query and resets pagination
 *
 * @param params - Search term and filters
 * @returns Query result with data, loading states, and pagination controls
 *
 * @example
 * ```tsx
 * function SearchResults() {
 *   const { filters, searchTerm } = useSearchFilters();
 *   const {
 *     data,
 *     fetchNextPage,
 *     hasNextPage,
 *     isFetchingNextPage
 *   } = useInfiniteSearchPrompts({ searchTerm, filters });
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
export function useInfiniteSearchPrompts({
  searchTerm,
  filters,
  sortBy,
}: UseInfiniteSearchPromptsParams): UseInfiniteSearchPromptsResult {
  const query = useInfiniteQuery<
    PromptListResponse,
    Error,
    InfiniteData<PromptListResponse, number>,
    string[],
    number
  >({
    // Unique query key per search term + filter combination + sort
    // Changing any parameter creates new query and resets pagination
    queryKey: [
      'prompts',
      'search',
      'infinite',
      searchTerm || '',
      filters.promptType || '',
      filters.targetModels.sort().join(','), // Sort for consistent cache keys
      filters.languages.sort().join(','),
      filters.useCaseTags.sort().join(','),
      sortBy || '', // Include sort in cache key
    ],

    // Query function that fetches a page of search results
    queryFn: async ({ pageParam }: { pageParam: number }) => {
      // Build query parameters
      const params: Record<string, string | number> = {
        skip: pageParam * 20,
        take: 20,
      };

      // Add search term if provided
      if (searchTerm) {
        params.searchTerm = searchTerm;
      }

      // Add filters if provided
      if (filters.promptType) {
        params.type = filters.promptType;
      }

      if (filters.targetModels.length > 0) {
        params.targetModels = filters.targetModels.join(',');
      }

      if (filters.languages.length > 0) {
        params.languages = filters.languages.join(',');
      }

      if (filters.useCaseTags.length > 0) {
        params.useCaseTags = filters.useCaseTags.join(',');
      }

      // Add sort parameter if provided (backend expects 'sort' not 'sortBy')
      if (sortBy) {
        params.sort = sortBy;
      }

      // Build query string
      const queryString = new URLSearchParams(
        Object.entries(params).map(([k, v]) => [k, String(v)])
      ).toString();

      // Use the API client to make authenticated requests with proper base URL
      const response = await apiClient.get<PromptListResponse>(`/prompts?${queryString}`);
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
    refetchOnMount: true, // Refetch on mount to get latest results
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
