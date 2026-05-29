/**
 * Conditional Logger Utility
 * Security Enhancement: Prevents sensitive data exposure in production
 *
 * This logger only outputs to console in development mode.
 * In production, logging is suppressed to prevent sensitive data leakage.
 */

const isDev = import.meta.env.DEV;

/**
 * Logger interface matching console API
 */
export const logger = {
  /**
   * Log general information (dev-only)
   */
  log: (...args: any[]) => {
    if (isDev) {
      console.log(...args);
    }
  },

  /**
   * Log errors (dev-only for sensitive errors, always for critical)
   */
  error: (...args: any[]) => {
    if (isDev) {
      console.error(...args);
    } else {
      // In production, only log non-sensitive error messages
      // Consider sending to error tracking service (e.g., Sentry)
      const sanitizedArgs = args.map((arg) => {
        if (typeof arg === 'string') {
          return arg;
        }
        // Don't log full objects/errors in production
        return '[Error details suppressed in production]';
      });
      console.error(...sanitizedArgs);
    }
  },

  /**
   * Log warnings (dev-only)
   */
  warn: (...args: any[]) => {
    if (isDev) {
      console.warn(...args);
    }
  },

  /**
   * Log debug information (dev-only)
   */
  debug: (...args: any[]) => {
    if (isDev) {
      console.debug(...args);
    }
  },

  /**
   * Log information (dev-only)
   */
  info: (...args: any[]) => {
    if (isDev) {
      console.info(...args);
    }
  },

  /**
   * Group logs (dev-only)
   */
  group: (...args: any[]) => {
    if (isDev) {
      console.group(...args);
    }
  },

  /**
   * End log group (dev-only)
   */
  groupEnd: () => {
    if (isDev) {
      console.groupEnd();
    }
  },

  /**
   * Log table (dev-only)
   */
  table: (data: any) => {
    if (isDev) {
      console.table(data);
    }
  },
};

/**
 * Production-safe error logging
 * Sanitizes error objects before logging
 */
export function logProductionError(message: string, error?: unknown) {
  if (isDev) {
    console.error(message, error);
  } else {
    // In production, log only the message
    console.error(message);
    // TODO: Send to error tracking service (Sentry, LogRocket, etc.)
  }
}

/**
 * Check if in development mode
 */
export const isDevMode = isDev;
