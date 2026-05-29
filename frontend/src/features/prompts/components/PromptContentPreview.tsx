import { Copy, ExternalLink } from '@shared/icons';
import { cn } from '@shared/lib/utils';
import { Button } from '@shared/ui/button';
import { Suspense, lazy, useMemo, useState } from 'react';
import { Link } from 'react-router-dom';

// Lazy load markdown renderer to reduce initial bundle size
const MarkdownRenderer = lazy(() => import('./MarkdownRenderer'));

interface PromptContentPreviewProps {
  content: string;
  promptId: string;
  contentFormat?: string;
  maxLines?: number;
  className?: string;
  onCopy?: () => void;
}

export function PromptContentPreview({
  content,
  promptId,
  contentFormat = 'PlainText',
  maxLines = 50,
  className,
  onCopy,
}: PromptContentPreviewProps) {
  const [renderError, setRenderError] = useState(false);

  const isMarkdown = contentFormat === 'Markdown';

  const { displayContent, totalLines, isTruncated } = useMemo(() => {
    const lines = content.split('\n');
    const total = lines.length;
    const truncated = total > maxLines;
    const display = truncated ? lines.slice(0, maxLines).join('\n') : content;

    return {
      displayContent: display,
      totalLines: total,
      isTruncated: truncated,
    };
  }, [content, maxLines]);

  const handleCopy = async () => {
    if (onCopy) {
      onCopy();
    } else {
      await navigator.clipboard.writeText(content);
    }
  };

  const handleRenderError = () => {
    setRenderError(true);
  };

  return (
    <div className={cn('space-y-4', className)}>
      {onCopy && (
        <div className="flex items-center justify-end">
          <Button variant="ghost" size="sm" onClick={handleCopy}>
            <Copy className="mr-2 h-4 w-4" />
            Copy All
          </Button>
        </div>
      )}

      <div className="relative group">
        {isMarkdown && !renderError ? (
          <Suspense
            fallback={
              <div className="space-y-2">
                <pre className="whitespace-pre-wrap text-[hsl(var(--code-text))] text-sm leading-relaxed font-mono overflow-x-auto animate-pulse">
                  {displayContent}
                </pre>
                <p className="text-xs text-muted-foreground">Loading markdown renderer...</p>
              </div>
            }
          >
            <MarkdownRenderer
              content={displayContent}
              onError={handleRenderError}
              className="prose prose-sm prose-invert max-w-none [&>*]:text-[hsl(var(--code-text))]"
            />
          </Suspense>
        ) : (
          <pre className="whitespace-pre-wrap text-[hsl(var(--code-text))] text-sm leading-relaxed font-mono overflow-x-auto">
            {displayContent}
          </pre>
        )}

        {isTruncated && (
          <div className="absolute bottom-0 left-0 right-0 h-24 bg-gradient-to-t from-background via-background/80 to-transparent pointer-events-none" />
        )}
      </div>

      {isTruncated && (
        <div className="flex justify-center pt-2">
          <Button variant="outline" size="lg" asChild>
            <Link to={`/prompt/${promptId}/view`} target="_blank" rel="noopener noreferrer">
              <ExternalLink className="mr-2 h-4 w-4" />
              View Full Content ({totalLines - maxLines} more lines)
            </Link>
          </Button>
        </div>
      )}
    </div>
  );
}
