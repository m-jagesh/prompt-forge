/**
 * Comments API Service for v2 API
 * Threaded comment system with voting and moderation
 */

import type {
  CommentResponse,
  CreateCommentRequest,
  ListCommentsParams,
  PaginatedResponse,
  UpdateCommentRequest,
} from '@shared/types';
import { apiClient } from './client';

// Type alias for convenience
type Comment = CommentResponse;

/**
 * Map frontend sort values to backend API sort values
 */
function mapSortToApi(sort?: string): string {
  switch (sort) {
    case 'top':
      return 'score';
    case 'newest':
      return 'newest';
    case 'oldest':
      return 'oldest';
    default:
      return 'newest';
  }
}

/**
 * List comments for a prompt
 * @param promptId - Prompt ID
 * @param params - Query parameters for pagination, sorting, filtering
 * @returns Paginated list of comments
 */
export async function listComments(
  promptId: string,
  params?: ListCommentsParams
): Promise<PaginatedResponse<Comment>> {
  // Map frontend sort to backend sortBy
  const apiParams = {
    ...params,
    sortBy: params?.sort ? mapSortToApi(params.sort) : undefined,
    sort: undefined, // Remove frontend sort param
  };

  const response = await apiClient.get<any>(`/comments/prompt/${promptId}`, { params: apiParams });

  // Handle different response structures
  const data = response.data;
  return {
    items: data.comments || data.items || [],
    comments: data.comments,
    totalCount: data.totalCount || 0,
    hasMore: data.hasMore,
    nextCursor: data.nextCursor,
    count: data.count,
  };
}

/**
 * Get a single comment by ID
 * @param commentId - Comment ID
 * @returns Comment details
 */
export async function getComment(commentId: string): Promise<Comment> {
  const response = await apiClient.get<Comment>(`/comments/${commentId}`);
  return response.data;
}

/**
 * Get replies to a comment
 * @param commentId - Parent comment ID
 * @param params - Query parameters for pagination
 * @returns Paginated list of reply comments
 */
export async function getReplies(
  commentId: string,
  params?: ListCommentsParams
): Promise<PaginatedResponse<Comment>> {
  // Map frontend sort to backend sortBy
  const apiParams = {
    ...params,
    sortBy: params?.sort ? mapSortToApi(params.sort) : undefined,
    sort: undefined, // Remove frontend sort param
  };

  const response = await apiClient.get<any>(`/comments/${commentId}/replies`, {
    params: apiParams,
  });

  const data = response.data;
  return {
    items: data.comments || data.items || [],
    comments: data.comments,
    totalCount: data.totalCount || 0,
    hasMore: data.hasMore,
    nextCursor: data.nextCursor,
    count: data.count,
  };
}

/**
 * Create a top-level comment on a prompt
 * @param promptId - Prompt ID
 * @param data - Comment data
 * @returns Created comment
 */
export async function createComment(
  promptId: string,
  data: CreateCommentRequest
): Promise<Comment> {
  const response = await apiClient.post<Comment>(`/comments/prompt/${promptId}`, data);
  return response.data;
}

/**
 * Create a reply to an existing comment
 * @param parentId - Parent comment ID
 * @param data - Comment data
 * @returns Created reply comment
 */
export async function createReply(parentId: string, data: CreateCommentRequest): Promise<Comment> {
  // Get the parent comment to find the promptId
  const parentComment = await getComment(parentId);

  // Create reply by posting to the prompt endpoint with parentCommentId
  const response = await apiClient.post<Comment>(`/comments/prompt/${parentComment.promptId}`, {
    ...data,
    parentCommentId: parentId,
  });
  return response.data;
}

/**
 * Update a comment
 * @param commentId - Comment ID
 * @param commentText - New comment text
 * @returns Updated comment
 */
export async function updateComment(commentId: string, commentText: string): Promise<Comment> {
  const response = await apiClient.put<Comment>(`/comments/${commentId}`, {
    commentText,
  } as UpdateCommentRequest);
  return response.data;
}

/**
 * Delete a comment (soft delete)
 * Comment will show as "[deleted]" but preserve thread structure
 * @param commentId - Comment ID
 */
export async function deleteComment(commentId: string): Promise<void> {
  await apiClient.delete(`/comments/${commentId}`);
}

/**
 * Hide a comment (moderator action)
 * @param commentId - Comment ID
 */
export async function hideComment(commentId: string): Promise<void> {
  await apiClient.post(`/comments/${commentId}/hide`);
}

/**
 * Unhide a comment (moderator action)
 * @param commentId - Comment ID
 */
export async function unhideComment(commentId: string): Promise<void> {
  await apiClient.post(`/comments/${commentId}/unhide`);
}

// ============================================================================
// Helper functions
// ============================================================================

/**
 * Check if comment can have replies
 * Maximum depth is 5 levels
 * @param depth - Current comment depth
 * @returns true if replies are allowed
 */
export function canReplyToComment(depth: number): boolean {
  return depth < 5;
}

/**
 * Get comment depth indicator text
 * @param depth - Comment depth (0-5)
 * @returns Depth indicator text
 */
export function getCommentDepthLabel(depth: number): string {
  const labels = [
    'Top-level comment',
    'Reply',
    'Reply (2nd level)',
    'Reply (3rd level)',
    'Reply (4th level)',
    'Reply (5th level)',
  ];
  return labels[Math.min(depth, 5)] || labels[0];
}
