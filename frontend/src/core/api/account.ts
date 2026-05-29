import { apiClient } from './client';

/**
 * Account Deletion API
 * FEATURE_026: Account deletion workflow
 */

// ============================================================================
// Types
// ============================================================================

export interface DeleteAccountRequest {
  password: string;
  reason?: string;
}

export interface AccountDeletionStatus {
  isDeleted: boolean;
  deletedAt?: string;
  daysRemaining?: number;
  message?: string;
}

// ============================================================================
// API Functions
// ============================================================================

/**
 * Delete user account (soft delete with 30-day grace period)
 */
export async function deleteAccount(request: DeleteAccountRequest): Promise<AccountDeletionStatus> {
  const response = await apiClient.post<AccountDeletionStatus>('/account/delete', request);
  return response.data;
}

/**
 * Restore a deleted account (within 30-day grace period)
 */
export async function restoreAccount(): Promise<void> {
  await apiClient.post('/account/restore');
}

/**
 * Get account deletion status
 */
export async function getAccountDeletionStatus(): Promise<AccountDeletionStatus> {
  const response = await apiClient.get<AccountDeletionStatus>('/account/deletion-status');
  return response.data;
}
