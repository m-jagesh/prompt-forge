/**
 * Moderator Analytics API Services (v2)
 * Provides moderator performance metrics and analytics
 *
 * Requires: Admin role
 * Base URL: /api/v2/admin/moderators
 */

import { apiClient } from './client';
import type { ModeratorDashboardStatsResponse, ModeratorListResponse } from './types.generated';

// ============================================================================
// Moderator Analytics API v2 Service
// ============================================================================

/**
 * Moderator Analytics API client (v2)
 * All endpoints require Admin role
 */
export const moderatorApiV2 = {
  // ========================================
  // Moderator Analytics
  // ========================================

  /**
   * Get aggregate moderator statistics
   *
   * @returns Dashboard statistics including total moderators, flags reviewed,
   *          average response time, and top performer
   *
   * @example
   * ```ts
   * const stats = await moderatorApiV2.getStats();
   * console.log('Total moderators:', stats.totalModerators);
   * console.log('Flags reviewed (30d):', stats.totalFlagsReviewed);
   * console.log('Avg response time:', stats.averageResponseTimeHours);
   * console.log('Top performer:', stats.topPerformer?.userName);
   * ```
   */
  getStats: async (): Promise<ModeratorDashboardStatsResponse> => {
    const response =
      await apiClient.get<ModeratorDashboardStatsResponse>('/admin/moderators/stats');
    return response.data;
  },

  /**
   * Get list of moderators with activity metrics
   *
   * @param search - Optional search filter by name or email (case-insensitive)
   * @returns List of moderators with their activity counts from the last 30 days
   *
   * @example
   * ```ts
   * // Get all moderators
   * const allModerators = await moderatorApiV2.getModerators();
   *
   * // Search by name or email
   * const filtered = await moderatorApiV2.getModerators('alice');
   * ```
   */
  getModerators: async (search?: string): Promise<ModeratorListResponse> => {
    const params = new URLSearchParams();
    if (search) {
      params.append('search', search);
    }

    const response = await apiClient.get<ModeratorListResponse>(
      `/admin/moderators${params.toString() ? `?${params}` : ''}`
    );
    return response.data;
  },
};

/**
 * Export individual functions for convenience
 */
export const { getStats, getModerators } = moderatorApiV2;
