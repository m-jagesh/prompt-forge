import { apiClient } from '../client';

// Types for Metadata Configuration
export interface PromptTypeConfigResponse {
  id: string;
  name: string;
  displayName: string;
  iconEmoji?: string;
  isActive: boolean;
  sortOrder: number;
  usageCount: number;
  createdAt: string;
  updatedAt: string;
}

export interface AiModelConfigResponse {
  id: string;
  name: string;
  displayName: string;
  isActive: boolean;
  sortOrder: number;
  usageCount: number;
  createdAt: string;
  updatedAt: string;
}

export interface ProgrammingLanguageConfigResponse {
  id: string;
  name: string;
  displayName: string;
  isActive: boolean;
  sortOrder: number;
  usageCount: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreatePromptTypeRequest {
  name: string;
  displayName: string;
  iconEmoji?: string;
}

export interface UpdatePromptTypeRequest {
  displayName: string;
  iconEmoji?: string;
  sortOrder?: number;
}

export interface CreateAiModelRequest {
  name: string;
  displayName: string;
}

export interface UpdateAiModelRequest {
  displayName: string;
  sortOrder?: number;
}

export interface CreateProgrammingLanguageRequest {
  name: string;
  displayName: string;
}

export interface UpdateProgrammingLanguageRequest {
  displayName: string;
  sortOrder?: number;
}

export interface ReorderMetadataRequest {
  ids: string[];
}

export interface MetadataConfigListResponse<T> {
  items: T[];
  totalCount: number;
}

// Prompt Types API
export const promptTypesApi = {
  getAll: async (
    activeOnly?: boolean
  ): Promise<MetadataConfigListResponse<PromptTypeConfigResponse>> => {
    const params = activeOnly !== undefined ? { activeOnly } : {};
    const response = await apiClient.get('/admin/metadata-config/prompt-types', { params });
    return response.data;
  },

  getById: async (id: string): Promise<PromptTypeConfigResponse> => {
    const response = await apiClient.get(`/admin/metadata-config/prompt-types/${id}`);
    return response.data;
  },

  create: async (request: CreatePromptTypeRequest): Promise<PromptTypeConfigResponse> => {
    const response = await apiClient.post('/admin/metadata-config/prompt-types', request);
    return response.data;
  },

  update: async (
    id: string,
    request: UpdatePromptTypeRequest
  ): Promise<PromptTypeConfigResponse> => {
    const response = await apiClient.put(`/admin/metadata-config/prompt-types/${id}`, request);
    return response.data;
  },

  deactivate: async (id: string): Promise<void> => {
    await apiClient.delete(`/admin/metadata-config/prompt-types/${id}`);
  },

  reactivate: async (id: string): Promise<void> => {
    await apiClient.patch(`/admin/metadata-config/prompt-types/${id}/reactivate`);
  },

  reorder: async (ids: string[]): Promise<void> => {
    await apiClient.put('/admin/metadata-config/prompt-types/reorder', { ids });
  },
};

// AI Models API
export const aiModelsApi = {
  getAll: async (
    activeOnly?: boolean
  ): Promise<MetadataConfigListResponse<AiModelConfigResponse>> => {
    const params = activeOnly !== undefined ? { activeOnly } : {};
    const response = await apiClient.get('/admin/metadata-config/ai-models', { params });
    return response.data;
  },

  getById: async (id: string): Promise<AiModelConfigResponse> => {
    const response = await apiClient.get(`/admin/metadata-config/ai-models/${id}`);
    return response.data;
  },

  create: async (request: CreateAiModelRequest): Promise<AiModelConfigResponse> => {
    const response = await apiClient.post('/admin/metadata-config/ai-models', request);
    return response.data;
  },

  update: async (id: string, request: UpdateAiModelRequest): Promise<AiModelConfigResponse> => {
    const response = await apiClient.put(`/admin/metadata-config/ai-models/${id}`, request);
    return response.data;
  },

  deactivate: async (id: string): Promise<void> => {
    await apiClient.delete(`/admin/metadata-config/ai-models/${id}`);
  },

  reactivate: async (id: string): Promise<void> => {
    await apiClient.patch(`/admin/metadata-config/ai-models/${id}/reactivate`);
  },

  reorder: async (ids: string[]): Promise<void> => {
    await apiClient.put('/admin/metadata-config/ai-models/reorder', { ids });
  },
};

// Programming Languages API
export const programmingLanguagesApi = {
  getAll: async (
    activeOnly?: boolean
  ): Promise<MetadataConfigListResponse<ProgrammingLanguageConfigResponse>> => {
    const params = activeOnly !== undefined ? { activeOnly } : {};
    const response = await apiClient.get('/admin/metadata-config/programming-languages', {
      params,
    });
    return response.data;
  },

  getById: async (id: string): Promise<ProgrammingLanguageConfigResponse> => {
    const response = await apiClient.get(`/admin/metadata-config/programming-languages/${id}`);
    return response.data;
  },

  create: async (
    request: CreateProgrammingLanguageRequest
  ): Promise<ProgrammingLanguageConfigResponse> => {
    const response = await apiClient.post('/admin/metadata-config/programming-languages', request);
    return response.data;
  },

  update: async (
    id: string,
    request: UpdateProgrammingLanguageRequest
  ): Promise<ProgrammingLanguageConfigResponse> => {
    const response = await apiClient.put(
      `/admin/metadata-config/programming-languages/${id}`,
      request
    );
    return response.data;
  },

  deactivate: async (id: string): Promise<void> => {
    await apiClient.delete(`/admin/metadata-config/programming-languages/${id}`);
  },

  reactivate: async (id: string): Promise<void> => {
    await apiClient.patch(`/admin/metadata-config/programming-languages/${id}/reactivate`);
  },

  reorder: async (ids: string[]): Promise<void> => {
    await apiClient.put('/admin/metadata-config/programming-languages/reorder', { ids });
  },
};
