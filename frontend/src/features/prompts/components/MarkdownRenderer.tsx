import { cn } from '@shared/lib/utils';
import DOMPurify from 'dompurify';
import { useTheme } from 'next-themes';
import { memo, useEffect, useState } from 'react';
import ReactMarkdown from 'react-markdown';
import { Prism as SyntaxHighlighter } from 'react-syntax-highlighter';
import { oneDark, oneLight } from 'react-syntax-highlighter/dist/esm/styles/prism';
import remarkGfm from 'remark-gfm';

interface MarkdownRendererProps {
  content: string;
  className?: string;
  onError?: () => void;
}

/**
 * MarkdownRenderer component
 * SPEC-029: Rich Text & Markdown Support
 * Renders markdown content with safe HTML sanitization
 */
const MarkdownRenderer = memo(({ content, className, onError }: MarkdownRendererProps) => {
  const { theme } = useTheme();
  const [sanitizedContent, setSanitizedContent] = useState('');
  const [renderError, setRenderError] = useState<Error | null>(null);

  useEffect(() => {
    try {
      // Validate content
      if (!content || typeof content !== 'string') {
        setSanitizedContent('');
        return;
      }

      // Enforce size limit for performance (1MB)
      if (content.length > 1024 * 1024) {
        console.error('Markdown content exceeds 1MB limit');
        setRenderError(new Error('Content too large to render'));
        onError?.();
        return;
      }

      // Configure DOMPurify for markdown-rendered HTML
      const config = {
        ALLOWED_TAGS: [
          'p',
          'br',
          'strong',
          'em',
          'code',
          'pre',
          'ul',
          'ol',
          'li',
          'a',
          'blockquote',
          'h1',
          'h2',
          'h3',
          'h4',
          'h5',
          'h6',
          'hr',
          'table',
          'thead',
          'tbody',
          'tr',
          'th',
          'td',
          'span',
          'div',
        ],
        ALLOWED_ATTR: ['href', 'title', 'class', 'id'],
        ALLOWED_URI_REGEXP: /^(?:(?:https?|mailto):)/i,
      };

      // Sanitize the markdown content before rendering
      const sanitized = DOMPurify.sanitize(content, config);
      setSanitizedContent(sanitized);
      setRenderError(null);
    } catch (error) {
      console.error('Error sanitizing markdown:', error);
      setRenderError(error instanceof Error ? error : new Error('Unknown sanitization error'));
      onError?.();
    }
  }, [content, onError]);

  // Show error state if rendering failed
  if (renderError) {
    return (
      <div className="p-4 border border-destructive/50 rounded-md bg-destructive/10">
        <p className="text-sm text-destructive font-medium">Failed to render markdown content</p>
        <p className="text-xs text-muted-foreground mt-1">{renderError.message}</p>
      </div>
    );
  }

  if (!sanitizedContent) {
    return null;
  }

  try {
    return (
      <div className={cn('markdown-content', className)}>
        <ReactMarkdown
          remarkPlugins={[remarkGfm]}
          components={{
            code(props) {
              const { node, inline, className, children, ...rest } = props as any;
              const match = /language-(\w+)/.exec(className || '');
              const language = match ? match[1] : '';

              return !inline && language ? (
                <SyntaxHighlighter
                  style={theme === 'dark' ? (oneDark as any) : (oneLight as any)}
                  language={language}
                  PreTag="div"
                  {...rest}
                >
                  {String(children).replace(/\n$/, '')}
                </SyntaxHighlighter>
              ) : (
                <code
                  className={cn('px-1.5 py-0.5 rounded-md bg-muted font-mono text-sm', className)}
                  {...rest}
                >
                  {children}
                </code>
              );
            },
            a(props) {
              const { node, children, href, ...rest } = props as any;
              // Ensure links open in new tab and have security attributes
              return (
                <a
                  href={href}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="text-primary underline underline-offset-4 hover:text-primary/80"
                  {...rest}
                >
                  {children}
                </a>
              );
            },
            blockquote(props) {
              const { node, children, ...rest } = props as any;
              return (
                <blockquote
                  className="border-l-4 border-muted-foreground/20 pl-4 italic my-4"
                  {...rest}
                >
                  {children}
                </blockquote>
              );
            },
            h1(props) {
              const { node, children, ...rest } = props as any;
              return (
                <h1 className="text-3xl font-bold mt-6 mb-4" {...rest}>
                  {children}
                </h1>
              );
            },
            h2(props) {
              const { node, children, ...rest } = props as any;
              return (
                <h2 className="text-2xl font-bold mt-5 mb-3" {...rest}>
                  {children}
                </h2>
              );
            },
            h3(props) {
              const { node, children, ...rest } = props as any;
              return (
                <h3 className="text-xl font-semibold mt-4 mb-2" {...rest}>
                  {children}
                </h3>
              );
            },
            ul(props) {
              const { node, children, ...rest } = props as any;
              return (
                <ul className="list-disc list-inside my-4 space-y-2" {...rest}>
                  {children}
                </ul>
              );
            },
            ol(props) {
              const { node, children, ...rest } = props as any;
              return (
                <ol className="list-decimal list-inside my-4 space-y-2" {...rest}>
                  {children}
                </ol>
              );
            },
            p(props) {
              const { node, children, ...rest } = props as any;
              return (
                <p className="my-4 leading-7" {...rest}>
                  {children}
                </p>
              );
            },
          }}
        >
          {sanitizedContent}
        </ReactMarkdown>
      </div>
    );
  } catch (error) {
    console.error('Error rendering markdown:', error);
    onError?.();
    return null;
  }
});

MarkdownRenderer.displayName = 'MarkdownRenderer';

export default MarkdownRenderer;
