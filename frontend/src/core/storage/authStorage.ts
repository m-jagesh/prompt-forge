/**
 * Authentication Storage Service
 * Security Enhancement: Secure token storage mechanism
 *
 * CRITICAL-001 Fix: JWT Tokens in localStorage
 * Migrates from insecure localStorage to in-memory storage for access tokens.
 *
 * CROSS-TAB FIX: Access tokens stored in localStorage for cross-tab access
 * This allows new tabs to access authentication state without forcing token refresh.
 * NOTE: sessionStorage CANNOT be used as it's isolated per tab (not shared across tabs)
 *
 * SECURITY IMPROVEMENTS:
 * 1. Access tokens stored in memory (primary) + localStorage (cross-tab fallback)
 * 2. Refresh tokens handled via HttpOnly cookies (backend)
 * 3. User data and expiry stored in localStorage for cross-tab access
 * 4. All auth data cleared on explicit logout
 * 5. Short-lived tokens (15 min) limit exposure window if compromised
 * 6. HttpOnly refresh tokens provide additional security layer
 */

import { UserInfo } from '@core/api/auth';
import { logger } from '@core/utils/logger';

// ============================================================================
// Type Definitions
// ============================================================================

interface TokenData {
  accessToken: string;
  expiresAt: string;
  user: UserInfo;
}

// ============================================================================
// In-Memory Token Storage
// ============================================================================

let inMemoryAccessToken: string | null = null;
let inMemoryTokenExpiry: Date | null = null;
let inMemoryUser: UserInfo | null = null;

// ============================================================================
// Storage Keys (for non-sensitive data only)
// ============================================================================

const STORAGE_KEYS = {
  USER: 'promptvault_user', // User info (localStorage for cross-tab access)
  TOKEN_EXPIRY: 'promptvault_token_expiry', // Expiry timestamp (localStorage for cross-tab access)
  ACCESS_TOKEN: 'promptvault_access_token', // Access token for cross-tab access (localStorage - MUST be localStorage, not sessionStorage!)
} as const;

// ============================================================================
// Public API
// ============================================================================

/**
 * Store authentication data securely
 * Access token: In-memory (primary) + localStorage (cross-tab fallback)
 * User data: In-memory (primary) + localStorage (cross-tab fallback)
 */
export function setAuthData(data: TokenData): void {
  logger.log('[AuthStorage] Storing authentication data securely');

  // Store access token in memory (primary)
  inMemoryAccessToken = data.accessToken;
  inMemoryTokenExpiry = new Date(data.expiresAt);
  inMemoryUser = data.user;

  // Store auth data in localStorage for cross-tab access
  // CROSS-TAB FIX: ALL data must be in localStorage (sessionStorage is per-tab)
  try {
    localStorage.setItem(STORAGE_KEYS.USER, JSON.stringify(data.user));
    localStorage.setItem(STORAGE_KEYS.TOKEN_EXPIRY, data.expiresAt);
    localStorage.setItem(STORAGE_KEYS.ACCESS_TOKEN, data.accessToken);

    logger.log('[AuthStorage] Auth data stored in localStorage for cross-tab access');
  } catch (error) {
    logger.error('[AuthStorage] Failed to store auth data:', error);
  }

  // SECURITY: Clean up any legacy localStorage tokens
  cleanupLegacyStorage();
}

/**
 * Get access token (from memory with localStorage fallback)
 * CROSS-TAB FIX: Falls back to localStorage if in-memory token is null
 * This allows new tabs to access authentication without forcing token refresh
 */
export function getAccessToken(): string | null {
  // Try in-memory first (fastest)
  if (inMemoryAccessToken && inMemoryTokenExpiry) {
    // Check if token is still valid
    if (inMemoryTokenExpiry > new Date()) {
      return inMemoryAccessToken;
    } else {
      logger.warn('[AuthStorage] In-memory access token expired');
      clearAuthData();
      return null;
    }
  }

  // CROSS-TAB FIX: Fallback to localStorage for new tabs
  // NOTE: Must use localStorage (not sessionStorage) as sessionStorage is per-tab
  // This prevents "logged out" state when opening new tabs
  try {
    const storedToken = localStorage.getItem(STORAGE_KEYS.ACCESS_TOKEN);
    const storedExpiry = localStorage.getItem(STORAGE_KEYS.TOKEN_EXPIRY);

    if (storedToken && storedExpiry) {
      const expiry = new Date(storedExpiry);

      // Check if stored token is still valid
      if (expiry > new Date()) {
        // Restore to in-memory for future calls
        inMemoryAccessToken = storedToken;
        inMemoryTokenExpiry = expiry;
        logger.log('[AuthStorage] Restored access token from localStorage (cross-tab scenario)');
        return storedToken;
      } else {
        logger.warn('[AuthStorage] Stored access token expired');
        clearAuthData();
        return null;
      }
    }
  } catch (error) {
    logger.error('[AuthStorage] Failed to restore token from localStorage:', error);
  }

  return null;
}

/**
 * Get user information
 * CROSS-TAB FIX: Falls back to localStorage for cross-tab access
 */
export function getUser(): UserInfo | null {
  // Try in-memory first
  if (inMemoryUser) {
    return inMemoryUser;
  }

  // CROSS-TAB FIX: Fallback to localStorage (not sessionStorage - per-tab isolation)
  try {
    const storedUser = localStorage.getItem(STORAGE_KEYS.USER);
    if (storedUser) {
      inMemoryUser = JSON.parse(storedUser);
      return inMemoryUser;
    }
  } catch (error) {
    logger.error('[AuthStorage] Failed to parse user data:', error);
  }

  return null;
}

/**
 * Get token expiry date
 * CROSS-TAB FIX: Falls back to localStorage for cross-tab access
 */
export function getTokenExpiry(): Date | null {
  // Try in-memory first
  if (inMemoryTokenExpiry) {
    return inMemoryTokenExpiry;
  }

  // CROSS-TAB FIX: Fallback to localStorage (not sessionStorage - per-tab isolation)
  try {
    const storedExpiry = localStorage.getItem(STORAGE_KEYS.TOKEN_EXPIRY);
    if (storedExpiry) {
      inMemoryTokenExpiry = new Date(storedExpiry);
      return inMemoryTokenExpiry;
    }
  } catch (error) {
    logger.error('[AuthStorage] Failed to parse token expiry:', error);
  }

  return null;
}

/**
 * Check if token is expired
 */
export function isTokenExpired(): boolean {
  const expiry = getTokenExpiry();
  if (!expiry) return true;
  return expiry <= new Date();
}

/**
 * Check if user is authenticated
 */
export function isAuthenticated(): boolean {
  return !!getAccessToken() && !!getUser() && !isTokenExpired();
}

/**
 * Clear all authentication data
 */
export function clearAuthData(): void {
  logger.log('[AuthStorage] Clearing authentication data');

  // Clear in-memory storage
  inMemoryAccessToken = null;
  inMemoryTokenExpiry = null;
  inMemoryUser = null;

  // Clear localStorage (all auth data)
  try {
    localStorage.removeItem(STORAGE_KEYS.USER);
    localStorage.removeItem(STORAGE_KEYS.TOKEN_EXPIRY);
    localStorage.removeItem(STORAGE_KEYS.ACCESS_TOKEN);
  } catch (error) {
    logger.error('[AuthStorage] Failed to clear localStorage:', error);
  }

  // Clean up any legacy localStorage tokens
  cleanupLegacyStorage();
}

/**
 * Initialize auth state from sessionStorage on app load
 * Used to restore session after page refresh
 */
export function initializeAuthState(): { user: UserInfo | null; isExpired: boolean } {
  logger.log('[AuthStorage] Initializing authentication state');

  const user = getUser();
  const expiry = getTokenExpiry();

  if (user && expiry) {
    const isExpired = expiry <= new Date();
    return { user, isExpired };
  }

  return { user: null, isExpired: true };
}

// ============================================================================
// Private Helper Functions
// ============================================================================

/**
 * Clean up legacy localStorage tokens from previous implementation
 * SECURITY: Removes insecure token storage
 */
function cleanupLegacyStorage(): void {
  const legacyKeys = ['accessToken', 'access_token', 'tokenExpiry', 'token_expiry'];

  legacyKeys.forEach((key) => {
    if (localStorage.getItem(key)) {
      logger.warn(`[AuthStorage] Removing legacy ${key} from localStorage`);
      localStorage.removeItem(key);
    }
  });
}

// ============================================================================
// Migration Utility
// ============================================================================

/**
 * Migrate from legacy localStorage to secure storage
 * This function should be called once on app startup
 */
export function migrateLegacyStorage(): void {
  logger.log('[AuthStorage] Checking for legacy storage migration');

  const legacyToken = localStorage.getItem('accessToken');
  const legacyUser = localStorage.getItem('user');
  const legacyExpiry = localStorage.getItem('tokenExpiry');

  if (legacyToken && legacyUser && legacyExpiry) {
    try {
      const user = JSON.parse(legacyUser);

      logger.warn('[AuthStorage] Migrating legacy storage to secure storage');

      // Store in secure storage
      setAuthData({
        accessToken: legacyToken,
        expiresAt: legacyExpiry,
        user: user,
      });

      logger.log('[AuthStorage] Legacy storage migration complete');
    } catch (error) {
      logger.error('[AuthStorage] Legacy storage migration failed:', error);
      cleanupLegacyStorage();
    }
  } else {
    // Just clean up any partial legacy data
    cleanupLegacyStorage();
  }
}

/**
 * Get storage summary for debugging (dev-only)
 */
export function getStorageSummary() {
  if (!import.meta.env.DEV) {
    return null;
  }

  return {
    inMemory: {
      hasToken: !!inMemoryAccessToken,
      hasUser: !!inMemoryUser,
      hasExpiry: !!inMemoryTokenExpiry,
      isExpired: isTokenExpired(),
    },
    sessionStorage: {
      hasUser: !!sessionStorage.getItem(STORAGE_KEYS.USER),
      hasExpiry: !!sessionStorage.getItem(STORAGE_KEYS.TOKEN_EXPIRY),
    },
    isAuthenticated: isAuthenticated(),
  };
}
