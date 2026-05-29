/**
 * Session management utility for anonymous user tracking
 *
 * SECURITY ENHANCEMENT (MEDIUM-004): Uses sessionStorage instead of localStorage
 * - Session IDs are cleared when browser/tab closes
 * - Better privacy compliance (GDPR-friendly)
 * - Reduces persistent tracking concerns
 *
 * Generates and manages a session ID for anonymous users
 * to enable voting, commenting, and content ownership tracking.
 */

import { logger } from '@core/utils/logger';
import type { SessionInfo } from '@shared/types';

const SESSION_ID_KEY = 'promptvault_session_id';
const SESSION_CREATED_KEY = 'promptvault_session_created';

/**
 * Get existing session ID or create a new one
 * SECURITY: Uses sessionStorage (cleared on browser close) instead of localStorage
 * @returns Session ID (UUID v4)
 */
export function getOrCreateSessionId(): string {
  try {
    // SECURITY: Use sessionStorage instead of localStorage
    let sessionId = sessionStorage.getItem(SESSION_ID_KEY);

    if (!sessionId) {
      sessionId = crypto.randomUUID();
      sessionStorage.setItem(SESSION_ID_KEY, sessionId);
      sessionStorage.setItem(SESSION_CREATED_KEY, new Date().toISOString());
      logger.log('[Session] Created new session ID:', sessionId);
    }

    return sessionId;
  } catch (error) {
    // Fallback for environments without crypto.randomUUID or sessionStorage
    logger.error('[Session] Failed to get or create session ID:', error);
    return generateFallbackSessionId();
  }
}

/**
 * Get complete session information
 * @returns Session info or null if no session exists
 */
export function getSessionInfo(): SessionInfo | null {
  try {
    const sessionId = sessionStorage.getItem(SESSION_ID_KEY);
    const createdAt = sessionStorage.getItem(SESSION_CREATED_KEY);

    if (!sessionId || !createdAt) {
      return null;
    }

    return { sessionId, createdAt };
  } catch (error) {
    logger.error('[Session] Failed to get session info:', error);
    return null;
  }
}

/**
 * Clear the current session
 */
export function clearSession(): void {
  try {
    sessionStorage.removeItem(SESSION_ID_KEY);
    sessionStorage.removeItem(SESSION_CREATED_KEY);
    logger.log('[Session] Session cleared');
  } catch (error) {
    logger.error('[Session] Failed to clear session:', error);
  }
}

/**
 * Check if a session exists
 * @returns true if session exists
 */
export function hasSession(): boolean {
  try {
    return !!sessionStorage.getItem(SESSION_ID_KEY);
  } catch (error) {
    return false;
  }
}

/**
 * Get the current session ID without creating one
 * @returns Session ID or null
 */
export function getSessionId(): string | null {
  try {
    return sessionStorage.getItem(SESSION_ID_KEY);
  } catch (error) {
    return null;
  }
}

/**
 * Fallback session ID generator for environments without crypto.randomUUID
 * @returns Pseudo-random UUID v4
 */
function generateFallbackSessionId(): string {
  return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
    const r = (Math.random() * 16) | 0;
    const v = c === 'x' ? r : (r & 0x3) | 0x8;
    return v.toString(16);
  });
}

/**
 * Check if the current session can edit content created by the given session
 * @param contentSessionId - Session ID that created the content
 * @returns true if the current session can edit
 */
export function canEditContent(contentSessionId?: string): boolean {
  if (!contentSessionId) return false;
  const currentSessionId = getSessionId();
  return currentSessionId === contentSessionId;
}
