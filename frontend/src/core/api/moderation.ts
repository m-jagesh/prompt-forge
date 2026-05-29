/**
 * Moderation API service
 * Handles content flagging and moderation operations
 */
import { apiClient, buildQueryString } from './client';
import type {
  FlagResponse,
  FlagSubmissionRequest,
  HideContentRequest,
  ModerationQueueResponse,
  ReviewFlagRequest,
  UnhideContentRequest,
} from './types.generated';

export interface ModerationQueueParams {
  status?: 'pending' | 'resolved' | 'dismissed' | 'content_deleted';
  reason?: string;
  contentType?: 'prompt' | 'comment';
  cursor?: string;
  limit?: number;
}

export interface ModerationAnalyticsParams {
  startDate?: string; // ISO date string
  endDate?: string; // ISO date string
}

// TODO: Move to types.generated.ts when C# types are regenerated
export interface ModerationAnalyticsResponse {
  startDate: string;
  endDate: string;
  totalFlags: number;
  pendingFlags: number;
  resolvedFlags: number;
  dismissedFlags: number;
  flagsByReason: FlagReasonCount[];
  dailyFlagCounts: DailyFlagCount[];
  averageResolutionTimeHours: number | null;
  moderatorActivities: ModeratorActivity[];
  resolutionRatePercentage: number;
}

export interface FlagReasonCount {
  reason: string;
  count: number;
  percentage: number;
}

export interface DailyFlagCount {
  date: string;
  count: number;
}

export interface ModeratorActivity {
  moderatorUserId: string;
  moderatorName: string;
  totalReviewed: number;
  resolved: number;
  dismissed: number;
  averageReviewTimeHours: number | null;
}

// ============================================================================
// Moderation API
// ============================================================================

export const moderationApi = {
  /**
   * Flag a prompt for moderation review
   */
  async flagPrompt(promptId: string, data: FlagSubmissionRequest): Promise<FlagResponse> {
    const response = await apiClient.post<FlagResponse>(`/flags/prompts/${promptId}`, data);
    return response.data;
  },

  /**
   * Flag a comment for moderation review
   */
  async flagComment(commentId: string, data: FlagSubmissionRequest): Promise<FlagResponse> {
    const response = await apiClient.post<FlagResponse>(`/flags/comments/${commentId}`, data);
    return response.data;
  },

  /**
   * Get a specific flag by ID
   */
  async getFlag(flagId: string): Promise<FlagResponse> {
    const response = await apiClient.get<FlagResponse>(`/flags/${flagId}`);
    return response.data;
  },

  /**
   * Get moderation queue with filters (Admin/Moderator only)
   */
  async getQueue(params: ModerationQueueParams = {}): Promise<ModerationQueueResponse> {
    const queryString = buildQueryString({
      status: params.status || 'pending',
      reason: params.reason,
      contentType: params.contentType,
      cursor: params.cursor,
      limit: params.limit || 20,
    });

    const response = await apiClient.get<ModerationQueueResponse>(
      `/admin/moderation/queue${queryString}`
    );
    return response.data;
  },

  /**
   * Review a flag (Admin/Moderator only)
   */
  async reviewFlag(
    flagId: string,
    newStatus: 'resolved' | 'dismissed' | 'content_deleted',
    data: ReviewFlagRequest
  ): Promise<FlagResponse> {
    const queryString = buildQueryString({ newStatus });
    const response = await apiClient.put<FlagResponse>(
      `/admin/moderation/flags/${flagId}/review${queryString}`,
      data
    );
    return response.data;
  },

  /**
   * Hide a prompt (Admin/Moderator only)
   */
  async hidePrompt(promptId: string, data: HideContentRequest): Promise<void> {
    await apiClient.post(`/admin/moderation/prompts/${promptId}/hide`, data);
  },

  /**
   * Unhide a prompt (Admin/Moderator only)
   */
  async unhidePrompt(promptId: string, data: UnhideContentRequest): Promise<void> {
    await apiClient.post(`/admin/moderation/prompts/${promptId}/unhide`, data);
  },

  /**
   * Hide a comment (Admin/Moderator only)
   */
  async hideComment(commentId: string, data: HideContentRequest): Promise<void> {
    await apiClient.post(`/admin/moderation/comments/${commentId}/hide`, data);
  },

  /**
   * Unhide a comment (Admin/Moderator only)
   */
  async unhideComment(commentId: string, data: UnhideContentRequest): Promise<void> {
    await apiClient.post(`/admin/moderation/comments/${commentId}/unhide`, data);
  },

  /**
   * Get moderation analytics (Admin/Moderator only)
   */
  async getAnalytics(params: ModerationAnalyticsParams = {}): Promise<ModerationAnalyticsResponse> {
    const queryString = buildQueryString({
      startDate: params.startDate,
      endDate: params.endDate,
    });

    const response = await apiClient.get<ModerationAnalyticsResponse>(
      `/admin/moderation/analytics${queryString}`
    );
    return response.data;
  },
};
