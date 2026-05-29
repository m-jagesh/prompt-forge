import { apiClient } from './client';

/**
 * User Settings API
 * FEATURE_026: User settings and preferences
 */

// ============================================================================
// Types
// ============================================================================

export interface UserSettingsResponse {
  privacy: PrivacySettingsDto;
  notifications: NotificationPreferencesDto;
  display: DisplaySettingsDto;
}

export interface PrivacySettingsDto {
  showEmail: boolean;
  showActivity: boolean;
  showStats: boolean;
  allowFollowers: boolean;
}

export interface NotificationPreferencesDto {
  emailOnCommentReply: boolean;
  emailOnMention: boolean;
  emailOnNewFollower: boolean;
  emailOnPromptUpdate: boolean;
  inAppNotifications: boolean;
}

export interface DisplaySettingsDto {
  theme: 'system' | 'light' | 'dark';
}

export interface UpdateUserSettingsRequest {
  privacy?: PrivacySettingsDto;
  notifications?: NotificationPreferencesDto;
  display?: DisplaySettingsDto;
}

// ============================================================================
// API Functions
// ============================================================================

/**
 * Get the current user's settings
 */
export async function getUserSettings(): Promise<UserSettingsResponse> {
  const response = await apiClient.get<UserSettingsResponse>('/users/me/settings');
  return response.data;
}

/**
 * Update the current user's settings (partial update)
 */
export async function updateUserSettings(data: UpdateUserSettingsRequest): Promise<void> {
  await apiClient.put('/users/me/settings', data);
}
