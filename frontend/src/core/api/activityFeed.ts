import { apiClient } from './client';

/**
 * Activity Feed API
 * FEATURE_026: Activity feed for followed users
 */

// ============================================================================
// Types
// ============================================================================

export interface ActivityFeedItem {
  id: string;
  userId: string;
  username: string;
  displayName: string | null;
  activityType: 'PromptCreated' | 'CommentPosted' | 'BadgeEarned';
  targetType: string | null;
  targetId: string | null;
  content: string | null;
  createdAt: string;
}

export interface ActivityFeedResult {
  items: ActivityFeedItem[];
  totalCount: number;
  page: number;
  pageSize: number;
  hasMore: boolean;
}

// ============================================================================
// API Functions
// ============================================================================

/**
 * Get activity feed from followed users
 */
export async function getActivityFeed(
  page: number = 1,
  pageSize: number = 20,
  activityType?: string
): Promise<ActivityFeedResult> {
  const params: Record<string, any> = { page, pageSize };
  if (activityType) {
    params.activityType = activityType;
  }

  const response = await apiClient.get<ActivityFeedResult>('/feed', { params });
  return response.data;
}

/**
 * Get a user's activity history
 */
export async function getUserActivity(
  userId: string,
  page: number = 1,
  pageSize: number = 20
): Promise<ActivityFeedResult> {
  const response = await apiClient.get<ActivityFeedResult>(`/feed/user/${userId}`, {
    params: { page, pageSize },
  });
  return response.data;
}

/**
 * Mark activity feed as read
 */
export async function markFeedAsRead(): Promise<void> {
  await apiClient.post('/feed/mark-read');
}

/**
 * Get unread activity count
 */
export async function getUnreadCount(): Promise<number> {
  const response = await apiClient.get<number>('/feed/unread-count');
  return response.data;
}
