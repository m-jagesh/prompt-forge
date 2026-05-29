import { apiClient } from './client';

// ============================================================================
// TypeScript Interfaces (matching backend DTOs)
// ============================================================================

/**
 * User notification preferences response from backend
 */
export interface NotificationPreferencesResponse {
  userId: string;
  commentsEnabled: boolean;
  commentsFrequency: string;
  votesEnabled: boolean;
  votesFrequency: string;
  moderationEnabled: boolean;
  moderationFrequency: string;
  digestsEnabled: boolean;
  digestsFrequency: string;
  systemEnabled: boolean;
  unsubscribedAll: boolean;
  version: number;
  updatedAt: string;
}

/**
 * Request to update user notification preferences
 */
export interface UpdateNotificationPreferencesRequest {
  commentsEnabled: boolean;
  commentsFrequency: string;
  votesEnabled: boolean;
  votesFrequency: string;
  digestsEnabled: boolean;
  digestsFrequency: string;
  systemEnabled: boolean;
  unsubscribedAll: boolean;
  version: number;
}

// ============================================================================
// Notifications API Client
// ============================================================================

/**
 * Get the current user's notification preferences
 * Auto-creates default preferences if none exist
 */
export async function getNotificationPreferences(): Promise<NotificationPreferencesResponse> {
  const response = await apiClient.get<NotificationPreferencesResponse>(
    '/users/me/notification-preferences'
  );
  return response.data;
}

/**
 * Update the current user's notification preferences
 * Uses optimistic concurrency control via version field
 *
 * @param request - Updated preferences with version for concurrency control
 * @returns Updated preferences
 * @throws 409 Conflict if preferences were modified by another request
 */
export async function updateNotificationPreferences(
  request: UpdateNotificationPreferencesRequest
): Promise<NotificationPreferencesResponse> {
  const response = await apiClient.put<NotificationPreferencesResponse>(
    '/users/me/notification-preferences',
    request
  );
  return response.data;
}
