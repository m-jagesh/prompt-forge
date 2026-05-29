import { apiClient } from '../client';

/**
 * Public Metadata API Service
 * These endpoints are public (no authentication required) and provide
 * metadata configuration for dropdown options and filters.
 */

// ============================================================================
// Types - Frontend Format (matches existing constants)
// ============================================================================

/**
 * Prompt Type option matching existing PROMPT_TYPES constant format
 */
export interface PromptTypeOption {
  name: string;
  displayName: string;
  icon: string;
}

/**
 * Generic metadata option format
 */
export interface MetadataOption {
  name: string;
  displayName: string;
}

// ============================================================================
// Types - Backend Response Format
// ============================================================================

interface PromptTypeConfigResponse {
  id: string;
  name: string;
  displayName: string;
  iconEmoji: string | null;
  isActive: boolean;
  sortOrder: number;
  usageCount: number;
  createdAt: string;
  updatedAt: string;
}

interface AiModelConfigResponse {
  id: string;
  name: string;
  displayName: string;
  isActive: boolean;
  sortOrder: number;
  usageCount: number;
  createdAt: string;
  updatedAt: string;
}

interface ProgrammingLanguageConfigResponse {
  id: string;
  name: string;
  displayName: string;
  isActive: boolean;
  sortOrder: number;
  usageCount: number;
  createdAt: string;
  updatedAt: string;
}

// ============================================================================
// Transformation Functions
// ============================================================================

/**
 * Transform backend prompt types response to frontend format
 * - Filters out inactive items
 * - Sorts by sort order
 * - Maps to simplified format matching constants
 * - Provides default icon if missing
 */
function transformPromptTypes(response: PromptTypeConfigResponse[]): PromptTypeOption[] {
  return response
    .filter((item) => item.isActive)
    .sort((a, b) => a.sortOrder - b.sortOrder)
    .map((item) => ({
      name: item.name,
      displayName: item.displayName,
      icon: item.iconEmoji || '📝', // Default icon
    }));
}

/**
 * Transform backend AI models response to frontend format
 * Returns array of metadata options with name and displayName
 */
function transformAiModels(response: AiModelConfigResponse[]): MetadataOption[] {
  return response
    .filter((item) => item.isActive)
    .sort((a, b) => a.sortOrder - b.sortOrder)
    .map((item) => ({
      name: item.name,
      displayName: item.displayName,
    }));
}

/**
 * Transform backend programming languages response to frontend format
 * Returns array of metadata options with name and displayName
 */
function transformProgrammingLanguages(
  response: ProgrammingLanguageConfigResponse[]
): MetadataOption[] {
  return response
    .filter((item) => item.isActive)
    .sort((a, b) => a.sortOrder - b.sortOrder)
    .map((item) => ({
      name: item.name,
      displayName: item.displayName,
    }));
}

// ============================================================================
// API Methods (Public endpoints - no auth required)
// ============================================================================

/**
 * Fetch active prompt types from backend
 * Public endpoint - no authentication required
 *
 * @returns Array of prompt type options with name, display name, and icon
 * @throws Error if API request fails
 */
export async function getPromptTypes(): Promise<PromptTypeOption[]> {
  const response = await apiClient.get<PromptTypeConfigResponse[]>('/metadata/prompt-types');
  return transformPromptTypes(response.data);
}

/**
 * Fetch active AI models from backend
 * Public endpoint - no authentication required
 *
 * @returns Array of AI model options with name and display name
 * @throws Error if API request fails
 */
export async function getAiModels(): Promise<MetadataOption[]> {
  const response = await apiClient.get<AiModelConfigResponse[]>('/metadata/ai-models');
  return transformAiModels(response.data);
}

/**
 * Fetch active programming languages from backend
 * Public endpoint - no authentication required
 *
 * @returns Array of programming language options with name and display name
 * @throws Error if API request fails
 */
export async function getProgrammingLanguages(): Promise<MetadataOption[]> {
  const response = await apiClient.get<ProgrammingLanguageConfigResponse[]>(
    '/metadata/programming-languages'
  );
  return transformProgrammingLanguages(response.data);
}

// ============================================================================
// Export API object for convenience
// ============================================================================

export const metadataApi = {
  getPromptTypes,
  getAiModels,
  getProgrammingLanguages,
};
