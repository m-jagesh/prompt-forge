import { apiClient } from '../client';
import type { LeaderboardResponse } from '../types.generated';

// Temporary type until generated
interface ReputationTiersResponse {
  tiers: Array<{
    name: string;
    iconName: string;
    colorClass: string;
    minScore: number;
    maxScore: number | null;
    userCount: number;
  }>;
  totalUsers: number;
}

/**
 * API client for reputation leaderboard and tiers.
 * FEATURE_026: Reputation tiers and leaderboard.
 */
export const reputationApi = {
  /**
   * Get the leaderboard with optional filtering
   */
  getLeaderboard: async (params?: {
    page?: number;
    pageSize?: number;
    tier?: string;
  }): Promise<LeaderboardResponse> => {
    const response = await apiClient.get('/reputation/leaderboard', { params });
    return response.data;
  },

  /**
   * Get reputation tier statistics
   */
  getTierStatistics: async (): Promise<ReputationTiersResponse> => {
    const response = await apiClient.get('/reputation/tiers');
    return response.data;
  },

  /**
   * Get current user's rank
   */
  getMyRank: async (): Promise<{ rank: number; userId: string }> => {
    const response = await apiClient.get('/reputation/my-rank');
    return response.data;
  },
};
