/**
 * Safe HTML Display Component
 * FEATURE_027: Security Enhancements - XSS Prevention
 *
 * Component for safely displaying user-generated HTML content
 */

import { useSafeHtml, useSanitizedText } from '@core/hooks/useSanitize';
import { cn } from '@shared/lib/utils';

interface SafeHtmlProps {
  /** HTML content to display (will be sanitized) */
  html: string | null | undefined;

  /** Additional CSS classes */
  className?: string;

  /** HTML tag to use (default: 'div') */
  as?: keyof JSX.IntrinsicElements;
}

/**
 * Safely display HTML content with automatic sanitization
 *
 * @example
 * // Basic usage
 * <SafeHtml html={comment.text} />
 *
 * @example
 * // With custom styling
 * <SafeHtml
 *   html={prompt.description}
 *   className="text-sm text-muted-foreground"
 * />
 *
 * @example
 * // As a paragraph
 * <SafeHtml html={content} as="p" />
 */
export function SafeHtml({ html, className, as: Component = 'div' }: SafeHtmlProps) {
  const safeHtml = useSafeHtml(html);

  return (
    <Component className={cn('safe-html-content', className)} dangerouslySetInnerHTML={safeHtml} />
  );
}

/**
 * Props for SafeText component
 */
interface SafeTextProps {
  /** Text content (HTML will be stripped) */
  text: string | null | undefined;

  /** Additional CSS classes */
  className?: string;

  /** HTML tag to use (default: 'span') */
  as?: keyof JSX.IntrinsicElements;
}

/**
 * Safely display text content with HTML stripped
 * Use this for contexts where no HTML should be rendered (e.g., titles, names)
 *
 * @example
 * <SafeText text={user.displayName} />
 */
export function SafeText({ text, className, as: Component = 'span' }: SafeTextProps) {
  const safeText = useSanitizedText(text);

  return <Component className={className}>{safeText}</Component>;
}
