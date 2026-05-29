/**
 * useFilterOptions Hook
 *
 * Fetches available filter options from backend API with caching and fallback strategies
 *
 * Feature: 003-advanced-search-filters
 * Endpoint: GET /api/v2/filters/options
 * Cache Strategy: TanStack Query (5-min staleTime) + localStorage fallback
 */

import { logger } from '@core/utils/logger';
import { apiClient } from '@core/api/client';
import {
  DEFAULT_FILTER_OPTIONS,
  FILTER_OPTIONS_CACHE_DURATION,
  FILTER_OPTIONS_CACHE_KEY,
} from '@shared/lib/constants/filterDefaults';
import type { FilterOptions } from '@shared/types';
import { useQuery } from '@tanstack/react-query';

/**
 * Fetch filter options from backend API
 */
async function fetchFilterOptions(): Promise<FilterOptions> {
  try {
    const response = await apiClient.get<FilterOptions>('/filters/options');

    // Cache successful response in localStorage for offline fallback
    localStorage.setItem(
      FILTER_OPTIONS_CACHE_KEY,
      JSON.stringify({
        data: response.data,
        timestamp: Date.now(),
      })
    );

    return response.data;
  } catch (error) {
    logger.warn('Failed to fetch filter options from API, attempting fallback...', error);

    // Try localStorage cache first
    const cached = getFilterOptionsFromCache();
    if (cached) {
      logger.info('Using cached filter options from localStorage');
      return cached;
    }

    // Final fallback to hardcoded defaults
    logger.info('Using default filter options (API and cache unavailable)');
    return DEFAULT_FILTER_OPTIONS;
  }
}

/**
 * Retrieve filter options from localStorage cache if valid
 */
function getFilterOptionsFromCache(): FilterOptions | null {
  try {
    const cached = localStorage.getItem(FILTER_OPTIONS_CACHE_KEY);
    if (!cached) return null;

    const parsed = JSON.parse(cached);
    const age = Date.now() - parsed.timestamp;

    // Cache is valid if less than 30 minutes old (more lenient than query staleTime)
    if (age < 30 * 60 * 1000) {
      return parsed.data;
    }

    return null;
  } catch (error) {
    logger.warn('Failed to parse cached filter options', error);
    return null;
  }
}

/**
 * Hook to fetch and manage filter options
 *
 * @returns Query result with filter options data and loading/error states
 *
 * @example
 * ```tsx
 * function FilterPanel() {
 *   const { data: filterOptions, isLoading, isError } = useFilterOptions();
 *
 *   if (isLoading) return <Skeleton />;
 *   if (isError) return <ErrorBanner />;
 *
 *   return (
 *     <div>
 *       {filterOptions.targetModels.map(model => ...)}
 *     </div>
 *   );
 * }
 * ```
 */
export function useFilterOptions() {
  return useQuery({
    queryKey: ['filter-options'],
    queryFn: fetchFilterOptions,
    staleTime: FILTER_OPTIONS_CACHE_DURATION, // 5 minutes
    gcTime: 30 * 60 * 1000, // 30 minutes (garbage collection time)
    refetchOnWindowFocus: true,
    refetchOnReconnect: true,
    retry: 2,
    retryDelay: (attemptIndex) => Math.min(1000 * 2 ** attemptIndex, 30000),
  });
}
