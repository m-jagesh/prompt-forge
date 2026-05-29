/**
 * Admin API Services (v2)
 * Provides admin dashboard statistics, platform analytics, and user management
 *
 * Requires: Admin or Moderator role
 * Base URL: /api/v2/admin
 */

import { apiClient } from './client';

// ============================================================================
// Type Definitions (v2 Admin DTOs)
// These match backend PromptVault.Application/DTOs/AdminAnalyticsDtos.cs
// ============================================================================

/**
 * Complete dashboard statistics for admin overview
 */
export interface DashboardStatsDto {
  users: UserStatsDto;
  content: ContentStatsDto;
  moderation: ModerationStatsDto;
  activity: ActivityStatsDto;
  generatedAt: string;
}

/**
 * User statistics for dashboard
 */
export interface UserStatsDto {
  total: number;
  new: PeriodCountsDto;
  active: PeriodCountsDto;
  byRole: Record<string, number>;
}

/**
 * Content statistics (prompts, comments, votes)
 */
export interface ContentStatsDto {
  prompts: ContentTypeStatsDto;
  comments: ContentTypeStatsDto;
  votes: VoteStatsDto;
}

/**
 * Statistics for a specific content type (prompts or comments)
 */
export interface ContentTypeStatsDto {
  total: number;
  visible: number;
  hidden: number;
  deleted: number;
  new: PeriodCountsDto;
}

/**
 * Period-based counts (today, this week, this month)
 */
export interface PeriodCountsDto {
  today: number;
  thisWeek: number;
  thisMonth: number;
}

/**
 * Moderation statistics
 */
export interface ModerationStatsDto {
  flags: FlagStatsDto;
  hiddenContent: HiddenContentStatsDto;
  actions: PeriodCountsDto;
}

/**
 * Flag statistics
 */
export interface FlagStatsDto {
  pending: number;
  resolved: number;
  dismissed: number;
  total: number;
}

/**
 * Hidden content counts
 */
export interface HiddenContentStatsDto {
  prompts: number;
  comments: number;
  total: number;
}

/**
 * Activity statistics
 */
export interface ActivityStatsDto {
  recentUsers: RecentUserDto[];
  recentPrompts: RecentPromptDto[];
  recentActions: RecentModerationActionDto[];
}

/**
 * Recent user information
 */
export interface RecentUserDto {
  id: string;
  email: string;
  userName?: string;
  createdAt: string;
  roles: string[];
}

/**
 * Recent prompt information
 */
export interface RecentPromptDto {
  id: string;
  title: string;
  author: string;
  createdAt: string;
  upvotes: number;
  viewCount: number;
}

/**
 * Recent moderation action
 */
export interface RecentModerationActionDto {
  id: string;
  actionType: string;
  targetType: string;
  targetId: string;
  performedBy: string;
  performedAt: string;
  reason?: string;
}

/**
 * Platform analytics with growth trends and engagement metrics
 */
export interface PlatformAnalyticsDto {
  period: AnalyticsPeriodDto;
  growth: GrowthAnalyticsDto;
  engagement: EngagementAnalyticsDto;
  quality?: QualityAnalyticsDto;
  generatedAt: string;
}

/**
 * Quality analytics (ratings and popular content)
 */
export interface QualityAnalyticsDto {
  averagePromptRating: number;
  ratingDistribution: Record<number, number>;
  mostCopiedPrompts: TopPromptDto[];
}

/**
 * Analytics period information
 */
export interface AnalyticsPeriodDto {
  startDate: string;
  endDate: string;
  granularity: string;
  dataPoints: number;
}

/**
 * Growth analytics (users, prompts, comments)
 */
export interface GrowthAnalyticsDto {
  users: TimeSeriesDataPoint[];
  prompts: TimeSeriesDataPoint[];
  comments: TimeSeriesDataPoint[];
}

/**
 * Time series data point
 */
export interface TimeSeriesDataPoint {
  date: string;
  count: number;
}

/**
 * Engagement analytics
 */
export interface EngagementAnalyticsDto {
  dailyActiveUsers: DailyActiveUsersDataPoint[];
  averageVotesPerPrompt: number;
  averageCommentsPerPrompt: number;
  viewsTrend: ViewsTrendDataPoint[];
}

/**
 * Daily active users data point
 */
export interface DailyActiveUsersDataPoint {
  date: string;
  count: number;
}

/**
 * Views trend data point
 */
export interface ViewsTrendDataPoint {
  date: string;
  views: number;
}

/**
 * Top prompt information (most copied/popular)
 */
export interface TopPromptDto {
  id: string;
  title: string;
  copyCount: number;
  author: string;
  viewCount?: number;
  averageRating?: number;
}

/**
 * User activity analytics response
 */
export interface UserActivityAnalyticsDto {
  period: AnalyticsPeriodDto;
  topContributors: TopContributorDto[];
  engagement: UserEngagementMetricsDto;
  retention: UserRetentionMetricsDto;
  generatedAt: string;
}

/**
 * Top contributor information
 */
export interface TopContributorDto {
  userId: string;
  email: string;
  userName?: string;
  promptsCreated: number;
  commentsPosted: number;
  upvotesReceived: number;
  totalContributions: number;
}

/**
 * User engagement metrics
 */
export interface UserEngagementMetricsDto {
  averageSessionDuration: number;
  averagePromptViews: number;
  averageComments: number;
  averageVotes: number;
}

/**
 * User retention metrics
 */
export interface UserRetentionMetricsDto {
  day1: number;
  day7: number;
  day30: number;
  returningUsers: number;
}

/**
 * User search request parameters
 */
export interface UserSearchParams {
  email?: string;
  role?: string;
  status?: 'active' | 'suspended' | 'all';
  page?: number;
  pageSize?: number;
  sortBy?: 'createdAt' | 'email' | 'lastLogin';
  sortOrder?: 'asc' | 'desc';
}

/**
 * User list response
 */
export interface UserListResponse {
  users: UserDetailDto[];
  totalCount: number;
  page: number;
  pageSize: number;
}

/**
 * User detail information
 */
export interface UserDetailDto {
  id: string;
  email: string;
  userName?: string;
  emailConfirmed: boolean;
  roles: string[];
  createdAt: string;
  lastLoginAt?: string;
  isSuspended: boolean;
  suspendedAt?: string;
  suspendedBy?: string;
  suspensionReason?: string;
}

/**
 * Suspend user request
 */
export interface SuspendUserRequest {
  reason: string;
  duration?: number; // Duration in days, optional
}

/**
 * User activity history response
 */
export interface UserActivityHistoryResponse {
  userId: string;
  prompts: UserPromptActivityDto[];
  comments: UserCommentActivityDto[];
  votes: UserVoteActivityDto[];
  moderationActions: UserModerationActivityDto[];
}

/**
 * User prompt activity
 */
export interface UserPromptActivityDto {
  promptId: string;
  title: string;
  createdAt: string;
  upvotes: number;
  downvotes: number;
  viewCount: number;
  commentCount: number;
  isHidden: boolean;
}

/**
 * User comment activity
 */
export interface UserCommentActivityDto {
  commentId: string;
  promptId: string;
  commentText: string;
  createdAt: string;
  upvotes: number;
  downvotes: number;
  isDeleted: boolean;
  isHidden: boolean;
}

/**
 * User moderation activity
 */
export interface UserModerationActivityDto {
  actionId: string;
  actionType: string;
  targetType: string;
  targetId: string;
  performedAt: string;
  reason?: string;
}

/**
 * Platform analytics request parameters
 */
export interface PlatformAnalyticsParams {
  startDate: string; // ISO 8601 date string
  endDate: string; // ISO 8601 date string
  granularity?: 'hour' | 'day' | 'week' | 'month';
}

// ============================================================================
// Admin API v2 Service
// ============================================================================

/**
 * Admin API client (v2)
 * All endpoints require Admin or Moderator role
 */
export const adminApiV2 = {
  // ========================================
  // Dashboard & Analytics
  // ========================================

  /**
   * Get complete dashboard statistics
   *
   * @returns Dashboard stats with user, content, moderation, and activity metrics
   *
   * @example
   * ```ts
   * const stats = await adminApiV2.getDashboardStats();
   * console.log('Total users:', stats.users.total);
   * console.log('New users today:', stats.users.new.today);
   * ```
   */
  getDashboardStats: async (): Promise<DashboardStatsDto> => {
    const response = await apiClient.get('/admin/analytics/dashboard');
    return response.data;
  },

  /**
   * Get platform analytics with growth trends and engagement metrics
   *
   * @param params - Date range and granularity parameters
   * @returns Platform analytics with time-series data
   *
   * @example
   * ```ts
   * const analytics = await adminApiV2.getPlatformAnalytics({
   *   startDate: '2024-01-01',
   *   endDate: '2024-01-31',
   *   granularity: 'day'
   * });
   * ```
   */
  getPlatformAnalytics: async (params: PlatformAnalyticsParams): Promise<PlatformAnalyticsDto> => {
    const response = await apiClient.get('/admin/analytics/platform', { params });
    return response.data;
  },

  /**
   * Get user activity analytics
   *
   * @param params - Period, sort, and limit parameters
   * @returns User activity analytics with top contributors
   *
   * @example
   * ```ts
   * const analytics = await adminApiV2.getUserAnalytics({
   *   period: '30d',
   *   sortBy: 'activity',
   *   limit: 50
   * });
   * ```
   */
  getUserAnalytics: async (params?: {
    period?: string;
    sortBy?: string;
    limit?: number;
  }): Promise<UserActivityAnalyticsDto> => {
    const response = await apiClient.get('/admin/analytics/users', { params });
    return response.data;
  },

  // ========================================
  // User Management
  // ========================================

  /**
   * Search users with filters
   *
   * @param params - Search and pagination parameters
   * @returns Paginated list of users
   *
   * @example
   * ```ts
   * const result = await adminApiV2.searchUsers({
   *   email: 'user@example.com',
   *   role: 'Admin',
   *   page: 1,
   *   pageSize: 20
   * });
   * ```
   */
  searchUsers: async (params?: UserSearchParams): Promise<UserListResponse> => {
    const response = await apiClient.get('/admin/users', { params });
    return response.data;
  },

  /**
   * Get detailed information for a specific user
   *
   * @param userId - User ID
   * @returns User details with activity summary
   */
  getUserDetails: async (userId: string): Promise<UserDetailDto> => {
    const response = await apiClient.get(`/admin/users/${userId}`);
    return response.data;
  },

  /**
   * Get user activity history
   *
   * @param userId - User ID
   * @returns Complete activity history (prompts, comments, votes, moderation)
   */
  getUserActivity: async (userId: string): Promise<UserActivityHistoryResponse> => {
    const response = await apiClient.get(`/admin/users/${userId}/activity`);
    return response.data;
  },

  /**
   * Suspend a user
   *
   * @param userId - User ID
   * @param request - Suspension reason and optional duration
   * @returns Updated user details
   *
   * @example
   * ```ts
   * await adminApiV2.suspendUser('user-123', {
   *   reason: 'Violating community guidelines',
   *   duration: 7 // 7 days
   * });
   * ```
   */
  suspendUser: async (userId: string, request: SuspendUserRequest): Promise<UserDetailDto> => {
    const response = await apiClient.post(`/admin/users/${userId}/suspend`, request);
    return response.data;
  },

  /**
   * Unsuspend a user
   *
   * @param userId - User ID
   * @returns Updated user details
   */
  unsuspendUser: async (userId: string): Promise<UserDetailDto> => {
    const response = await apiClient.post(`/admin/users/${userId}/unsuspend`);
    return response.data;
  },
};

/**
 * Export individual functions for convenience
 */
export const {
  getDashboardStats,
  getPlatformAnalytics,
  getUserAnalytics,
  searchUsers,
  getUserDetails,
  getUserActivity,
  suspendUser,
  unsuspendUser,
} = adminApiV2;
