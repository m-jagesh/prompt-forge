/**
 * useCommentReaction Hook
 * Handles adding, changing, and removing reactions on comments
 */

import { apiClient } from '@core/api/client';
import { useToast } from '@shared/hooks/use-toast';
import { useMutation, useQueryClient } from '@tanstack/react-query';

export interface UseCommentReactionParams {
  /**
   * Comment ID to react to
   */
  commentId: string;
  /**
   * Prompt ID (for cache invalidation)
   */
  promptId: string;
}

/**
 * Hook for managing comment reactions with optimistic updates
 *
 * @example
 * ```tsx
 * const { reactToComment, removeReaction, isLoading } = useCommentReaction({
 *   commentId: '123',
 *   promptId: '456'
 * });
 *
 * // Add or change reaction
 * reactToComment(2); // 2 = Helpful
 *
 * // Remove reaction
 * removeReaction();
 * ```
 */
export function useCommentReaction({ commentId, promptId }: UseCommentReactionParams) {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  // Mutation for adding/changing a reaction
  const reactMutation = useMutation({
    mutationFn: async (reactionType: number) => {
      const response = await apiClient.post(`/comments/${commentId}/react`, {
        reactionType,
      });
      return response.data;
    },
    onSuccess: () => {
      // Invalidate comment queries to refresh counts
      queryClient.invalidateQueries({ queryKey: ['comments', promptId] });
      queryClient.invalidateQueries({ queryKey: ['comment', commentId] });
      queryClient.invalidateQueries({ queryKey: ['comment-replies', commentId] });
    },
    onError: (error: any) => {
      const message = error.response?.data?.message || 'Failed to add reaction';
      toast({
        title: 'Error',
        description: message,
        variant: 'destructive',
      });
    },
  });

  // Mutation for removing a reaction
  const removeReactionMutation = useMutation({
    mutationFn: async () => {
      const response = await apiClient.delete(`/comments/${commentId}/react`);
      return response.data;
    },
    onSuccess: () => {
      // Invalidate comment queries to refresh counts
      queryClient.invalidateQueries({ queryKey: ['comments', promptId] });
      queryClient.invalidateQueries({ queryKey: ['comment', commentId] });
      queryClient.invalidateQueries({ queryKey: ['comment-replies', commentId] });
    },
    onError: (error: any) => {
      const message = error.response?.data?.message || 'Failed to remove reaction';
      toast({
        title: 'Error',
        description: message,
        variant: 'destructive',
      });
    },
  });

  return {
    /**
     * Add or change a reaction (1=Like, 2=Helpful, 3=Insightful, 4=Funny, 5=Celebrate)
     */
    reactToComment: reactMutation.mutate,
    /**
     * Remove the current reaction
     */
    removeReaction: removeReactionMutation.mutate,
    /**
     * Whether any mutation is in progress
     */
    isLoading: reactMutation.isPending || removeReactionMutation.isPending,
  };
}
