import { SortMode } from '@shared/types';
import { useSearchParams } from 'react-router-dom';

/**
 * Return type for useSortState hook
 */
export interface UseSortStateReturn {
  sortMode: SortMode;
  setSortMode: (mode: SortMode) => void;
}

/**
 * Custom hook for managing sort state synchronized with URL query parameters
 * Uses backend API sort values: 'newest', 'oldest', 'most-rated', 'best-rated', 'relevance', 'most-viewed', 'most-copied', 'most-discussed'
 *
 * @returns Current sort mode and setter function
 *
 * @example
 * ```tsx
 * const { sortMode, setSortMode } = useSortState();
 *
 * // Read current sort
 * console.log(sortMode); // 'newest' | 'most-viewed' | etc.
 *
 * // Update sort (also updates URL)
 * setSortMode('most-viewed');
 * ```
 */
export function useSortState(): UseSortStateReturn {
  const [searchParams, setSearchParams] = useSearchParams();

  // Read sort from URL, default to 'newest' if invalid/missing
  const sortParam = searchParams.get('sort');
  const validSorts: SortMode[] = [
    'newest',
    'oldest',
    'most-rated',
    'best-rated',
    'relevance',
    'most-viewed',
    'most-copied',
    'most-discussed',
    'recent',
    'popular',
    'topRated',
  ];
  const sortMode: SortMode = validSorts.includes(sortParam as SortMode)
    ? (sortParam as SortMode)
    : 'newest';

  /**
   * Update sort mode and synchronize with URL
   * Note: 'newest' is the default, so we don't add it to the URL for cleaner URLs
   */
  const setSortMode = (mode: SortMode) => {
    if (mode === 'newest') {
      // Remove sort parameter for default mode (cleaner URLs)
      setSearchParams({}, { replace: true });
    } else {
      setSearchParams({ sort: mode }, { replace: true });
    }
  };

  return {
    sortMode,
    setSortMode,
  };
}
