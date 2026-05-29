import { useMutation, useQueryClient, type UseMutationOptions } from '@tanstack/react-query';
import { useToast } from './use-toast';

/**
 * Custom hook for mutations with automatic optimistic updates and error handling
 * PERF-018: Standardized mutation pattern with rollback
 *
 * This hook provides a consistent pattern for mutations with:
 * - Automatic optimistic updates
 * - Rollback on error
 * - Toast notifications
 * - Type safety
 *
 * @example
 * ```tsx
 * const votePrompt = useOptimisticMutation({
 *   mutationFn: async (vars: { promptId: string; voteType: string }) => {
 *     return await voteApi.vote(vars.promptId, vars.voteType);
 *   },
 *   optimisticUpdate: (queryClient, vars) => {
 *     optimisticallyUpdateVote(queryClient, vars.promptId, vars.voteType, null);
 *     return { previousVote: null }; // Return context for rollback
 *   },
 *   rollback: (queryClient, context) => {
 *     // Refetch to get correct state
 *     queryClient.invalidateQueries({ queryKey: queryKeys.prompts.detail(context.promptId) });
 *   },
 *   successMessage: 'Vote recorded!',
 *   errorMessage: 'Failed to record vote',
 * });
 * ```
 */
export function useOptimisticMutation<TData, TVariables, TContext = unknown>(
  options: UseMutationOptions<TData, Error, TVariables, TContext> & {
    /** Success toast message */
    successMessage?: string;
    /** Error toast message */
    errorMessage?: string;
    /** Show success toast (default: true if successMessage provided) */
    showSuccessToast?: boolean;
    /** Show error toast (default: true) */
    showErrorToast?: boolean;
    /** Function to perform optimistic update before mutation */
    optimisticUpdate?: (
      queryClient: ReturnType<typeof useQueryClient>,
      variables: TVariables
    ) => TContext;
    /** Function to rollback optimistic update on error */
    rollback?: (
      queryClient: ReturnType<typeof useQueryClient>,
      context: TContext,
      variables: TVariables
    ) => void;
  }
) {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  const {
    successMessage,
    errorMessage,
    showSuccessToast = !!successMessage,
    showErrorToast = true,
    optimisticUpdate,
    rollback,
    ...mutationOptions
  } = options;

  return useMutation<TData, Error, TVariables, TContext>({
    ...mutationOptions,

    // Optimistic update before mutation
    onMutate: async (variables) => {
      // Call user's onMutate first
      let userContext: TContext | undefined;
      if (mutationOptions.onMutate) {
        userContext = await mutationOptions.onMutate(variables);
      }

      // Perform optimistic update if provided
      let optimisticContext: TContext | undefined;
      if (optimisticUpdate) {
        optimisticContext = optimisticUpdate(queryClient, variables);
      }

      // Merge contexts (user context takes precedence)
      return (userContext !== undefined ? userContext : optimisticContext) as TContext;
    },

    // Success handler
    onSuccess: (data, variables, context) => {
      if (showSuccessToast && successMessage) {
        toast({
          title: 'Success',
          description: successMessage,
        });
      }
      mutationOptions.onSuccess?.(data, variables, context);
    },

    // Error handler with rollback
    onError: (error, variables, context) => {
      // Rollback optimistic update
      if (context !== undefined && rollback) {
        rollback(queryClient, context, variables);
      }

      if (showErrorToast) {
        toast({
          variant: 'destructive',
          title: 'Error',
          description: errorMessage || error.message || 'An error occurred',
        });
      }

      mutationOptions.onError?.(error, variables, context);
    },

    // Always call user's onSettled
    onSettled: (data, error, variables, context) => {
      mutationOptions.onSettled?.(data, error, variables, context);
    },
  });
}

/**
 * Simplified version for mutations without optimistic updates
 * Just handles toast notifications consistently
 *
 * @example
 * ```tsx
 * const deletePrompt = useSimpleMutation({
 *   mutationFn: async (id: string) => {
 *     return await promptApi.delete(id);
 *   },
 *   successMessage: 'Prompt deleted successfully',
 *   errorMessage: 'Failed to delete prompt',
 *   onSuccess: () => {
 *     queryClient.invalidateQueries({ queryKey: queryKeys.prompts.all });
 *     navigate('/');
 *   },
 * });
 * ```
 */
export function useSimpleMutation<TData, TVariables>(
  options: UseMutationOptions<TData, Error, TVariables> & {
    successMessage?: string;
    errorMessage?: string;
    showSuccessToast?: boolean;
    showErrorToast?: boolean;
  }
) {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  const {
    successMessage,
    errorMessage,
    showSuccessToast = !!successMessage,
    showErrorToast = true,
    ...mutationOptions
  } = options;

  return useMutation<TData, Error, TVariables>({
    ...mutationOptions,

    onSuccess: (data, variables, context) => {
      if (showSuccessToast && successMessage) {
        toast({
          title: 'Success',
          description: successMessage,
        });
      }
      mutationOptions.onSuccess?.(data, variables, context);
    },

    onError: (error, variables, context) => {
      if (showErrorToast) {
        toast({
          variant: 'destructive',
          title: 'Error',
          description: errorMessage || error.message || 'An error occurred',
        });
      }

      mutationOptions.onError?.(error, variables, context);
    },
  });
}
