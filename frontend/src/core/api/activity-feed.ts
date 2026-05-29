import { apiClient } from './client';

/**
 * Activity Feed API
 * FEATURE_026: Activity feed for followed users
 */

// ============================================================================
// Types
// ============================================================================

export type ActivityType =
  | 'PromptCreated'
  | 'CommentPosted'
  | 'BadgeEarned'
  | 'PromptUpvoted'
  | 'CommentUpvoted'
  | 'UserFollowed'
  | 'PromptEdited'
  | 'CommentEdited';

export interface ActivityFeedItem {
  id: string;
  userId: string;
  username: string;
  displayName?: string;
  activityType: ActivityType;
  targetType?: string;
  targetId?: string;
  content?: string;
  createdAt: string;
}

export interface ActivityFeedResult {
  items: ActivityFeedItem[];
  totalCount: number;
  page: number;
  pageSize: number;
  hasMore: boolean;
}

export interface GetFeedParams {
  page?: number;
  pageSize?: number;
  activityType?: ActivityType;
}

export interface GetUserActivityParams {
  userId: string;
  page?: number;
  pageSize?: number;
}

// ============================================================================
// API Functions
// ============================================================================

/**
 * Get activity feed from followed users
 */
export async function getFeed(params: GetFeedParams = {}): Promise<ActivityFeedResult> {
  const response = await apiClient.get<ActivityFeedResult>('/feed', { params });
  return response.data;
}

/**
 * Get a user's activity history
 */
export async function getUserActivity(params: GetUserActivityParams): Promise<ActivityFeedResult> {
  const { userId, ...queryParams } = params;
  const response = await apiClient.get<ActivityFeedResult>(`/feed/user/${userId}`, {
    params: queryParams,
  });
  return response.data;
}
