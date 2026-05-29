import { apiClient } from './client';

// ============================================================================
// TypeScript Interfaces (matching backend DTOs)
// ============================================================================

export interface SiteSettingResponse {
  id: number;
  key: string;
  value: string;
  valueType: string;
  category: string;
  description?: string;
  isPublic: boolean;
  isSensitive: boolean;
  updatedAt: string;
  updatedBy?: string;
  updatedByName?: string;
}

export interface SiteSettingsResponse {
  settings: SiteSettingResponse[];
  totalCount: number;
  categories: string[];
}

export interface FeatureFlagResponse {
  id: number;
  key: string;
  isEnabled: boolean;
  name: string;
  description?: string;
  updatedAt: string;
  updatedBy?: string;
  updatedByName?: string;
}

export interface FeatureFlagsResponse {
  flags: FeatureFlagResponse[];
  totalCount: number;
  enabledCount: number;
}

export interface UpdateSiteSettingRequest {
  value: string;
}

export interface UpdateFeatureFlagRequest {
  isEnabled: boolean;
}

export interface CreateSiteSettingRequest {
  key: string;
  value: string;
  valueType: string;
  category: string;
  description?: string;
  isPublic: boolean;
  isSensitive: boolean;
}

// ============================================================================
// Settings API Client
// ============================================================================

/**
 * Get all site settings, optionally filtered by category
 */
export async function getSettings(category?: string): Promise<SiteSettingsResponse> {
  const params = category ? { category } : {};
  const response = await apiClient.get<SiteSettingsResponse>('/admin/settings', { params });
  return response.data;
}

/**
 * Get a specific setting by key
 */
export async function getSetting(key: string): Promise<SiteSettingResponse> {
  const response = await apiClient.get<SiteSettingResponse>(`/admin/settings/${key}`);
  return response.data;
}

/**
 * Update a setting value
 */
export async function updateSetting(
  key: string,
  request: UpdateSiteSettingRequest
): Promise<SiteSettingResponse> {
  const response = await apiClient.put<SiteSettingResponse>(`/admin/settings/${key}`, request);
  return response.data;
}

/**
 * Create a new setting
 */
export async function createSetting(
  request: CreateSiteSettingRequest
): Promise<SiteSettingResponse> {
  const response = await apiClient.post<SiteSettingResponse>('/admin/settings', request);
  return response.data;
}

/**
 * Delete a setting by key
 */
export async function deleteSetting(key: string): Promise<void> {
  await apiClient.delete(`/admin/settings/${key}`);
}

// ============================================================================
// Feature Flags API Client
// ============================================================================

/**
 * Get all feature flags
 */
export async function getFeatureFlags(): Promise<FeatureFlagsResponse> {
  const response = await apiClient.get<FeatureFlagsResponse>('/admin/feature-flags');
  return response.data;
}

/**
 * Get a specific feature flag by key
 */
export async function getFeatureFlag(key: string): Promise<FeatureFlagResponse> {
  const response = await apiClient.get<FeatureFlagResponse>(`/admin/feature-flags/${key}`);
  return response.data;
}

/**
 * Toggle a feature flag
 */
export async function updateFeatureFlag(
  key: string,
  request: UpdateFeatureFlagRequest
): Promise<FeatureFlagResponse> {
  const response = await apiClient.put<FeatureFlagResponse>(`/admin/feature-flags/${key}`, request);
  return response.data;
}
