/**
 * React Query hook for prompt version management
 */
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { promptsApi } from '@core/api/prompts';
import { toast } from '@shared/hooks/use-toast';
import { useNavigate } from 'react-router-dom';

/**
 * Hook to fetch paginated version history for a prompt
 */
export function usePromptVersions(promptId: string, cursor?: string, limit: number = 20) {
  return useQuery({
    queryKey: ['prompt', promptId, 'versions', cursor],
    queryFn: () => promptsApi.getVersions(promptId, cursor, limit),
    enabled: !!promptId,
    staleTime: 1000 * 60 * 2, // 2 minutes (matches backend cache)
  });
}

/**
 * Hook to fetch a specific version by number
 */
export function usePromptVersion(promptId: string, versionNumber: number) {
  return useQuery({
    queryKey: ['prompt', promptId, 'version', versionNumber],
    queryFn: () => promptsApi.getVersionByNumber(promptId, versionNumber),
    enabled: !!promptId && versionNumber > 0,
    staleTime: 1000 * 60 * 2, // 2 minutes (matches backend cache)
  });
}

/**
 * Hook to restore a previous version
 */
export function useRestoreVersion(promptId: string) {
  const queryClient = useQueryClient();
  const navigate = useNavigate();

  return useMutation({
    mutationFn: (versionNumber: number) => promptsApi.restoreVersion(promptId, versionNumber),
    onSuccess: (data) => {
      // Invalidate prompt and version caches
      queryClient.invalidateQueries({ queryKey: ['prompt', promptId] });
      queryClient.invalidateQueries({ queryKey: ['prompt', promptId, 'versions'] });

      // Show success toast
      toast({
        title: 'Version Restored',
        description: data.message,
      });

      // Navigate back to prompt detail to show restored content
      navigate(`/prompts/${promptId}`);
    },
    onError: (error: any) => {
      // Handle different error types
      const status = error?.response?.status;
      const detail = error?.response?.data?.detail || error?.message;

      let title = 'Restore Failed';
      let description = detail || 'An unexpected error occurred';

      if (status === 403) {
        title = 'Unauthorized';
        description = 'You are not authorized to restore this prompt';
      } else if (status === 404) {
        title = 'Not Found';
        description =
          'The version you are trying to restore could not be found or has been archived';
      } else if (status === 409) {
        title = 'Conflict';
        description = 'The prompt was modified by another user. Please refresh and try again.';
      }

      toast({
        title,
        description,
        variant: 'destructive',
      });
    },
  });
}
