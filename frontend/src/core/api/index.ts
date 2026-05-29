/**
 * API Services - Barrel Export
 * Central export point for all API services
 */

// Client & Configuration
export * from './client';

// API Services (v2)
export * from './admin-v2';
export * from './comments-v2';
export * from './insights';

// FEATURE_026: Public user profiles APIs
export {
  followUser,
  getFollowStatus,
  getFollowers,
  getFollowing,
  getPublicProfile,
  unfollowUser,
  updateProfile,
  type BadgeSummaryDto,
  type CommentSummaryDto,
  type FollowStatusResponse,
  type PromptSummaryDto,
  type PublicProfileResponse,
  type UpdateProfileRequest,
  type UserSummaryDto,
} from './users';

export {
  getUserSettings,
  updateUserSettings,
  type DisplaySettingsDto,
  type NotificationPreferencesDto,
  type PrivacySettingsDto,
  type UpdateUserSettingsRequest,
  type UserSettingsResponse,
} from './user-settings';

// FEATURE_026: User mentions API
export { searchUsernames, type UsernameSearchResponse } from './mentions';

// FEATURE_026: Activity feed API
export {
  getFeed,
  getUserActivity,
  type ActivityFeedItem,
  type ActivityFeedResult,
  type ActivityType,
  type GetFeedParams,
  type GetUserActivityParams,
} from './activity-feed';

// Legacy API Services
export * from './admin';
export * from './comments';
export * from './moderation';
export * from './prompts';
export * from './ratings';
