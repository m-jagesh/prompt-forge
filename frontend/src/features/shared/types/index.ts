/**
 * Centralized type exports
 *
 * This file re-exports ALL auto-generated types from backend contracts
 * and adds ONLY frontend-specific types that don't exist in the backend.
 *
 * 🎯 Principle: If a type exists in backend contracts, don't duplicate it here!
 */

// ============================================================================
// Re-export ALL generated types from backend contracts
// ============================================================================
export * from '../../../core/api/types.generated';

// Import specific types needed for extending
import type { PromptListItemResponse } from '../../../core/api/types.generated';

// ============================================================================
// Frontend-only types (no backend equivalent)
// ============================================================================

/**
 * Session Management
 * Used for anonymous user tracking with localStorage
 */
export interface SessionInfo {
  sessionId: string;
  createdAt: string; // ISO 8601 date string
  isAnonymous?: boolean;
}

/**
 * Comment sorting options (frontend UI)
 */
export type CommentSort = 'newest' | 'oldest' | 'top';

/**
 * Comment list query parameters (frontend API calls)
 */
export interface ListCommentsParams {
  cursor?: string;
  pageSize?: number;
  sort?: CommentSort;
  depth?: number;
}

/**
 * Generic paginated response wrapper (v2 API)
 * Handles different pagination response formats from various endpoints
 */
export interface PaginatedResponse<T> {
  items?: T[];
  data?: T[];
  comments?: T[]; // Comment endpoints use this
  meta?: {
    cursor?: string;
    pageSize: number;
    hasMore: boolean;
    totalCount?: number;
  };
  nextCursor?: string;
  hasMore?: boolean;
  count?: number;
  totalCount?: number;
}

/**
 * RFC 7807 Problem Details (API error responses)
 * Extended from generated ApiError with additional traceId field
 */
export interface ProblemDetails {
  type?: string;
  title: string;
  status: number;
  detail?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}

// ============================================================================
// Type Aliases (convenience)
// ============================================================================

// ============================================================================
// Type Aliases for Legacy Code Compatibility
// ============================================================================

/**
 * Legacy alias for PromptListItemResponse
 * Backend PromptListItemResponse already includes all fields including commentCount
 * @deprecated Use PromptListItemResponse directly
 */
export type PromptWithComments = PromptListItemResponse;

// ============================================================================
// Query Parameter Types (Frontend API Calls)
// ============================================================================

/**
 * Query parameters for prompt list endpoints
 */
export interface PromptQueryParams {
  page?: number;
  pageSize?: number;
  sortBy?: 'created' | 'rating' | 'popular';
  sortOrder?: 'asc' | 'desc';
  targetModel?: string;
  language?: string;
  useCaseTag?: string;
  search?: string;
  ownerUserId?: string;
  /** Sort parameter for v2 API (newest, oldest, most-rated, best-rated, most-viewed, most-copied, most-discussed) */
  sort?: string;
}

/**
 * Complete search query parameters including filters and pagination
 * Sent to backend API: GET /api/v2/search
 */
export interface SearchQueryParams {
  /** Text search term (optional) */
  searchTerm?: string;
  /** Filter by AI models (comma-separated in URL) */
  targetModels?: string[];
  /** Filter by programming languages (comma-separated in URL) */
  languages?: string[];
  /** Filter by use case tags (comma-separated in URL) */
  useCaseTags?: string[];
  /** Pagination cursor from previous response */
  cursor?: string;
  /** Number of results per page (default: 10) */
  pageSize?: number;
}

/**
 * Search results wrapper
 */
export interface SearchResponse {
  prompts: PromptListItemResponse[];
  totalCount: number;
}

// ============================================================================
// Advanced Search with Filters (Feature: 003-advanced-search-filters)
// ============================================================================

/**
 * Available filter options fetched from backend API
 * Backend endpoint: GET /api/v2/filters/options
 */
export interface FilterOptions {
  /** Available AI models (e.g., ["GPT-4", "Claude 3 Opus"]) */
  targetModels: string[];
  /** Available programming languages (e.g., ["Python", "TypeScript"]) */
  languages: string[];
  /** Available use case tags (e.g., ["Code Generation", "Debugging"]) */
  useCaseTags: string[];
}

/**
 * User's currently selected filter values
 * Synced with URL query parameters via useSearchFilters hook
 */
export interface SearchFilters {
  /** Selected prompt type to filter by */
  promptType?: string;
  /** Selected AI models to filter by */
  targetModels: string[];
  /** Selected programming languages to filter by */
  languages: string[];
  /** Selected use case tags to filter by */
  useCaseTags: string[];
}

// ============================================================================
// Sort Mode (Feature: 018-prompt-list-sorting)
// ============================================================================

/**
 * Available sort modes for prompt lists
 * Determines how prompts are ordered in the UI
 *
 * Backend API sort options (for /api/v2/prompts?sortBy=):
 * - newest: Sort by createdAt DESC (default without search term)
 * - oldest: Sort by createdAt ASC
 * - most-rated: Sort by rating count DESC
 * - best-rated: Sort by average rating DESC
 * - relevance: Sort by search relevance (default with search term)
 * - most-viewed: Sort by view count DESC ✅
 * - most-copied: Sort by copy count DESC ✅
 * - most-discussed: Sort by comment count DESC ✅
 *
 * Legacy frontend sort modes (for backward compatibility):
 * - recent: Alias for 'newest'
 * - popular: Sort by (upvotes - downvotes) DESC
 * - topRated: Alias for 'best-rated'
 */
export type SortMode =
  // Backend API sort options (v2)
  | 'newest' // Backend: Sort by createdAt DESC
  | 'oldest' // Backend: Sort by createdAt ASC
  | 'most-rated' // Backend: Sort by rating count DESC
  | 'best-rated' // Backend: Sort by average rating DESC
  | 'relevance' // Backend: Sort by search relevance
  | 'most-viewed' // Backend: Sort by view count DESC ✅
  | 'most-copied' // Backend: Sort by copy count DESC ✅
  | 'most-discussed' // Backend: Sort by comment count DESC ✅
  // Legacy frontend sort modes (for backward compatibility)
  | 'recent' // Legacy: Sort by createdAt DESC
  | 'popular' // Legacy: Sort by (upvotes - downvotes) DESC
  | 'topRated'; // Legacy: Sort by averageRating DESC

// ============================================================================
// Error Handling Classes
// ============================================================================

/**
 * API Error class with additional helper methods
 * Wraps ProblemDetails interface with convenience methods
 */
export class ApiError extends Error {
  constructor(
    public statusCode: number,
    public problemDetails: ProblemDetails,
    public originalError?: unknown
  ) {
    super(problemDetails.detail || problemDetails.title);
    this.name = 'ApiError';
    Object.setPrototypeOf(this, ApiError.prototype);
  }

  get isValidationError(): boolean {
    return this.statusCode === 400 && !!this.problemDetails.errors;
  }

  get isNotFoundError(): boolean {
    return this.statusCode === 404;
  }

  get isUnauthorizedError(): boolean {
    return this.statusCode === 401;
  }

  get isForbiddenError(): boolean {
    return this.statusCode === 403;
  }

  get isServerError(): boolean {
    return this.statusCode >= 500;
  }
}
