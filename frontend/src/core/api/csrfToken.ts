/**
 * CSRF Token Management
 * FEATURE_027: Security Enhancements - CSRF Protection
 *
 * Fetches and stores CSRF token from backend
 * Automatically refreshes token when needed
 */

import { logger } from '@core/utils/logger';

let csrfToken: string | null = null;
let tokenExpiry: Date | null = null;
let fetchPromise: Promise<string> | null = null;

/**
 * Get CSRF token (fetches if not cached or expired)
 */
export async function getCsrfToken(): Promise<string> {
  // Return cached token if still valid
  if (csrfToken && tokenExpiry && tokenExpiry > new Date()) {
    return csrfToken;
  }

  // If already fetching, return existing promise
  if (fetchPromise) {
    return fetchPromise;
  }

  // Fetch new token
  fetchPromise = fetchCsrfToken();

  try {
    const token = await fetchPromise;
    return token;
  } finally {
    fetchPromise = null;
  }
}

/**
 * Fetch CSRF token from backend
 */
async function fetchCsrfToken(): Promise<string> {
  try {
    const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5118/api/v2';

    const response = await fetch(`${API_BASE_URL}/admin/security/csrf-token`, {
      method: 'GET',
      credentials: 'include', // Include cookies
    });

    if (!response.ok) {
      throw new Error(`Failed to fetch CSRF token: ${response.status}`);
    }

    const data = await response.json();

    // Store token and expiry (1 hour from now)
    csrfToken = data.token;
    tokenExpiry = new Date(Date.now() + 60 * 60 * 1000); // 1 hour

    logger.log('[CSRF] Token fetched successfully');

    return csrfToken;
  } catch (error) {
    logger.error('[CSRF] Failed to fetch token:', error);
    throw error;
  }
}

/**
 * Clear cached CSRF token (e.g., on logout)
 */
export function clearCsrfToken() {
  csrfToken = null;
  tokenExpiry = null;
  fetchPromise = null;
  logger.log('[CSRF] Token cleared');
}

/**
 * Check if CSRF token is available
 */
export function hasCsrfToken(): boolean {
  return csrfToken !== null && tokenExpiry !== null && tokenExpiry > new Date();
}
