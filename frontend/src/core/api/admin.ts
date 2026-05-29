import { apiClient } from './client';

// Types (will be replaced by generated types in T018)
export interface RoleAssignmentRequest {
  roleName: string;
}

export interface RoleAssignmentResponse {
  success: boolean;
  userId: string;
  roleName: string;
  assignedBy: string;
  assignedAt: string;
  errorMessage?: string;
}

export interface RoleRemovalResponse {
  success: boolean;
  userId: string;
  roleName: string;
  removedBy: string;
  removedAt: string;
  errorMessage?: string;
}

export interface UserRoleResponse {
  id: string;
  email: string;
  userName: string;
  username?: string; // Fallback for casing
  roles: string[];
  emailConfirmed: boolean;
  emailVerifiedAt?: string;
  lastLoginAt?: string;
  registeredAt?: string;
  lastActiveAt?: string;
  isSuspended?: boolean;
  suspendedUntil?: string;
  suspensionReason?: string;
  stats?: {
    prompts: number;
    comments: number;
    votes: number;
  };
}

export interface HidePromptRequest {
  reason: string;
}

export interface ModerationActionResponse {
  success: boolean;
  promptId: string;
  action: string;
  moderatorId: string;
  timestamp: string;
  reason?: string;
}

export interface BulkPromptOperationResponse {
  successCount: number;
  failedCount: number;
  totalRequested: number;
  successfulIds: string[];
  errors: BulkOperationError[];
  processingTimeMs: number;
  moderatorId: string;
  action: string;
  completedAt: string;
}

export interface BulkOperationError {
  promptId: string;
  error: string;
}

export interface ModerationQueueItemResponse {
  promptId: string;
  title: string;
  contentPreview: string;
  status: string;
  flagCount: number;
  authorName?: string;
  upvotes: number;
  downvotes: number;
  viewCount: number;
  createdAt: string;
  updatedAt?: string;
  hideReason?: string;
  hiddenBy?: string;
  hiddenAt?: string;
}

export interface AdminDashboardStatsResponse {
  totalUsers: number;
  activeUsers: number;
  suspendedUsers: number;
  totalPrompts: number;
  publicPrompts: number;
  hiddenPrompts: number;
  totalComments: number;
  pendingFlags: number;
  resolvedFlags: number;
  totalFlags: number;
  newUsersToday: number;
  newPromptsToday: number;
}

/**
 * Admin API client for role management and moderation operations.
 * Requires authentication with Admin or Moderator role.
 */
export const adminApi = {
  /**
   * Assign a role to a user
   */
  assignRole: async (
    userId: string,
    request: RoleAssignmentRequest
  ): Promise<RoleAssignmentResponse> => {
    const response = await apiClient.post(`/admin/users/${userId}/roles`, request);
    return response.data;
  },

  /**
   * Remove a role from a user
   */
  removeRole: async (userId: string, roleName: string): Promise<RoleRemovalResponse> => {
    const response = await apiClient.delete(`/admin/users/${userId}/roles/${roleName}`);
    return response.data;
  },

  /**
   * Get roles for a specific user
   */
  getUserRoles: async (userId: string): Promise<string[]> => {
    const response = await apiClient.get(`/admin/users/${userId}/roles`);
    return response.data;
  },

  /**
   * Get all users with a specific role
   */
  getUsersInRole: async (roleName: string): Promise<UserRoleResponse[]> => {
    const response = await apiClient.get(`/admin/roles/${roleName}/users`);
    return response.data;
  },

  /**
   * Get all users (for user management)
   */
  getAllUsers: async (): Promise<UserRoleResponse[]> => {
    const response = await apiClient.get('/admin/users');
    // Backend returns PaginatedUsersDto with Users array
    return response.data.users || response.data.Users || [];
  },

  /**
   * Get moderation queue with optional filters
   */
  getModerationQueue: async (params?: {
    status?: string;
    search?: string;
    page?: number;
    pageSize?: number;
  }): Promise<ModerationQueueItemResponse[]> => {
    const response = await apiClient.get('/admin/moderation/queue', { params });
    return response.data;
  },

  /**
   * Hide a prompt with a reason
   */
  hidePrompt: async (
    promptId: string,
    request: HidePromptRequest
  ): Promise<ModerationActionResponse> => {
    const response = await apiClient.post(`/admin/prompts/${promptId}/hide`, request);
    return response.data;
  },

  /**
   * Unhide a prompt
   */
  unhidePrompt: async (promptId: string): Promise<ModerationActionResponse> => {
    const response = await apiClient.post(`/admin/prompts/${promptId}/unhide`);
    return response.data;
  },

  /**
   * Bulk hide multiple prompts
   */
  bulkHidePrompts: async (
    promptIds: string[],
    reason: string
  ): Promise<BulkPromptOperationResponse> => {
    const response = await apiClient.post('/admin/prompts/bulk-hide', {
      promptIds,
      reason,
    });
    return response.data;
  },

  /**
   * Bulk unhide multiple prompts
   */
  bulkUnhidePrompts: async (promptIds: string[]): Promise<BulkPromptOperationResponse> => {
    const response = await apiClient.post('/admin/prompts/bulk-unhide', {
      promptIds,
    });
    return response.data;
  },

  /**
   * Get admin dashboard statistics
   */
  getDashboardStats: async (): Promise<AdminDashboardStatsResponse> => {
    const response = await apiClient.get('/admin/analytics/dashboard');
    return response.data;
  },
};
