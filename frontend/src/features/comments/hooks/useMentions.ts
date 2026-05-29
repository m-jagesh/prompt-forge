import { searchUsernames } from '@core/api/mentions';
import { useQuery } from '@tanstack/react-query';

/**
 * Custom hooks for user mentions
 * FEATURE_026: User mentions in comments
 */

// Query keys
export const mentionKeys = {
  all: ['mentions'] as const,
  search: (query: string) => [...mentionKeys.all, 'search', query] as const,
};

/**
 * Hook to search for usernames (for autocomplete)
 */
export function useUsernameSearch(query: string, enabled: boolean = true) {
  return useQuery({
    queryKey: mentionKeys.search(query),
    queryFn: () => searchUsernames(query, 10),
    enabled: enabled && query.length >= 2,
    staleTime: 5 * 60 * 1000, // 5 minutes
    retry: 1,
  });
}
