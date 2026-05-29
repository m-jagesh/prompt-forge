/**
 * HTML Sanitization Utility
 * FEATURE_027: Security Enhancements - XSS Prevention (Client-Side)
 *
 * Provides client-side HTML sanitization using DOMPurify to prevent XSS attacks.
 * This is a defense-in-depth measure complementing server-side sanitization.
 */

import DOMPurify from 'dompurify';

// ============================================================================
// Configuration
// ============================================================================

/**
 * Safe tags allowed in user-generated content
 * These match the backend XssProtectionService configuration
 */
const ALLOWED_TAGS = [
  // Text formatting
  'p',
  'br',
  'strong',
  'b',
  'em',
  'i',
  'u',

  // Lists
  'ul',
  'ol',
  'li',

  // Code
  'code',
  'pre',
  'blockquote',

  // Headings
  'h1',
  'h2',
  'h3',
  'h4',
  'h5',
  'h6',

  // Links
  'a',

  // Structure
  'span',
  'div',
];

/**
 * Safe attributes allowed on elements
 */
const ALLOWED_ATTR = [
  'href', // For links
  'title', // For tooltips
  'alt', // For images (if we add them later)
  'class', // For styling
];

/**
 * Safe URL schemes for links
 */
const ALLOWED_URI_REGEXP = /^(?:https?|mailto):/i;

// ============================================================================
// Sanitization Functions
// ============================================================================

/**
 * Sanitize HTML content for safe display
 *
 * @param dirty - Untrusted HTML string from user input or API
 * @param options - Optional DOMPurify configuration overrides
 * @returns Sanitized HTML safe for rendering
 *
 * @example
 * const userInput = '<script>alert("XSS")</script><p>Hello</p>';
 * const safe = sanitizeHtml(userInput);
 * // Result: '<p>Hello</p>'
 */
export function sanitizeHtml(dirty: string | null | undefined, options?: DOMPurify.Config): string {
  if (!dirty) {
    return '';
  }

  const config: DOMPurify.Config = {
    ALLOWED_TAGS,
    ALLOWED_ATTR,
    ALLOWED_URI_REGEXP,
    KEEP_CONTENT: true, // Keep text content even if tags are removed
    RETURN_TRUSTED_TYPE: false,
    ...options,
  };

  return DOMPurify.sanitize(dirty, config);
}

/**
 * Sanitize plain text by stripping ALL HTML tags
 * Use this for contexts where no HTML is allowed (e.g., titles, names)
 *
 * @param text - Text that might contain HTML
 * @returns Plain text with all HTML removed
 *
 * @example
 * const input = '<b>Bold</b> text';
 * const plain = sanitizePlainText(input);
 * // Result: 'Bold text'
 */
export function sanitizePlainText(text: string | null | undefined): string {
  if (!text) {
    return '';
  }

  return DOMPurify.sanitize(text, {
    ALLOWED_TAGS: [],
    KEEP_CONTENT: true,
  });
}

/**
 * Sanitize HTML for use in attributes (e.g., title, alt)
 * Strips all HTML and limits length
 *
 * @param text - Text for attribute
 * @param maxLength - Maximum length (default: 200)
 * @returns Sanitized text safe for attributes
 */
export function sanitizeAttribute(
  text: string | null | undefined,
  maxLength: number = 200
): string {
  const sanitized = sanitizePlainText(text);
  return sanitized.length > maxLength ? sanitized.substring(0, maxLength) + '...' : sanitized;
}

/**
 * Sanitize markdown-like content
 * Allows basic formatting but blocks scripts and dangerous elements
 *
 * @param markdown - Markdown or rich text content
 * @returns Sanitized HTML
 */
export function sanitizeMarkdown(markdown: string | null | undefined): string {
  if (!markdown) {
    return '';
  }

  // Allow additional markdown-friendly tags
  return DOMPurify.sanitize(markdown, {
    ALLOWED_TAGS: [...ALLOWED_TAGS, 'hr', 'table', 'thead', 'tbody', 'tr', 'th', 'td'],
    ALLOWED_ATTR: [...ALLOWED_ATTR, 'colspan', 'rowspan'],
    ALLOWED_URI_REGEXP,
    KEEP_CONTENT: true,
  });
}

/**
 * Check if content contains potentially dangerous HTML
 * Useful for warning users before they submit content
 *
 * @param content - HTML content to check
 * @returns True if dangerous content detected
 */
export function containsDangerousHtml(content: string | null | undefined): boolean {
  if (!content) {
    return false;
  }

  const sanitized = sanitizeHtml(content);

  // If sanitization significantly changed the content, it likely contained dangerous HTML
  const lengthDiff = content.length - sanitized.length;
  const significantChange = lengthDiff > content.length * 0.1; // 10% or more removed

  return significantChange;
}

/**
 * Get list of removed tags during sanitization
 * Useful for debugging or showing users what was removed
 *
 * @param content - HTML content
 * @returns Array of removed tag names
 */
export function getRemovedTags(content: string | null | undefined): string[] {
  if (!content) {
    return [];
  }

  const removedTags: string[] = [];

  DOMPurify.addHook('uponSanitizeElement', (node, data) => {
    if (data.allowedTags[data.tagName] === false) {
      removedTags.push(data.tagName);
    }
  });

  DOMPurify.sanitize(content);
  DOMPurify.removeAllHooks();

  return [...new Set(removedTags)]; // Remove duplicates
}

// ============================================================================
// React Helpers
// ============================================================================

/**
 * Create safe HTML object for React's dangerouslySetInnerHTML
 *
 * @param html - HTML content to sanitize
 * @returns Object safe for dangerouslySetInnerHTML prop
 *
 * @example
 * <div dangerouslySetInnerHTML={createSafeHtml(userContent)} />
 */
export function createSafeHtml(html: string | null | undefined): { __html: string } {
  return {
    __html: sanitizeHtml(html),
  };
}

// ============================================================================
// Configuration Presets
// ============================================================================

/**
 * Sanitization presets for common use cases
 */
export const SanitizationPresets = {
  /**
   * Strict: Only plain text, no HTML
   */
  PLAIN_TEXT: {
    ALLOWED_TAGS: [],
    KEEP_CONTENT: true,
  },

  /**
   * Basic: Simple formatting only
   */
  BASIC_FORMATTING: {
    ALLOWED_TAGS: ['p', 'br', 'strong', 'em', 'u'],
    ALLOWED_ATTR: [],
  },

  /**
   * Rich: Full formatting with lists and code
   */
  RICH_CONTENT: {
    ALLOWED_TAGS: ALLOWED_TAGS,
    ALLOWED_ATTR: ALLOWED_ATTR,
    ALLOWED_URI_REGEXP,
  },

  /**
   * Markdown: Markdown-like content with tables
   */
  MARKDOWN: {
    ALLOWED_TAGS: [...ALLOWED_TAGS, 'hr', 'table', 'thead', 'tbody', 'tr', 'th', 'td'],
    ALLOWED_ATTR: [...ALLOWED_ATTR, 'colspan', 'rowspan'],
    ALLOWED_URI_REGEXP,
  },
} as const;

/**
 * Sanitize with preset configuration
 *
 * @param content - HTML content
 * @param preset - Preset name
 * @returns Sanitized HTML
 */
export function sanitizeWithPreset(
  content: string | null | undefined,
  preset: keyof typeof SanitizationPresets
): string {
  if (!content) {
    return '';
  }

  return DOMPurify.sanitize(content, {
    ...SanitizationPresets[preset],
    KEEP_CONTENT: true,
  });
}

// ============================================================================
// Exports
// ============================================================================

export default {
  sanitizeHtml,
  sanitizePlainText,
  sanitizeAttribute,
  sanitizeMarkdown,
  containsDangerousHtml,
  getRemovedTags,
  createSafeHtml,
  sanitizeWithPreset,
  SanitizationPresets,
};
