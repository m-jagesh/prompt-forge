import { reputationApi } from '@core/api/v2/reputation';
import { useQuery } from '@tanstack/react-query';

/**
 * Hook to fetch the leaderboard.
 * FEATURE_026: Reputation leaderboard.
 */
export function useLeaderboard(page: number = 1, pageSize: number = 50, tier?: string) {
  return useQuery({
    queryKey: ['leaderboard', page, pageSize, tier],
    queryFn: () => reputationApi.getLeaderboard({ page, pageSize, tier }),
    staleTime: 2 * 60 * 1000, // 2 minutes
  });
}

/**
 * Hook to fetch reputation tier statistics.
 */
export function useTierStatistics() {
  return useQuery({
    queryKey: ['reputation-tiers'],
    queryFn: () => reputationApi.getTierStatistics(),
    staleTime: 10 * 60 * 1000, // 10 minutes
  });
}

/**
 * Hook to fetch current user's rank.
 */
export function useMyRank() {
  return useQuery({
    queryKey: ['my-rank'],
    queryFn: () => reputationApi.getMyRank(),
    staleTime: 5 * 60 * 1000, // 5 minutes
  });
}
