import { apiClient } from './client';

// ============================================================================
// TypeScript Interfaces (matching backend DTOs)
// ============================================================================

/**
 * Email history record from backend
 */
export interface EmailHistoryResponse {
  id: string;
  userId: string | null;
  recipientEmail: string;
  subject: string;
  emailType: string;
  status: string;
  priority: string;
  attempts: number;
  errorMessage: string | null;
  queuedAt: string;
  sentAt: string | null;
  nextRetryAt: string | null;
}

/**
 * Paginated email history list response
 */
export interface EmailHistoryListResponse {
  items: EmailHistoryResponse[];
  totalCount: number;
  skip: number;
  take: number;
}

/**
 * Email delivery statistics
 */
export interface EmailStatsResponse {
  totalQueued: number;
  totalSent: number;
  totalFailed: number;
  totalPending: number;
  successRate: number;
  failureRate: number;
  countsByType: Record<string, number>;
  countsByStatus: Record<string, number>;
  averageAttempts: number;
  fromDate: string | null;
  toDate: string | null;
}

/**
 * Email queue status information
 */
export interface EmailQueueStatusResponse {
  pendingCount: number;
  processingCount: number;
  retryCount: number;
  oldestPendingAt: string | null;
  lastSentAt: string | null;
  processorRunning: boolean;
  lastProcessorRunAt: string | null;
  countsByPriority: Record<string, number>;
  countsByType: Record<string, number>;
}

/**
 * Filter parameters for email history query
 */
export interface EmailHistoryFilters {
  status?: string;
  emailType?: string;
  userId?: string;
  fromDate?: string;
  toDate?: string;
  skip?: number;
  take?: number;
}

// ============================================================================
// Admin Emails API Client
// ============================================================================

/**
 * Get paginated email history with optional filtering
 *
 * @param filters - Filter parameters (status, emailType, userId, dates, pagination)
 * @returns Paginated list of email history records
 */
export async function getEmailHistory(
  filters: EmailHistoryFilters = {}
): Promise<EmailHistoryListResponse> {
  const params = {
    status: filters.status,
    emailType: filters.emailType,
    userId: filters.userId,
    fromDate: filters.fromDate,
    toDate: filters.toDate,
    skip: filters.skip ?? 0,
    take: filters.take ?? 50,
  };

  // Remove undefined values
  Object.keys(params).forEach(
    (key) =>
      params[key as keyof typeof params] === undefined && delete params[key as keyof typeof params]
  );

  const response = await apiClient.get<EmailHistoryListResponse>('/admin/emails/history', {
    params,
  });
  return response.data;
}

/**
 * Get email delivery statistics for a date range
 *
 * @param fromDate - Start of date range (ISO 8601 format, optional)
 * @param toDate - End of date range (ISO 8601 format, optional)
 * @returns Email statistics with success/failure rates
 */
export async function getEmailStats(
  fromDate?: string,
  toDate?: string
): Promise<EmailStatsResponse> {
  const params: { fromDate?: string; toDate?: string } = {};

  if (fromDate) params.fromDate = fromDate;
  if (toDate) params.toDate = toDate;

  const response = await apiClient.get<EmailStatsResponse>('/admin/emails/stats', { params });
  return response.data;
}

/**
 * Get current email queue status
 *
 * @returns Real-time queue status information
 */
export async function getQueueStatus(): Promise<EmailQueueStatusResponse> {
  const response = await apiClient.get<EmailQueueStatusResponse>('/admin/emails/queue');
  return response.data;
}
