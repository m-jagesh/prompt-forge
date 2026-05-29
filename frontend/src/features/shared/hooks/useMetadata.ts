import { metadataApi, MetadataOption, PromptTypeOption } from '@core/api/v2/metadataApi';
import { useQuery, UseQueryResult } from '@tanstack/react-query';

/**
 * TanStack Query hooks for fetching metadata configuration with intelligent caching
 *
 * Caching Strategy:
 * - Stale time: 5 minutes (data doesn't change often)
 * - Cache time: 10 minutes (keep in memory even if unused)
 * - Refetch on window focus: false (admin changes are manual)
 * - Refetch on mount: false (use cached data if available)
 * - Refetch on reconnect: true (get latest after connection loss)
 * - Retry: 2 attempts with exponential backoff
 */

// ============================================================================
// Cache Configuration
// ============================================================================

const METADATA_CACHE_CONFIG = {
  staleTime: 5 * 60 * 1000, // 5 minutes
  gcTime: 10 * 60 * 1000, // 10 minutes (renamed from cacheTime in React Query v5)
  refetchOnWindowFocus: false,
  refetchOnMount: false, // CRITICAL: Don't refetch on mount if we have cached data
  refetchOnReconnect: true,
  retry: 2,
} as const;

// ============================================================================
// Hooks
// ============================================================================

/**
 * Fetch prompt types from backend with caching
 *
 * @returns Query result with prompt types data, loading state, error, and refetch function
 *
 * @example
 * ```tsx
 * const { data: promptTypes, isLoading, error, refetch } = usePromptTypes();
 *
 * if (isLoading) return <Skeleton />;
 * if (error) return <Error message={error.message} />;
 *
 * return (
 *   <Select>
 *     {promptTypes.map(type => (
 *       <Option key={type.name} value={type.name}>
 *         {type.icon} {type.displayName}
 *       </Option>
 *     ))}
 *   </Select>
 * );
 * ```
 */
export function usePromptTypes(): UseQueryResult<PromptTypeOption[], Error> {
  return useQuery({
    queryKey: ['metadata', 'prompt-types'],
    queryFn: metadataApi.getPromptTypes,
    ...METADATA_CACHE_CONFIG,
  });
}

/**
 * Fetch AI models from backend with caching
 *
 * @returns Query result with AI models array, loading state, error, and refetch function
 *
 * @example
 * ```tsx
 * const { data: aiModels, isLoading, error, refetch } = useAiModels();
 *
 * if (isLoading) return <Skeleton />;
 * if (error) return <Error message={error.message} />;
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
export function useAiModels(): UseQueryResult<MetadataOption[], Error> {
  return useQuery({
    queryKey: ['metadata', 'ai-models'],
    queryFn: metadataApi.getAiModels,
    ...METADATA_CACHE_CONFIG,
  });
}

/**
 * Fetch programming languages from backend with caching
 *
 * @returns Query result with programming languages array, loading state, error, and refetch function
 *
 * @example
 * ```tsx
 * const { data: languages, isLoading, error, refetch } = useProgrammingLanguages();
 *
 * if (isLoading) return <Skeleton />;
 * if (error) return <Error message={error.message} />;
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
export function useProgrammingLanguages(): UseQueryResult<MetadataOption[], Error> {
  return useQuery({
    queryKey: ['metadata', 'programming-languages'],
    queryFn: metadataApi.getProgrammingLanguages,
    ...METADATA_CACHE_CONFIG,
  });
}
