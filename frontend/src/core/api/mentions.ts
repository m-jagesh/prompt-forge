import { apiClient } from './client';

/**
 * User Mentions API
 * FEATURE_026: User mentions in comments
 */

// ============================================================================
// Types
// ============================================================================

export interface UsernameSearchResponse {
  query: string;
  usernames: string[];
  count: number;
}

// ============================================================================
// API Functions
// ============================================================================

/**
 * Search for usernames (autocomplete for @mentions)
 * @param query Search query (min 2 characters)
 * @param limit Maximum results to return (default 10, max 20)
 */
export async function searchUsernames(
  query: string,
  limit: number = 10
): Promise<UsernameSearchResponse> {
  const response = await apiClient.get<UsernameSearchResponse>('/mentions/search', {
    params: { query, limit },
  });
  return response.data;
}
