import { apiClient } from './client';

// ============= TYPES =============

export interface IpBlock {
  id: number;
  ipAddress: string;
  reason: string;
  isActive: boolean;
  blockType: string;
  createdAt: string;
  expiresAt?: string;
  createdBy?: string;
  createdByName?: string;
  lastTriggeredAt?: string;
  triggerCount: number;
}

export interface IpBlocksResponse {
  blocks: IpBlock[];
  totalCount: number;
  activeCount: number;
}

export interface CreateIpBlockRequest {
  ipAddress: string;
  reason: string;
  expiresAt?: string;
}

export interface UpdateIpBlockRequest {
  isActive: boolean;
  reason?: string;
  expiresAt?: string;
}

export interface SecurityAlert {
  id: number;
  alertType: string;
  severity: string;
  message: string;
  ipAddress?: string;
  userId?: string;
  userEmail?: string;
  userAgent?: string;
  requestPath?: string;
  metadata?: string;
  createdAt: string;
  isReviewed: boolean;
  reviewedBy?: string;
  reviewedByName?: string;
  reviewedAt?: string;
  reviewNotes?: string;
}

export interface SecurityAlertsResponse {
  alerts: SecurityAlert[];
  totalCount: number;
  unreviewedCount: number;
  criticalCount: number;
}

export interface ReviewSecurityAlertRequest {
  reviewNotes: string;
}

export interface FailedLoginByIp {
  ipAddress: string;
  failedAttempts: number;
  lastAttempt: string;
}

export interface FailedLoginByUser {
  userId: string;
  email: string;
  failedAttempts: number;
  lastAttempt: string;
}

export interface FailedLoginStatsResponse {
  totalFailedLogins: number;
  uniqueIpAddresses: number;
  uniqueUsers: number;
  topFailedIps: FailedLoginByIp[];
  topFailedUsers: FailedLoginByUser[];
}

export interface SecurityStats {
  [key: string]: number;
}

// ============= IP BLOCKING =============

export const getIpBlocks = async (activeOnly?: boolean): Promise<IpBlocksResponse> => {
  const params = new URLSearchParams();
  if (activeOnly !== undefined) {
    params.append('activeOnly', activeOnly.toString());
  }

  const query = params.toString() ? `?${params.toString()}` : '';
  const response = await apiClient.get<IpBlocksResponse>(
    `/api/v2/admin/security/ip-blocks${query}`
  );
  return response.data;
};

export const getIpBlock = async (id: number): Promise<IpBlock> => {
  const response = await apiClient.get<IpBlock>(`/api/v2/admin/security/ip-blocks/${id}`);
  return response.data;
};

export const createIpBlock = async (request: CreateIpBlockRequest): Promise<IpBlock> => {
  const response = await apiClient.post<IpBlock>('/admin/security/ip-blocks', request);
  return response.data;
};

export const updateIpBlock = async (id: number, request: UpdateIpBlockRequest): Promise<void> => {
  await apiClient.put(`/api/v2/admin/security/ip-blocks/${id}`, request);
};

export const deleteIpBlock = async (id: number): Promise<void> => {
  await apiClient.delete(`/api/v2/admin/security/ip-blocks/${id}`);
};

export const checkIpBlock = async (
  ipAddress: string
): Promise<{ ipAddress: string; isBlocked: boolean }> => {
  const response = await apiClient.get<{ ipAddress: string; isBlocked: boolean }>(
    `/api/v2/admin/security/ip-blocks/check/${encodeURIComponent(ipAddress)}`
  );
  return response.data;
};

// ============= SECURITY ALERTS =============

export const getSecurityAlerts = async (params?: {
  alertType?: string;
  severity?: string;
  isReviewed?: boolean;
  limit?: number;
}): Promise<SecurityAlertsResponse> => {
  const queryParams = new URLSearchParams();
  if (params?.alertType) queryParams.append('alertType', params.alertType);
  if (params?.severity) queryParams.append('severity', params.severity);
  if (params?.isReviewed !== undefined)
    queryParams.append('isReviewed', params.isReviewed.toString());
  if (params?.limit) queryParams.append('limit', params.limit.toString());

  const query = queryParams.toString() ? `?${queryParams.toString()}` : '';
  const response = await apiClient.get<SecurityAlertsResponse>(
    `/api/v2/admin/security/alerts${query}`
  );
  return response.data;
};

export const getSecurityAlert = async (id: number): Promise<SecurityAlert> => {
  const response = await apiClient.get<SecurityAlert>(`/api/v2/admin/security/alerts/${id}`);
  return response.data;
};

export const reviewSecurityAlert = async (
  id: number,
  request: ReviewSecurityAlertRequest
): Promise<void> => {
  await apiClient.put(`/api/v2/admin/security/alerts/${id}/review`, request);
};

// ============= STATISTICS =============

export const getSecurityStats = async (): Promise<SecurityStats> => {
  const response = await apiClient.get<SecurityStats>('/admin/security/stats');
  return response.data;
};

export const getFailedLoginStats = async (
  hours: number = 24
): Promise<FailedLoginStatsResponse> => {
  const response = await apiClient.get<FailedLoginStatsResponse>(
    `/api/v2/admin/security/failed-logins?hours=${hours}`
  );
  return response.data;
};
