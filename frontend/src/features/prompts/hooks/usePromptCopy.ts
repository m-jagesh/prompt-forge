import { promptsApi } from '@core/api/prompts';
import { toast } from '@shared/hooks/use-toast';
import { useMutation, useQueryClient } from '@tanstack/react-query';

interface UsePromptCopyOptions {
  promptId: string;
  promptText: string;
  onSuccess?: () => void;
  onError?: (error: Error) => void;
}

export function usePromptCopy({ promptId, promptText, onSuccess, onError }: UsePromptCopyOptions) {
  const queryClient = useQueryClient();

  const mutation = useMutation({
    mutationFn: async (textToCopy?: string) => {
      // Use provided text or default to promptText
      const finalText = textToCopy ?? promptText;

      // Copy to clipboard
      if (!navigator.clipboard) {
        throw new Error('Clipboard API not supported');
      }

      await navigator.clipboard.writeText(finalText);

      // Increment copy count on server
      await promptsApi.incrementCopyCount(promptId);
    },

    // Optimistic update - increment copy count immediately
    onMutate: async () => {
      // Cancel any outgoing refetches
      await queryClient.cancelQueries({ queryKey: ['prompt', promptId] });
      await queryClient.cancelQueries({ queryKey: ['prompts'] });

      // Snapshot the previous values
      const previousPromptDetail = queryClient.getQueryData(['prompt', promptId]);
      const previousPromptsList = queryClient.getQueryData(['prompts']);

      // Optimistically update prompt detail
      queryClient.setQueryData(['prompt', promptId], (old: unknown) => {
        if (!old || typeof old !== 'object') return old;
        const oldData = old as { copyCount?: number };
        return {
          ...oldData,
          copyCount: (oldData.copyCount || 0) + 1,
        };
      });

      // Optimistically update prompts list
      queryClient.setQueryData(['prompts'], (old: unknown) => {
        if (!old || typeof old !== 'object') return old;
        const oldData = old as { data?: Array<{ id: string; copyCount?: number }> };
        if (!oldData?.data) return old;
        return {
          ...oldData,
          data: oldData.data.map((prompt) =>
            prompt.id === promptId ? { ...prompt, copyCount: (prompt.copyCount || 0) + 1 } : prompt
          ),
        };
      });

      // Return context with previous values
      return { previousPromptDetail, previousPromptsList };
    },

    // On error, rollback to previous values
    onError: (error: unknown, _variables, context) => {
      if (context?.previousPromptDetail) {
        queryClient.setQueryData(['prompt', promptId], context.previousPromptDetail);
      }
      if (context?.previousPromptsList) {
        queryClient.setQueryData(['prompts'], context.previousPromptsList);
      }

      const err = error as {
        response?: { data?: { detail?: string }; status?: number };
        message?: string;
      };
      const errorMessage = err.response?.data?.detail || err.message || 'Failed to copy prompt';

      // Handle specific error cases
      if (err.message === 'Clipboard API not supported') {
        toast({
          title: 'Clipboard Not Supported',
          description: 'Your browser does not support automatic copying',
          variant: 'destructive',
        });
      } else if (err.response?.status === 429) {
        toast({
          title: 'Rate Limit Exceeded',
          description: 'Too many copies. Try again in 1 minute',
          variant: 'destructive',
        });
      } else if (err.response?.status === 404) {
        toast({
          title: 'Prompt Not Found',
          description: 'The prompt you tried to copy no longer exists',
          variant: 'destructive',
        });
      } else {
        toast({
          title: 'Copy Failed',
          description: errorMessage,
          variant: 'destructive',
        });
      }

      onError?.(error as Error);
    },

    // On success, invalidate queries to fetch fresh data
    onSuccess: () => {
      // Invalidate to ensure we have the latest server data
      queryClient.invalidateQueries({ queryKey: ['prompt', promptId] });
      queryClient.invalidateQueries({ queryKey: ['prompts'] });

      toast({
        title: 'Copied to Clipboard',
        description: 'Prompt text has been copied successfully',
      });

      onSuccess?.();
    },
  });

  return {
    copy: mutation.mutate,
    isLoading: mutation.isPending,
    isError: mutation.isError,
    error: mutation.error,
  };
}
