/**
 * Moderation API Service (v2)
 * Endpoints for content moderation, flags, and bulk operations
 */

import { apiClient } from './client';

// ============================================================================
// Type Definitions
// ============================================================================

/**
 * Query parameters for unified moderation feed
 */
export interface UnifiedModerationFeedQuery {
  /** Filter by item type: "flag", "hidden_content", "action", or "all" */
  type?: 'flag' | 'hidden_content' | 'action' | 'all';
  /** Filter by status: "pending", "resolved", "dismissed", or "all" */
  status?: 'pending' | 'resolved' | 'dismissed' | 'all';
  /** Filter by content type: "prompt", "comment", or "all" */
  contentType?: 'prompt' | 'comment' | 'all';
  /** Start date for filtering (ISO 8601 string) */
  startDate?: string;
  /** End date for filtering (ISO 8601 string) */
  endDate?: string;
  /** Page number (1-based) */
  page?: number;
  /** Items per page (max 200) */
  pageSize?: number;
  /** Sort by: "date" or "priority" */
  sortBy?: 'date' | 'priority';
}

/**
 * Unified moderation feed response
 */
export interface UnifiedModerationFeedDto {
  /** List of moderation feed items */
  items: ModerationFeedItemDto[];
  /** Pagination information */
  pagination: PaginationDto;
  /** Summary statistics for current filters */
  summary: ModerationFeedSummaryDto;
}

/**
 * Individual item in the moderation feed
 */
export interface ModerationFeedItemDto {
  /** Item type: "flag", "hidden_content", "action" */
  type: 'flag' | 'hidden_content' | 'action';
  /** Unique identifier for the item */
  id: string;
  /** Content type: "prompt" or "comment" */
  contentType: 'prompt' | 'comment';
  /** Content ID (prompt or comment) */
  contentId?: string;
  /** Content title or preview */
  contentTitle?: string;
  /** Status: "pending", "resolved", "dismissed", "hidden", "visible" */
  status: 'pending' | 'resolved' | 'dismissed' | 'hidden' | 'visible';
  /** Reason for flag or moderation action */
  reason?: string;
  /** User who submitted flag or was affected by action */
  submittedByUserId?: string;
  /** Moderator who took action */
  moderatorId?: string;
  /** Timestamp when item was created */
  createdAt: string;
  /** Timestamp when item was last updated */
  updatedAt?: string;
  /** Priority score (higher = more urgent) */
  priority: number;
  /** Additional notes or context */
  notes?: string;
}

/**
 * Pagination information
 */
export interface PaginationDto {
  /** Current page (1-based) */
  page: number;
  /** Items per page */
  pageSize: number;
  /** Total number of items */
  totalCount: number;
  /** Total number of pages */
  totalPages: number;
  /** Whether there is a next page */
  hasNext: boolean;
  /** Whether there is a previous page */
  hasPrevious: boolean;
}

/**
 * Summary statistics for moderation feed
 */
export interface ModerationFeedSummaryDto {
  /** Total pending flags */
  pendingFlags: number;
  /** Total hidden content items */
  hiddenContent: number;
  /** Actions taken today */
  actionsToday: number;
  /** Average response time in hours */
  averageResponseTimeHours: number;
}

/**
 * Command for bulk moderation operations
 */
export interface BulkModerationCommand {
  /** List of flag IDs to moderate */
  flagIds: string[];
  /** Action to take: "resolve", "dismiss", "hide_content" */
  action: 'resolve' | 'dismiss' | 'hide_content';
  /** Reason or notes for the action */
  reason?: string;
  /** Whether to notify content owners */
  notifyOwners?: boolean;
}

/**
 * Result of bulk moderation operation
 */
export interface BulkModerationResultDto {
  /** Number of successfully processed items */
  successCount: number;
  /** Number of failed items */
  failedCount: number;
  /** List of successful flag IDs */
  successfulIds: string[];
  /** List of failed operations with reasons */
  errors: BulkModerationErrorDto[];
  /** Total time taken in milliseconds */
  processingTimeMs: number;
  /** Moderator who performed the action */
  moderatorId: string;
  /** Timestamp when operation completed */
  completedAt: string;
}

/**
 * Error details for failed bulk operation item
 */
export interface BulkModerationErrorDto {
  /** Flag ID that failed */
  flagId: string;
  /** Error message */
  error: string;
}

/**
 * Submit flag request
 */
export interface SubmitFlagRequest {
  /** Type of content being flagged */
  contentType: 'prompt' | 'comment';
  /** ID of content being flagged */
  contentId: string;
  /** Reason for flagging */
  reason: 'spam' | 'offensive' | 'inappropriate' | 'copyright' | 'other';
  /** Additional description */
  description?: string;
}

/**
 * Flag detail response
 */
export interface FlagDetailDto extends ModerationFeedItemDto {
  /** Full description provided by reporter */
  description?: string;
  /** Reporter username */
  reporterUsername?: string;
  /** Content author ID */
  contentAuthorId?: string;
  /** Content author username */
  contentAuthorUsername?: string;
  /** Full content text */
  contentText?: string;
  /** Resolution notes from moderator */
  resolutionNotes?: string;
  /** When flag was reviewed */
  reviewedAt?: string;
}

// ============================================================================
// Moderation API v2 Service
// ============================================================================

/**
 * Moderation API client (v2)
 * All endpoints require Admin or Moderator role
 */
export const moderationApiV2 = {
  // ========================================
  // Unified Feed
  // ========================================

  /**
   * Get unified moderation feed combining flags, hidden content, and recent actions
   *
   * @param query - Filter and pagination parameters
   * @returns Unified feed with items, pagination, and summary
   *
   * @example
   * ```ts
   * // Get pending flags sorted by priority
   * const feed = await moderationApiV2.getUnifiedFeed({
   *   type: 'flag',
   *   status: 'pending',
   *   sortBy: 'priority',
   *   page: 1,
   *   pageSize: 20,
   * });
   *
   * console.log(`Found ${feed.pagination.totalCount} items`);
   * console.log(`Pending flags: ${feed.summary.pendingFlags}`);
   * ```
   */
  getUnifiedFeed: async (
    query: UnifiedModerationFeedQuery = {}
  ): Promise<UnifiedModerationFeedDto> => {
    const response = await apiClient.get('/admin/moderation/feed', { params: query });
    return response.data;
  },

  // ========================================
  // Bulk Operations
  // ========================================

  /**
   * Perform bulk moderation action on multiple flags
   * Uses transaction to ensure atomicity - either all succeed or all roll back
   *
   * @param command - Bulk operation command with flag IDs and action
   * @returns Result with success/failure counts and details
   *
   * @example
   * ```ts
   * // Bulk resolve multiple flags
   * const result = await moderationApiV2.bulkModerate({
   *   flagIds: ['flag-1', 'flag-2', 'flag-3'],
   *   action: 'resolve',
   *   reason: 'Reviewed - no violation found',
   *   notifyOwners: false,
   * });
   *
   * console.log(`Success: ${result.successCount}, Failed: ${result.failedCount}`);
   * if (result.errors.length > 0) {
   *   console.log('Errors:', result.errors);
   * }
   * ```
   */
  bulkModerate: async (command: BulkModerationCommand): Promise<BulkModerationResultDto> => {
    const response = await apiClient.post('/admin/moderation/bulk', command);
    return response.data;
  },

  // ========================================
  // Flag Management
  // ========================================

  /**
   * Submit a flag for content (prompt or comment)
   *
   * @param request - Flag submission with content type, ID, reason, and description
   * @returns Created flag details
   *
   * @example
   * ```ts
   * // Flag a prompt for spam
   * const flag = await moderationApiV2.submitFlag({
   *   contentType: 'prompt',
   *   contentId: 'prompt-123',
   *   reason: 'spam',
   *   description: 'This prompt contains promotional links',
   * });
   *
   * console.log(`Flag created with ID: ${flag.id}`);
   * ```
   */
  submitFlag: async (request: SubmitFlagRequest): Promise<FlagDetailDto> => {
    // Use the correct endpoint based on content type
    const endpoint =
      request.contentType === 'prompt'
        ? `/flags/prompts/${request.contentId}`
        : `/flags/comments/${request.contentId}`;

    // Map to the backend expected format
    const payload = {
      targetId: request.contentId,
      reason: request.reason,
      details: request.description,
    };

    const response = await apiClient.post(endpoint, payload);
    return response.data;
  },

  /**
   * Get detailed information about a specific flag
   *
   * @param flagId - ID of the flag to retrieve
   * @returns Complete flag details with content and reporter info
   *
   * @example
   * ```ts
   * const flag = await moderationApiV2.getFlagDetails('flag-123');
   * console.log(`Status: ${flag.status}`);
   * console.log(`Reporter: ${flag.reporterUsername}`);
   * console.log(`Content: ${flag.contentText}`);
   * ```
   */
  getFlagDetails: async (flagId: string): Promise<FlagDetailDto> => {
    const response = await apiClient.get(`/admin/moderation/flags/${flagId}`);
    return response.data;
  },

  /**
   * Resolve a flag (mark as reviewed and approved)
   *
   * @param flagId - ID of the flag to resolve
   * @param notes - Optional resolution notes
   * @returns Updated flag details
   *
   * @example
   * ```ts
   * await moderationApiV2.resolveFlag('flag-123', 'Reviewed - no violation');
   * ```
   */
  resolveFlag: async (flagId: string, notes?: string): Promise<FlagDetailDto> => {
    const response = await apiClient.post(`/admin/moderation/flags/${flagId}/resolve`, { notes });
    return response.data;
  },

  /**
   * Dismiss a flag (mark as invalid or not actionable)
   *
   * @param flagId - ID of the flag to dismiss
   * @param notes - Optional dismissal notes
   * @returns Updated flag details
   *
   * @example
   * ```ts
   * await moderationApiV2.dismissFlag('flag-123', 'False report - no violation found');
   * ```
   */
  dismissFlag: async (flagId: string, notes?: string): Promise<FlagDetailDto> => {
    const response = await apiClient.post(`/admin/moderation/flags/${flagId}/dismiss`, { notes });
    return response.data;
  },

  /**
   * Hide content associated with a flag
   *
   * @param flagId - ID of the flag
   * @param reason - Reason for hiding content
   * @returns Updated flag details
   *
   * @example
   * ```ts
   * await moderationApiV2.hideContent('flag-123', 'Contains offensive language');
   * ```
   */
  hideContent: async (flagId: string, reason: string): Promise<FlagDetailDto> => {
    const response = await apiClient.post(`/admin/moderation/flags/${flagId}/hide`, { reason });
    return response.data;
  },
};
