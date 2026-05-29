/**
 * useSearchFilters Hook
 *
 * Manages filter state synchronized with URL query parameters
 * Enables shareable/bookmarkable filtered searches
 *
 * Feature: 003-advanced-search-filters
 * Uses: React Router v6 useSearchParams for URL state management
 */

import { toast } from '@shared/hooks/use-toast';
import { promptTypeToUrlParam, urlParamToPromptType } from '@shared/lib/constants';
import type { SearchFilters } from '@shared/types';
import { useCallback, useMemo } from 'react';
import { useSearchParams } from 'react-router-dom';

// Maximum URL length to prevent browser issues (most browsers support 2000+)
const MAX_URL_LENGTH = 2000;

// Maximum filters per category to prevent URL overflow
const MAX_FILTERS_PER_CATEGORY = 10;

/**
 * Validate filter counts to prevent URL overflow
 */
function validateFilterCounts(filters: SearchFilters): boolean {
  const totalFilters =
    filters.targetModels.length + filters.languages.length + filters.useCaseTags.length;

  if (totalFilters > MAX_FILTERS_PER_CATEGORY * 3) {
    toast({
      title: 'Too many filters',
      description: `Maximum ${MAX_FILTERS_PER_CATEGORY} filters per category allowed.`,
      variant: 'destructive',
    });
    return false;
  }

  return true;
}

/**
 * Parse filter arrays from URL search params
 * Handles comma-separated values: ?models=GPT-4,Claude
 */
function parseFilterParam(param: string | null): string[] {
  if (!param) return [];
  return param
    .split(',')
    .map((value) => value.trim())
    .filter((value) => value.length > 0);
}

/**
 * Serialize filter arrays to URL param format
 * Returns comma-separated string or undefined if empty
 */
function serializeFilterParam(values: string[]): string | undefined {
  if (values.length === 0) return undefined;
  return values.join(',');
}

/**
 * Hook to manage search filters synchronized with URL query parameters
 *
 * @returns Object with current filters, search term, sort option, and update functions
 *
 * @example
 * ```tsx
 * function SearchResults() {
 *   const {
 *     filters,
 *     updateFilters,
 *     searchTerm,
 *     setSearchTerm,
 *     sortBy,
 *     setSortBy
 *   } = useSearchFilters();
 *
 *   const handleModelSelect = (models: string[]) => {
 *     updateFilters({ ...filters, targetModels: models });
 *   };
 *
 *   return (
 *     <>
 *       <FilterPanel
 *         activeFilters={filters}
 *         onFiltersChange={updateFilters}
 *       />
 *       <SortDropdown value={sortBy} onChange={setSortBy} />
 *     </>
 *   );
 * }
 * ```
 */
export function useSearchFilters() {
  const [searchParams, setSearchParams] = useSearchParams();

  // Parse current filters from URL
  const filters: SearchFilters = useMemo(
    () => ({
      promptType: urlParamToPromptType(searchParams.get('type')),
      targetModels: parseFilterParam(searchParams.get('models')),
      languages: parseFilterParam(searchParams.get('languages')),
      useCaseTags: parseFilterParam(searchParams.get('useCases')),
    }),
    [searchParams]
  );

  // Get current search term
  const searchTerm = searchParams.get('q') || '';

  // Get current sort option
  // Default: 'relevance' when search term present, 'newest' otherwise
  const sortBy = searchParams.get('sort') || (searchTerm ? 'relevance' : 'newest');

  // Update filters in URL
  const updateFilters = useCallback(
    (newFilters: SearchFilters) => {
      // Validate filter counts to prevent URL overflow
      if (!validateFilterCounts(newFilters)) {
        return; // Don't update if validation fails
      }

      setSearchParams((prev) => {
        const next = new URLSearchParams(prev);

        // Update Prompt Type filter (single value)
        if (newFilters.promptType) {
          next.set('type', promptTypeToUrlParam(newFilters.promptType));
        } else {
          next.delete('type');
        }

        // Update filter parameters (multi-value arrays)
        const modelsParam = serializeFilterParam(newFilters.targetModels);
        const languagesParam = serializeFilterParam(newFilters.languages);
        const useCasesParam = serializeFilterParam(newFilters.useCaseTags);

        // Set or delete parameters based on whether they have values
        if (modelsParam) {
          next.set('models', modelsParam);
        } else {
          next.delete('models');
        }

        if (languagesParam) {
          next.set('languages', languagesParam);
        } else {
          next.delete('languages');
        }

        if (useCasesParam) {
          next.set('useCases', useCasesParam);
        } else {
          next.delete('useCases');
        }

        return next;
      });
    },
    [setSearchParams]
  );

  // Update search term in URL
  const setSearchTerm = useCallback(
    (term: string) => {
      setSearchParams((prev) => {
        const next = new URLSearchParams(prev);
        if (term) {
          next.set('q', term);
        } else {
          next.delete('q');
        }
        return next;
      });
    },
    [setSearchParams]
  );

  // Update sort option in URL
  const setSortBy = useCallback(
    (sort: string) => {
      setSearchParams((prev) => {
        const next = new URLSearchParams(prev);
        if (sort) {
          next.set('sort', sort);
        } else {
          next.delete('sort');
        }
        return next;
      });
    },
    [setSearchParams]
  );

  // Clear all filters (but preserve search term and sort)
  const clearFilters = useCallback(() => {
    setSearchParams((prev) => {
      const next = new URLSearchParams();
      const currentSearchTerm = prev.get('q');
      const currentSort = prev.get('sort');
      if (currentSearchTerm) {
        next.set('q', currentSearchTerm);
      }
      if (currentSort) {
        next.set('sort', currentSort);
      }
      return next;
    });
  }, [setSearchParams]);

  // Clear everything (filters + search term)
  const clearAll = useCallback(() => {
    setSearchParams(new URLSearchParams());
  }, [setSearchParams]);

  // Get active filter count
  const activeFilterCount = useMemo(() => {
    return (
      (filters.promptType ? 1 : 0) +
      filters.targetModels.length +
      filters.languages.length +
      filters.useCaseTags.length
    );
  }, [filters]);

  // Check if any filters are active
  const hasActiveFilters = activeFilterCount > 0;

  return {
    filters,
    updateFilters,
    searchTerm,
    setSearchTerm,
    sortBy,
    setSortBy,
    clearFilters,
    clearAll,
    activeFilterCount,
    hasActiveFilters,
  };
}
