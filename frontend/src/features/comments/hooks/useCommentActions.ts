/**
 * useCommentActions Hook
 * React Query mutations for comment create, update, delete operations
 */

import {
  createComment,
  createReply,
  deleteComment,
  hideComment,
  unhideComment,
  updateComment,
} from '@core/api/comments-v2';
import { handleApiError } from '@shared/lib/error-handler';
import type { CommentResponse, CreateCommentRequest } from '@shared/types';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useRef } from 'react';
import { toast } from 'sonner';

interface UseCommentActionsOptions {
  /**
   * Prompt ID (for cache invalidation)
   */
  promptId?: string;
  /**
   * Parent comment ID (for replies)
   */
  parentId?: string;
  /**
   * Success callback
   */
  onSuccess?: (comment: CommentResponse) => void;
  /**
   * Error callback
   */
  onError?: (error: string) => void;
  /**
   * Show toast notifications
   */
  showToast?: boolean;
}

interface UseCommentActionsReturn {
  /**
   * Create a new top-level comment
   */
  createComment: (data: CreateCommentRequest) => Promise<CommentResponse>;
  /**
   * Create a reply to a comment
   */
  createReply: (data: CreateCommentRequest) => Promise<CommentResponse>;
  /**
   * Update a comment
   */
  updateComment: (commentId: string, commentText: string) => Promise<CommentResponse>;
  /**
   * Delete a comment (soft delete)
   */
  deleteComment: (commentId: string) => Promise<void>;
  /**
   * Hide a comment (moderator only)
   */
  hideComment: (commentId: string) => Promise<void>;
  /**
   * Unhide a comment (moderator only)
   */
  unhideComment: (commentId: string) => Promise<void>;
  /**
   * Whether any mutation is in progress
   */
  isLoading: boolean;
}

/**
 * Hook for comment CRUD operations
 * Provides mutations for creating, updating, and deleting comments
 *
 * @param options - Configuration options
 *
 * @example
 * ```tsx
 * function CommentForm({ promptId }: { promptId: string }) {
 *   const { createComment, isLoading } = useCommentActions({ promptId });
 *   const [text, setText] = useState('');
 *
 *   const handleSubmit = async () => {
 *     await createComment({
 *       commentText: text,
 *       authorName: 'John Doe'
 *     });
 *     setText('');
 *   };
 *
 *   return (
 *     <form onSubmit={handleSubmit}>
 *       <textarea value={text} onChange={e => setText(e.target.value)} />
 *       <button disabled={isLoading}>Post Comment</button>
 *     </form>
 *   );
 * }
 * ```
 */
export function useCommentActions(options: UseCommentActionsOptions = {}): UseCommentActionsReturn {
  const { promptId, parentId, onSuccess, onError, showToast = true } = options;

  const queryClient = useQueryClient();

  // Create comment mutation
  const createCommentMutation = useMutation({
    mutationFn: (data: CreateCommentRequest) => {
      if (!promptId) {
        throw new Error('promptId is required for creating comments');
      }
      return createComment(promptId, data);
    },
    onSuccess: (comment) => {
      // Invalidate comments list
      if (promptId) {
        queryClient.invalidateQueries({ queryKey: ['comments', promptId] });
      }

      if (showToast) {
        toast.success('Comment posted successfully');
      }

      onSuccess?.(comment);
    },
    onError: (error) => {
      const message = handleApiError(error);

      if (showToast) {
        toast.error(message);
      }

      onError?.(message);
    },
  });

  // Create reply mutation
  const createReplyMutation = useMutation({
    mutationFn: (data: CreateCommentRequest) => {
      if (!parentId) {
        throw new Error('parentId is required for creating replies');
      }
      return createReply(parentId, data);
    },
    onSuccess: (comment) => {
      // Invalidate parent comment's replies
      if (parentId) {
        queryClient.invalidateQueries({ queryKey: ['comment-replies', parentId] });
      }

      // Also invalidate main comments list
      if (promptId) {
        queryClient.invalidateQueries({ queryKey: ['comments', promptId] });
      }

      if (showToast) {
        toast.success('Reply posted successfully');
      }

      onSuccess?.(comment);
    },
    onError: (error) => {
      const message = handleApiError(error);

      if (showToast) {
        toast.error(message);
      }

      onError?.(message);
    },
  });

  // Update comment mutation
  const updateCommentMutation = useMutation({
    mutationFn: ({ commentId, commentText }: { commentId: string; commentText: string }) =>
      updateComment(commentId, commentText),
    onSuccess: (comment) => {
      // Invalidate specific comment
      queryClient.invalidateQueries({ queryKey: ['comment', comment.id] });

      // Invalidate comments list
      if (promptId) {
        queryClient.invalidateQueries({ queryKey: ['comments', promptId] });
      }

      if (showToast) {
        toast.success('Comment updated successfully');
      }

      onSuccess?.(comment);
    },
    onError: (error) => {
      const message = handleApiError(error);

      if (showToast) {
        toast.error(message);
      }

      onError?.(message);
    },
  });

  // Delete comment mutation
  const deleteCommentMutation = useMutation({
    mutationFn: (commentId: string) => deleteComment(commentId),
    onSuccess: () => {
      // Invalidate comments list
      if (promptId) {
        queryClient.invalidateQueries({ queryKey: ['comments', promptId] });
      }

      if (parentId) {
        queryClient.invalidateQueries({ queryKey: ['comment-replies', parentId] });
      }

      if (showToast) {
        toast.success('Comment deleted');
      }
    },
    onError: (error) => {
      const message = handleApiError(error);

      if (showToast) {
        toast.error(message);
      }

      onError?.(message);
    },
  });

  // Hide comment mutation (moderator)
  const hideCommentMutation = useMutation({
    mutationFn: (commentId: string) => hideComment(commentId),
    onSuccess: () => {
      if (promptId) {
        queryClient.invalidateQueries({ queryKey: ['comments', promptId] });
      }

      if (showToast) {
        toast.success('Comment hidden');
      }
    },
    onError: (error) => {
      const message = handleApiError(error);

      if (showToast) {
        toast.error(message);
      }

      onError?.(message);
    },
  });

  // Unhide comment mutation (moderator)
  const unhideCommentMutation = useMutation({
    mutationFn: (commentId: string) => unhideComment(commentId),
    onSuccess: () => {
      if (promptId) {
        queryClient.invalidateQueries({ queryKey: ['comments', promptId] });
      }

      if (showToast) {
        toast.success('Comment unhidden');
      }
    },
    onError: (error) => {
      const message = handleApiError(error);

      if (showToast) {
        toast.error(message);
      }

      onError?.(message);
    },
  });

  // CS-41236: In-flight tracking refs for request deduplication
  const inFlightCreateComment = useRef(false);
  const inFlightCreateReply = useRef(false);
  const inFlightUpdateComment = useRef(false);
  const inFlightDeleteComment = useRef(false);

  const isLoading =
    createCommentMutation.isPending ||
    createReplyMutation.isPending ||
    updateCommentMutation.isPending ||
    deleteCommentMutation.isPending ||
    hideCommentMutation.isPending ||
    unhideCommentMutation.isPending;

  return {
    createComment: async (data) => {
      // CS-41236: Prevent concurrent createComment calls
      if (inFlightCreateComment.current) {
        return Promise.reject(new Error('Comment submission already in progress'));
      }

      inFlightCreateComment.current = true;
      try {
        return await createCommentMutation.mutateAsync(data);
      } finally {
        inFlightCreateComment.current = false;
      }
    },
    createReply: async (data) => {
      // CS-41236: Prevent concurrent createReply calls
      if (inFlightCreateReply.current) {
        return Promise.reject(new Error('Reply submission already in progress'));
      }

      inFlightCreateReply.current = true;
      try {
        return await createReplyMutation.mutateAsync(data);
      } finally {
        inFlightCreateReply.current = false;
      }
    },
    updateComment: async (commentId, commentText) => {
      // CS-41236: Prevent concurrent updateComment calls
      if (inFlightUpdateComment.current) {
        return Promise.reject(new Error('Comment update already in progress'));
      }

      inFlightUpdateComment.current = true;
      try {
        return await updateCommentMutation.mutateAsync({ commentId, commentText });
      } finally {
        inFlightUpdateComment.current = false;
      }
    },
    deleteComment: async (commentId) => {
      // CS-41236: Prevent concurrent deleteComment calls
      if (inFlightDeleteComment.current) {
        return Promise.reject(new Error('Comment deletion already in progress'));
      }

      inFlightDeleteComment.current = true;
      try {
        return await deleteCommentMutation.mutateAsync(commentId);
      } finally {
        inFlightDeleteComment.current = false;
      }
    },
    hideComment: (commentId) => hideCommentMutation.mutateAsync(commentId),
    unhideComment: (commentId) => unhideCommentMutation.mutateAsync(commentId),
    isLoading,
  };
}
