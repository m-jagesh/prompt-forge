/**
 * React Hook for HTML Sanitization
 * FEATURE_027: Security Enhancements - XSS Prevention
 */

import { createSafeHtml, sanitizeHtml, sanitizePlainText } from '@core/utils/sanitize';
import { useMemo } from 'react';

/**
 * Hook to sanitize HTML content
 * Memoizes sanitization to avoid re-processing on every render
 *
 * @param html - HTML content to sanitize
 * @returns Sanitized HTML string
 *
 * @example
 * function CommentDisplay({ comment }: { comment: Comment }) {
 *   const sanitized = useSanitizedHtml(comment.text);
 *   return <div dangerouslySetInnerHTML={{ __html: sanitized }} />;
 * }
 */
export function useSanitizedHtml(html: string | null | undefined): string {
  return useMemo(() => sanitizeHtml(html), [html]);
}

/**
 * Hook to sanitize plain text (strips all HTML)
 *
 * @param text - Text that might contain HTML
 * @returns Plain text with HTML removed
 *
 * @example
 * function UserName({ name }: { name: string }) {
 *   const sanitized = useSanitizedText(name);
 *   return <span>{sanitized}</span>;
 * }
 */
export function useSanitizedText(text: string | null | undefined): string {
  return useMemo(() => sanitizePlainText(text), [text]);
}

/**
 * Hook to create safe HTML object for dangerouslySetInnerHTML
 *
 * @param html - HTML content to sanitize
 * @returns Object safe for dangerouslySetInnerHTML
 *
 * @example
 * function RichContent({ content }: { content: string }) {
 *   const safeHtml = useSafeHtml(content);
 *   return <div dangerouslySetInnerHTML={safeHtml} />;
 * }
 */
export function useSafeHtml(html: string | null | undefined): { __html: string } {
  return useMemo(() => createSafeHtml(html), [html]);
}
