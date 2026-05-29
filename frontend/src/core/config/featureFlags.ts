/**
 * Feature Flags Configuration
 * Controls enabling/disabling of experimental or gradual rollout features
 */

/**
 * Feature flag definitions
 * All flags default to false for safety
 */
export const FEATURE_FLAGS = {
  /**
   * Use dynamic metadata configuration from API instead of hardcoded constants
   * - Default: false (uses hardcoded constants)
   * - When enabled: Fetches metadata from backend API with intelligent caching
   * - Falls back to constants if API fails
   * - Env variable: VITE_FEATURE_DYNAMIC_METADATA
   */
  use_dynamic_metadata_config: false,
} as const;

export type FeatureFlagKey = keyof typeof FEATURE_FLAGS;

/**
 * Get feature flag value
 * Checks environment variable override first, then falls back to default
 *
 * @param flag - Feature flag key
 * @returns Boolean indicating if feature is enabled
 */
export function getFeatureFlag(flag: FeatureFlagKey): boolean {
  // Check for environment variable override
  const envKey = `VITE_FEATURE_${flag.toUpperCase()}`;
  const envValue = import.meta.env[envKey];

  if (envValue !== undefined) {
    return envValue === 'true' || envValue === '1';
  }

  // Fall back to default
  return FEATURE_FLAGS[flag];
}

/**
 * Hook to access feature flags in components
 *
 * @param flag - Feature flag key
 * @returns Boolean indicating if feature is enabled
 *
 * @example
 * ```tsx
 * const isDynamicMetadata = useFeatureFlag('use_dynamic_metadata_config');
 * ```
 */
export function useFeatureFlag(flag: FeatureFlagKey): boolean {
  return getFeatureFlag(flag);
}

/**
 * Check if all required flags are enabled
 * Useful for features that depend on multiple flags
 *
 * @param flags - Array of feature flag keys
 * @returns Boolean indicating if all flags are enabled
 */
export function areAllFlagsEnabled(flags: FeatureFlagKey[]): boolean {
  return flags.every((flag) => getFeatureFlag(flag));
}

/**
 * Check if any of the flags are enabled
 *
 * @param flags - Array of feature flag keys
 * @returns Boolean indicating if at least one flag is enabled
 */
export function isAnyFlagEnabled(flags: FeatureFlagKey[]): boolean {
  return flags.some((flag) => getFeatureFlag(flag));
}
