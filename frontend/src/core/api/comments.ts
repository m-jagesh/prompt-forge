/**
 * Comments API service
 * Handles all comment-related API calls
 */
import { getSessionId } from '@core/storage/session';
import { apiClient } from './client';
import { CommentResponse, CreateCommentRequest } from './types';

// ============================================================================
// Comments API
// ============================================================================

export const commentsApi = {
  /**
   * Get all comments for a prompt (includes user vote status if session available)
   */
  async listByPrompt(promptId: string, sortBy: string = 'popular'): Promise<CommentResponse[]> {
    const sessionId = getSessionId();
    const params: Record<string, string> = { sortBy };
    if (sessionId) {
      params.sessionId = sessionId;
    }
    const response = await apiClient.get<CommentResponse[]>(`/comments/prompt/${promptId}`, {
      params,
    });
    return response.data;
  },

  /**
   * Get a single comment by ID
   */
  async getById(commentId: string): Promise<CommentResponse> {
    const response = await apiClient.get<CommentResponse>(`/comments/${commentId}`);
    return response.data;
  },

  /**
   * Create a new comment
   */
  async create(promptId: string, data: CreateCommentRequest): Promise<CommentResponse> {
    const response = await apiClient.post<CommentResponse>(`/comments/prompt/${promptId}`, data);
    return response.data;
  },

  /**
   * Update a comment (author only)
   * Note: Backend doesn't support comment updates yet
   */
  async update(commentId: string, data: { commentText: string }): Promise<CommentResponse> {
    const response = await apiClient.put<CommentResponse>(`/comments/${commentId}`, data);
    return response.data;
  },

  /**
   * Delete a comment (author only)
   */
  async delete(commentId: string): Promise<void> {
    await apiClient.delete(`/comments/${commentId}`);
  },

  /**
   * Get comment thread (comment and all replies)
   */
  async getThread(commentId: string): Promise<CommentResponse[]> {
    const response = await apiClient.get<CommentResponse[]>(`/comments/${commentId}/thread`);
    return response.data;
  },

  /**
   * Upvote a comment
   */
  async upvote(commentId: string): Promise<void> {
    await apiClient.post(`/comments/${commentId}/upvote`);
  },

  /**
   * Downvote a comment
   */
  async downvote(commentId: string): Promise<void> {
    await apiClient.post(`/comments/${commentId}/downvote`);
  },

  /**
   * Remove vote from a comment
   */
  async removeVote(commentId: string): Promise<void> {
    await apiClient.delete(`/comments/${commentId}/vote`);
  },
};
