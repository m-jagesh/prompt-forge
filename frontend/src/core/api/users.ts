import { apiClient } from './client';

/**
 * User Profiles API
 * FEATURE_026: Public user profiles endpoints
 */

// ============================================================================
// Types
// ============================================================================

export interface PublicProfileResponse {
  userId: string;
  username: string;
  displayName: string | null;
  avatarUrl?: string | null; // FEATURE_026: Avatar URL
  bio: string | null;
  isPublic: boolean;
  reputationScore: number;
  stats: UserStatsDto;
  badges: BadgeSummaryDto[];
  recentPrompts: PromptSummaryDto[];
  recentComments: CommentSummaryDto[];
  isFollowing: boolean;
  joinedAt: string;
}

export interface UserStatsDto {
  promptCount: number;
  commentCount: number;
  upvotesReceived: number;
  reactionsReceived: number;
  followerCount: number;
  followingCount: number;
}

export interface BadgeSummaryDto {
  badgeId: string;
  name: string;
  description: string;
  iconName: string;
  category: string;
  criteria: string;
  points: number;
  awardedAt: string;
}

export interface PromptSummaryDto {
  id: string;
  title: string;
  category: string;
  upvotes: number;
  downvotes: number;
  commentCount: number;
  createdAt: string;
}

export interface CommentSummaryDto {
  id: string;
  promptId: string;
  promptTitle: string;
  content: string;
  upvotes: number;
  downvotes: number;
  createdAt: string;
}

export interface UserSummaryDto {
  userId: string;
  username: string;
  displayName: string | null;
  avatarUrl?: string | null; // FEATURE_026: Avatar URL
  reputationScore: number;
  followerCount: number;
  isFollowing: boolean;
}

export interface UserListResponse {
  users: UserSummaryDto[];
  total: number;
  hasMore: boolean;
}

export interface UpdateProfileRequest {
  displayName?: string | null;
  bio?: string | null;
  isPublic?: boolean;
}

export interface FollowStatusResponse {
  isFollowing: boolean;
}

export interface UploadAvatarResponse {
  message: string;
  avatarUrl: string;
}

// ============================================================================
// API Functions
// ============================================================================

/**
 * Get a user's public profile by username
 */
export async function getPublicProfile(username: string): Promise<PublicProfileResponse> {
  const response = await apiClient.get<PublicProfileResponse>(
    `/users/${encodeURIComponent(username)}/profile`
  );
  return response.data;
}

/**
 * Get a user's followers (paginated)
 */
export async function getFollowers(
  userId: string,
  page: number = 1,
  pageSize: number = 20
): Promise<UserListResponse> {
  const response = await apiClient.get<UserListResponse>(`/users/${userId}/followers`, {
    params: { page, pageSize },
  });
  return response.data;
}

/**
 * Get users that a user is following (paginated)
 */
export async function getFollowing(
  userId: string,
  page: number = 1,
  pageSize: number = 20
): Promise<UserListResponse> {
  const response = await apiClient.get<UserListResponse>(`/users/${userId}/following`, {
    params: { page, pageSize },
  });
  return response.data;
}

/**
 * Update the current user's profile
 */
export async function updateProfile(data: UpdateProfileRequest): Promise<void> {
  await apiClient.put('/users/me/profile', data);
}

/**
 * Follow a user
 */
export async function followUser(userId: string): Promise<void> {
  await apiClient.post(`/users/${userId}/follow`);
}

/**
 * Unfollow a user
 */
export async function unfollowUser(userId: string): Promise<void> {
  await apiClient.delete(`/users/${userId}/follow`);
}

/**
 * Check if the current user is following another user
 */
export async function getFollowStatus(userId: string): Promise<FollowStatusResponse> {
  const response = await apiClient.get<FollowStatusResponse>(`/users/${userId}/follow/status`);
  return response.data;
}

/**
 * Upload an avatar image for the current user
 * FEATURE_026: Avatar upload
 */
export async function uploadAvatar(file: File): Promise<UploadAvatarResponse> {
  const formData = new FormData();
  formData.append('file', file);

  const response = await apiClient.post<UploadAvatarResponse>('/users/me/avatar', formData, {
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  });
  return response.data;
}

/**
 * Delete the current user's avatar
 * FEATURE_026: Avatar delete
 */
export async function deleteAvatar(): Promise<void> {
  await apiClient.delete('/users/me/avatar');
}

/**
 * Search for usernames (for @mention autocomplete)
 * FEATURE_026: User mention autocomplete
 */
export async function searchUsernames(query: string, limit: number = 10): Promise<string[]> {
  const response = await apiClient.get<string[]>('/users/search', {
    params: { q: query, limit },
  });
  return response.data;
}
