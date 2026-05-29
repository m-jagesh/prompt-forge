import { apiClient } from './client';

export interface RegisterRequest {
  email: string;
  password: string;
  confirmPassword: string;
  displayName?: string;
}

export interface RegisterResponse {
  userId: string;
  email: string;
  verificationEmailSent: boolean;
  message: string;
}

export interface VerifyEmailRequest {
  userId: string;
  token: string;
}

export interface ResendVerificationRequest {
  email: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface UserInfo {
  id: string;
  email: string;
  displayName: string;
  roles: string[];
  avatarUrl?: string | null; // FEATURE_026: Avatar URL
}

export interface LoginResponse {
  accessToken: string;
  expiresAt: string;
  tokenType: string;
  user: UserInfo;
}

export interface RefreshResponse {
  accessToken: string;
  expiresAt: string;
  tokenType: string;
  user: UserInfo;
}

/**
 * Register a new user account
 */
export async function register(data: RegisterRequest): Promise<RegisterResponse> {
  const res = await apiClient.post('/auth/register', data);
  return res.data;
}

/**
 * Verify email address with token
 */
export async function verifyEmail(
  data: VerifyEmailRequest
): Promise<{ message: string; verified: boolean }> {
  const res = await apiClient.post('/auth/verify-email', data);
  return res.data;
}

/**
 * Resend verification email
 */
export async function resendVerification(
  data: ResendVerificationRequest
): Promise<{ message: string }> {
  const res = await apiClient.post('/auth/resend-verification', data);
  return res.data;
}

/**
 * Login with email and password
 */
export async function login(data: LoginRequest): Promise<LoginResponse> {
  const res = await apiClient.post('/auth/login', data);
  return res.data;
}

/**
 * Refresh access token using refresh token (from cookie)
 */
export async function refreshToken(): Promise<RefreshResponse> {
  const res = await apiClient.post('/auth/refresh');
  return res.data;
}

/**
 * Logout and revoke refresh token
 */
export async function logout(): Promise<void> {
  await apiClient.post('/auth/logout');
}
