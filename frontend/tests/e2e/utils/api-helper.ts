/**
 * API Helper for E2E Tests
 *
 * Provides methods for interacting with the backend API during test setup and teardown.
 * Use this for creating test data or cleaning up after tests, not for testing the API itself.
 */

import { APIRequestContext, request as playwrightRequest } from '@playwright/test';

export class APIHelper {
  private baseURL: string;

  constructor(
    private request: APIRequestContext,
    baseURL?: string
  ) {
    this.baseURL = baseURL || process.env.API_BASE_URL || 'http://localhost:5118/api/v2';
  }

  /**
   * Create a new instance of APIHelper
   *
   * @param baseURL - Optional base URL for API requests
   * @returns Promise<APIHelper>
   */
  static async create(baseURL?: string): Promise<APIHelper> {
    const requestContext = await playwrightRequest.newContext({
      baseURL: baseURL || process.env.API_BASE_URL || 'http://localhost:5118/api/v2',
    });
    return new APIHelper(requestContext, baseURL);
  }

  /**
   * Register a new user via API
   *
   * @param userData - User registration data
   * @returns Response data with user ID and token
   */
  async registerUser(userData: {
    email: string;
    password: string;
    displayName: string;
  }): Promise<any> {
    const response = await this.request.post('/auth/register', {
      data: userData,
    });

    if (!response.ok()) {
      throw new Error(`Failed to register user: ${response.status()} ${await response.text()}`);
    }

    return await response.json();
  }

  /**
   * Login a user via API
   *
   * @param credentials - Email and password
   * @returns Response data with token
   */
  async loginUser(credentials: { email: string; password: string }): Promise<any> {
    const response = await this.request.post('/auth/login', {
      data: credentials,
    });

    if (!response.ok()) {
      throw new Error(`Failed to login user: ${response.status()} ${await response.text()}`);
    }

    return await response.json();
  }

  /**
   * Create a prompt via API
   *
   * @param promptData - Prompt data
   * @param token - Authentication token
   * @returns Response data with prompt ID
   */
  async createPrompt(
    promptData: {
      title: string;
      description: string;
      promptText: string;
      promptType: string;
      tags?: string[];
    },
    token: string
  ): Promise<any> {
    const response = await this.request.post('/prompts', {
      data: promptData,
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    if (!response.ok()) {
      throw new Error(`Failed to create prompt: ${response.status()} ${await response.text()}`);
    }

    return await response.json();
  }

  /**
   * Delete a prompt via API
   *
   * @param promptId - Prompt ID
   * @param token - Authentication token
   */
  async deletePrompt(promptId: string, token: string): Promise<void> {
    const response = await this.request.delete(`/prompts/${promptId}`, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    if (!response.ok() && response.status() !== 404) {
      throw new Error(`Failed to delete prompt: ${response.status()} ${await response.text()}`);
    }
  }

  /**
   * Create a comment via API
   *
   * @param promptId - Prompt ID
   * @param commentData - Comment data
   * @param token - Authentication token
   * @returns Response data with comment ID
   */
  async createComment(
    promptId: string,
    commentData: {
      commentText: string;
      parentCommentId?: string;
    },
    token: string
  ): Promise<any> {
    const response = await this.request.post(`/prompts/${promptId}/comments`, {
      data: commentData,
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    if (!response.ok()) {
      throw new Error(`Failed to create comment: ${response.status()} ${await response.text()}`);
    }

    return await response.json();
  }

  /**
   * Delete a comment via API
   *
   * @param promptId - Prompt ID
   * @param commentId - Comment ID
   * @param token - Authentication token
   */
  async deleteComment(promptId: string, commentId: string, token: string): Promise<void> {
    const response = await this.request.delete(`/prompts/${promptId}/comments/${commentId}`, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    if (!response.ok() && response.status() !== 404) {
      throw new Error(`Failed to delete comment: ${response.status()} ${await response.text()}`);
    }
  }

  /**
   * Get prompts list via API
   *
   * @param filters - Optional filters
   * @returns Response data with prompts array
   */
  async getPrompts(filters?: { search?: string; tags?: string[]; sort?: string }): Promise<any> {
    let url = '/prompts';
    const params = new URLSearchParams();

    if (filters?.search) params.append('search', filters.search);
    if (filters?.tags) filters.tags.forEach((tag) => params.append('tags', tag));
    if (filters?.sort) params.append('sort', filters.sort);

    if (params.toString()) {
      url += `?${params.toString()}`;
    }

    const response = await this.request.get(url);

    if (!response.ok()) {
      throw new Error(`Failed to get prompts: ${response.status()} ${await response.text()}`);
    }

    return await response.json();
  }

  /**
   * Cleanup test data created via API
   *
   * @param itemIds - Object with arrays of IDs to delete
   * @param token - Authentication token
   */
  async cleanupTestData(
    itemIds: {
      promptIds?: string[];
      commentIds?: Array<{ promptId: string; commentId: string }>;
    },
    token: string
  ): Promise<void> {
    // Delete prompts
    if (itemIds.promptIds) {
      for (const promptId of itemIds.promptIds) {
        try {
          await this.deletePrompt(promptId, token);
        } catch (error) {
          console.warn(`Failed to cleanup prompt ${promptId}:`, error);
        }
      }
    }

    // Delete comments
    if (itemIds.commentIds) {
      for (const { promptId, commentId } of itemIds.commentIds) {
        try {
          await this.deleteComment(promptId, commentId, token);
        } catch (error) {
          console.warn(`Failed to cleanup comment ${commentId}:`, error);
        }
      }
    }
  }

  /**
   * Dispose of the API request context
   */
  async dispose(): Promise<void> {
    await this.request.dispose();
  }
}
