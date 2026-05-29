import { PromptTypeOption } from '@core/api/v2/metadataApi';
import { useFeatureFlag } from '@core/config/featureFlags';
import { logger } from '@core/utils/logger';
import { PROMPT_TYPES, PROMPT_TYPE_ICONS } from '@shared/lib/constants';
import { useMemo } from 'react';
import { useAiModels, useProgrammingLanguages, usePromptTypes } from './useMetadata';

/**
 * Unified metadata hooks that respect feature flags and provide graceful fallback
 *
 * Three-level fallback mechanism:
 * 1. Feature flag disabled → Use hardcoded constants (no API call)
 * 2. Feature flag enabled + API success → Use API data
 * 3. Feature flag enabled + API error → Log warning, use constants as fallback
 */

// ============================================================================
// Types
// ============================================================================

export interface MetadataConfigResult<T> {
  data: T;
  isLoading: boolean;
  error: Error | null;
  refetch?: () => void;
  source: 'constants' | 'api' | 'fallback';
}

// ============================================================================
// Constants Fallback Data
// ============================================================================

/**
 * Convert PROMPT_TYPES constant to PromptTypeOption format
 */
const PROMPT_TYPES_OPTIONS: PromptTypeOption[] = PROMPT_TYPES.map((type) => ({
  name: type,
  displayName: type,
  icon: PROMPT_TYPE_ICONS[type] || '📝',
}));

/**
 * Hardcoded AI models fallback
 */
const AI_MODELS_FALLBACK: { name: string; displayName: string }[] = [
  { name: 'GPT-4', displayName: 'GPT-4' },
  { name: 'GPT-3.5', displayName: 'GPT-3.5' },
  { name: 'Claude 3', displayName: 'Claude 3' },
  { name: 'Claude 2', displayName: 'Claude 2' },
  { name: 'Gemini Pro', displayName: 'Gemini Pro' },
  { name: 'Llama 2', displayName: 'Llama 2' },
  { name: 'Mistral', displayName: 'Mistral' },
  { name: 'Other', displayName: 'Other' },
];

/**
 * Hardcoded programming languages fallback
 */
const PROGRAMMING_LANGUAGES_FALLBACK: { name: string; displayName: string }[] = [
  { name: 'JavaScript', displayName: 'JavaScript' },
  { name: 'TypeScript', displayName: 'TypeScript' },
  { name: 'Python', displayName: 'Python' },
  { name: 'Java', displayName: 'Java' },
  { name: 'C#', displayName: 'C#' },
  { name: 'C++', displayName: 'C++' },
  { name: 'Go', displayName: 'Go' },
  { name: 'Rust', displayName: 'Rust' },
  { name: 'PHP', displayName: 'PHP' },
  { name: 'Ruby', displayName: 'Ruby' },
  { name: 'Swift', displayName: 'Swift' },
  { name: 'Kotlin', displayName: 'Kotlin' },
  { name: 'SQL', displayName: 'SQL' },
  { name: 'HTML/CSS', displayName: 'HTML/CSS' },
  { name: 'Other', displayName: 'Other' },
];

// ============================================================================
// Unified Hooks with Feature Flag
// ============================================================================

/**
 * Get prompt types configuration with feature flag support
 *
 * Behavior:
 * - Flag disabled: Returns constants immediately (no API call)
 * - Flag enabled: Fetches from API with caching
 * - API error: Falls back to constants with warning log
 *
 * @returns Metadata config result with data, loading state, error, and source indicator
 *
 * @example
 * ```tsx
 * const { data: promptTypes, isLoading, source } = usePromptTypesConfig();
 *
 * // source indicates where data came from:
 * // 'constants' - Feature flag disabled
 * // 'api' - Successfully fetched from API
 * // 'fallback' - API error, using constants
 * ```
 */
export function usePromptTypesConfig(): MetadataConfigResult<PromptTypeOption[]> {
  const isDynamicEnabled = useFeatureFlag('use_dynamic_metadata_config');
  const apiQuery = usePromptTypes();

  return useMemo(() => {
    // Feature flag disabled - use constants
    if (!isDynamicEnabled) {
      return {
        data: PROMPT_TYPES_OPTIONS,
        isLoading: false,
        error: null,
        source: 'constants' as const,
      };
    }

    // API error - fallback to constants
    if (apiQuery.error) {
      logger.warn(
        '[usePromptTypesConfig] Failed to fetch dynamic metadata, falling back to constants:',
        apiQuery.error
      );
      return {
        data: PROMPT_TYPES_OPTIONS,
        isLoading: false,
        error: apiQuery.error,
        refetch: apiQuery.refetch,
        source: 'fallback' as const,
      };
    }

    // API success or loading
    return {
      data: apiQuery.data || PROMPT_TYPES_OPTIONS,
      isLoading: apiQuery.isLoading,
      error: null,
      refetch: apiQuery.refetch,
      source: apiQuery.data ? ('api' as const) : ('constants' as const),
    };
  }, [isDynamicEnabled, apiQuery.data, apiQuery.isLoading, apiQuery.error, apiQuery.refetch]);
}

/**
 * Get AI models configuration with feature flag support
 *
 * @returns Metadata config result with AI models array
 *
 * @example
 * ```tsx
 * const { data: aiModels, isLoading, error } = useAiModelsConfig();
 *
 * if (isLoading) return <Skeleton />;
 *
 * return (
 *   <Select>
 *     {aiModels.map(model => (
 *       <Option key={model} value={model}>{model}</Option>
 *     ))}
 *   </Select>
 * );
 * ```
 */
export function useAiModelsConfig(): MetadataConfigResult<{ name: string; displayName: string }[]> {
  const isDynamicEnabled = useFeatureFlag('use_dynamic_metadata_config');
  const apiQuery = useAiModels();

  return useMemo(() => {
    // Feature flag disabled - use constants
    if (!isDynamicEnabled) {
      return {
        data: AI_MODELS_FALLBACK,
        isLoading: false,
        error: null,
        source: 'constants' as const,
      };
    }

    // API error - fallback to constants
    if (apiQuery.error) {
      logger.warn(
        '[useAiModelsConfig] Failed to fetch dynamic metadata, falling back to constants:',
        apiQuery.error
      );
      return {
        data: AI_MODELS_FALLBACK,
        isLoading: false,
        error: apiQuery.error,
        refetch: apiQuery.refetch,
        source: 'fallback' as const,
      };
    }

    // API success or loading
    return {
      data: apiQuery.data || AI_MODELS_FALLBACK,
      isLoading: apiQuery.isLoading,
      error: null,
      refetch: apiQuery.refetch,
      source: apiQuery.data ? ('api' as const) : ('constants' as const),
    };
  }, [isDynamicEnabled, apiQuery.data, apiQuery.isLoading, apiQuery.error, apiQuery.refetch]);
}

/**
 * Get programming languages configuration with feature flag support
 *
 * @returns Metadata config result with programming languages array
 *
 * @example
 * ```tsx
 * const { data: languages, isLoading, error } = useProgrammingLanguagesConfig();
 *
 * if (isLoading) return <Skeleton />;
 *
 * return (
 *   <Select>
 *     {languages.map(lang => (
 *       <Option key={lang} value={lang}>{lang}</Option>
 *     ))}
 *   </Select>
 * );
 * ```
 */
export function useProgrammingLanguagesConfig(): MetadataConfigResult<
  { name: string; displayName: string }[]
> {
  const isDynamicEnabled = useFeatureFlag('use_dynamic_metadata_config');
  const apiQuery = useProgrammingLanguages();

  return useMemo(() => {
    // Feature flag disabled - use constants
    if (!isDynamicEnabled) {
      return {
        data: PROGRAMMING_LANGUAGES_FALLBACK,
        isLoading: false,
        error: null,
        source: 'constants' as const,
      };
    }

    // API error - fallback to constants
    if (apiQuery.error) {
      logger.warn(
        '[useProgrammingLanguagesConfig] Failed to fetch dynamic metadata, falling back to constants:',
        apiQuery.error
      );
      return {
        data: PROGRAMMING_LANGUAGES_FALLBACK,
        isLoading: false,
        error: apiQuery.error,
        refetch: apiQuery.refetch,
        source: 'fallback' as const,
      };
    }

    // API success or loading
    return {
      data: apiQuery.data || PROGRAMMING_LANGUAGES_FALLBACK,
      isLoading: apiQuery.isLoading,
      error: null,
      refetch: apiQuery.refetch,
      source: apiQuery.data ? ('api' as const) : ('constants' as const),
    };
  }, [isDynamicEnabled, apiQuery.data, apiQuery.isLoading, apiQuery.error, apiQuery.refetch]);
}
