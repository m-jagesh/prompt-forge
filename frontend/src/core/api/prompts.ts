/**
 * Prompts API service
 * Handles all prompt-related API calls
 */
import type { PromptQueryParams, SearchFilters } from '@/features/shared/types';
import { apiClient, buildQueryString } from './client';
import {
  CreatePromptRequest,
  PromptDetailResponse,
  PromptListItemResponse,
  PromptListResponse,
  UpdatePromptRequest,
} from './types.generated';

// ============================================================================
// Prompts API
// ============================================================================

export const promptsApi = {
  /**
   * Get paginated list of prompts
   */
  async list(params: PromptQueryParams = {}): Promise<PromptListResponse> {
    const page = params.page || 1;
    const pageSize = params.pageSize || 10;
    const skip = (page - 1) * pageSize;

    const queryString = buildQueryString({
      skip,
      take: pageSize,
      sort: params.sort, // v2 API sort parameter
      sortBy: params.sortBy,
      sortOrder: params.sortOrder,
      targetModel: params.targetModel,
      language: params.language,
      useCaseTag: params.useCaseTag,
      ownerUserId: params.ownerUserId,
    });

    const response = await apiClient.get<PromptListResponse>(`/prompts${queryString}`);
    return response.data;
  },

  /**
   * Get a single prompt by ID
   */
  async getById(id: string): Promise<PromptDetailResponse> {
    const response = await apiClient.get<PromptDetailResponse>(`/prompts/${id}`);
    return response.data;
  },

  /**
   * Create a new prompt
   */
  async create(data: CreatePromptRequest): Promise<PromptDetailResponse> {
    const response = await apiClient.post<PromptDetailResponse>('/prompts', data);
    return response.data;
  },

  /**
   * Update an existing prompt
   */
  async update(id: string, data: UpdatePromptRequest): Promise<PromptDetailResponse> {
    const response = await apiClient.put<PromptDetailResponse>(`/prompts/${id}`, data);
    return response.data;
  },

  /**
   * Delete a prompt
   */
  async delete(id: string): Promise<void> {
    await apiClient.delete(`/prompts/${id}`);
  },

  /**
   * Increment view count for a prompt
   */
  async incrementViewCount(id: string): Promise<void> {
    await apiClient.post(`/prompts/${id}/views`);
  },

  /**
   * Increment copy count for a prompt
   */
  async incrementCopyCount(id: string): Promise<void> {
    await apiClient.post(`/prompts/${id}/copy`);
  },

  /**
   * Search prompts with text query and filters
   * Feature: 003-advanced-search-filters
   *
   * @param searchTerm - Text search query (optional)
   * @param filters - Selected filters (type, models, languages, use cases)
   * @param sortBy - Sort order: newest, oldest, most-rated, best-rated, relevance (optional)
   * @param cursor - Pagination cursor from previous response (optional)
   * @param pageSize - Number of results per page (default: 10)
   */
  async search(
    searchTerm?: string,
    filters: SearchFilters = { targetModels: [], languages: [], useCaseTags: [] },
    sortBy?: string,
    cursor?: string,
    pageSize: number = 10
  ): Promise<PromptListResponse> {
    // Build query parameters - use skip/take for pagination
    const params: Record<string, string | number> = {};

    if (searchTerm) {
      params.searchTerm = searchTerm;
    }

    if (filters.promptType) {
      params.type = filters.promptType;
    }

    if (filters.targetModels.length > 0) {
      params.targetModels = filters.targetModels.join(',');
    }

    if (filters.languages.length > 0) {
      params.languages = filters.languages.join(',');
    }

    if (filters.useCaseTags.length > 0) {
      params.useCaseTags = filters.useCaseTags.join(',');
    }

    if (sortBy) {
      params.sortBy = sortBy;
    }

    // Note: cursor-based pagination not yet implemented, using skip/take
    params.skip = 0;
    params.take = pageSize;

    const queryString = buildQueryString(params);
    const response = await apiClient.get<PromptListResponse>(`/prompts${queryString}`);
    return response.data;
  },

  /**
   * Get recent prompts (sorted by created date)
   */
  async getRecent(
    pageSize: number = 10,
    sort: string = 'recent'
  ): Promise<PromptListItemResponse[]> {
    const queryString = buildQueryString({
      skip: 0,
      take: pageSize,
      sort,
    });

    const response = await apiClient.get<PromptListResponse>(`/prompts${queryString}`);
    return response.data.items || [];
  },

  /**
   * Get popular prompts (sorted by rating)
   */
  async getPopular(pageSize: number = 10): Promise<PromptListItemResponse[]> {
    const response = await this.list({
      page: 1,
      pageSize,
      sortBy: 'rating',
      sortOrder: 'desc',
    });
    return response.items || [];
  },

  /**
   * Get trending prompts (sorted by upvotes + views)
   */
  async getTrending(pageSize: number = 10): Promise<PromptListItemResponse[]> {
    const response = await this.list({
      page: 1,
      pageSize,
      sortBy: 'popular',
      sortOrder: 'desc',
    });
    return response.items || [];
  },
  /**
   * Get user's rating for a prompt
   * Requires authentication
   */
  async getUserRating(promptId: string): Promise<RatingResponse | null> {
    try {
      const response = await apiClient.get(`/prompts/${promptId}/ratings/me`);
      return response.data;
    } catch (error) {
      if (axios.isAxiosError(error) && error.response?.status === 404) {
        return null;
      }
      throw error;
    }
  },

  /**
   * Get paginated version history for a prompt
   */
  async getVersions(
    promptId: string,
    cursor?: string,
    limit: number = 20
  ): Promise<{
    versions: Array<{
      id: string;
      versionNumber: number;
      title: string;
      createdAt: string;
      changedBySessionId?: string;
      isArchived: boolean;
    }>;
    totalCount: number;
    nextCursor?: string;
    hasMore: boolean;
    pageSize: number;
  }> {
    const queryString = buildQueryString({
      cursor,
      limit,
    });
    const response = await apiClient.get(`/prompts/${promptId}/versions${queryString}`);
    return response.data;
  },

  /**
   * Get a specific version by number
   */
  async getVersionByNumber(
    promptId: string,
    versionNumber: number
  ): Promise<{
    id: string;
    versionNumber: number;
    title: string;
    description?: string;
    promptText: string;
    targetModels: string[];
    languages: string[];
    promptType?: string;
    useCaseTags: string[];
    createdAt: string;
    changedBySessionId?: string;
    isArchived: boolean;
  }> {
    const response = await apiClient.get(`/prompts/${promptId}/versions/${versionNumber}`);
    return response.data;
  },

  /**
   * Restore a previous version (non-destructive - creates new version)
   */
  async restoreVersion(
    promptId: string,
    versionNumber: number
  ): Promise<{
    promptId: string;
    restoredFromVersion: number;
    newVersionNumber: number;
    message: string;
  }> {
    const response = await apiClient.post(`/prompts/${promptId}/versions/${versionNumber}/restore`);
    return response.data;
  },
};
