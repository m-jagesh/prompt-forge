import { promptsApi } from '@core/api';
import { CopyButton } from '@features/prompts/components/CopyButton';
import { toast } from '@shared/hooks/use-toast';
import { ArrowLeft, Download } from '@shared/icons';
import { parseUtcDate } from '@shared/lib/utils';
import { Button } from '@shared/ui/button';
import { Skeleton } from '@shared/ui/skeleton';
import { useQuery } from '@tanstack/react-query';
import { formatDistanceToNow } from 'date-fns';
import { Suspense, lazy } from 'react';
import { Link, useParams } from 'react-router-dom';

const MarkdownRenderer = lazy(() => import('@features/prompts/components/MarkdownRenderer'));

export default function PromptViewer() {
  const { id } = useParams<{ id: string }>();

  const {
    data: prompt,
    isLoading,
    error,
  } = useQuery({
    queryKey: ['prompt', id],
    queryFn: async () => {
      if (!id) throw new Error('No prompt ID provided');
      return await promptsApi.getById(id);
    },
    enabled: !!id,
  });

  const handleDownload = () => {
    if (!prompt) return;

    try {
      const blob = new Blob([prompt.promptText], { type: 'text/plain' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `${prompt.title.replace(/[^a-z0-9]/gi, '_').toLowerCase()}.txt`;
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      URL.revokeObjectURL(url);
      toast({
        title: 'Downloaded successfully',
        description: `${a.download} has been saved`,
      });
    } catch (err) {
      toast({
        title: 'Download failed',
        description: 'Please try again',
        variant: 'destructive',
      });
    }
  };

  if (isLoading) {
    return (
      <div className="min-h-screen bg-background">
        <div className="container max-w-5xl py-8 px-4">
          <Skeleton className="h-8 w-32 mb-8" />
          <Skeleton className="h-12 w-3/4 mb-4" />
          <Skeleton className="h-64 w-full" />
        </div>
      </div>
    );
  }

  if (error || !prompt) {
    return (
      <div className="flex items-center justify-center min-h-screen p-4">
        <div className="text-center">
          <h2 className="text-2xl font-bold mb-4">Failed to load prompt</h2>
          <p className="text-muted-foreground mb-4">
            {(error as any)?.message || 'An unexpected error occurred'}
          </p>
          <Button asChild>
            <Link to="/">Back to Home</Link>
          </Button>
        </div>
      </div>
    );
  }

  const lines = prompt.promptText.split('\n');
  const isMarkdown = prompt.contentFormat === 'Markdown';

  return (
    <div className="min-h-screen bg-background">
      {/* Action Bar - Hidden when printing */}
      <div className="sticky top-0 z-50 bg-background/95 backdrop-blur supports-[backdrop-filter]:bg-background/60 border-b print:hidden">
        <div className="container flex items-center justify-between h-16 px-4">
          <Button variant="ghost" size="sm" asChild>
            <Link to={`/prompt/${id}`}>
              <ArrowLeft className="mr-2 h-4 w-4" />
              Back to Details
            </Link>
          </Button>

          <div className="flex gap-2">
            <CopyButton
              promptId={prompt.id}
              promptText={prompt.promptText}
              contentFormat={prompt.contentFormat}
              copyCount={prompt.copyCount}
              variant="outline"
              size="sm"
              showLabel={true}
              showCount={false}
            />
            <Button variant="outline" size="sm" onClick={handleDownload}>
              <Download className="mr-2 h-4 w-4" />
              Download
            </Button>
          </div>
        </div>
      </div>

      {/* Content */}
      <div className="container max-w-5xl py-8 px-4">
        {/* Header - Styled for print */}
        <div className="mb-8 print:mb-6">
          <h1 className="text-3xl font-bold tracking-tight print:text-2xl">{prompt.title}</h1>
          {prompt.description && (
            <p className="text-muted-foreground mt-2 print:text-sm">{prompt.description}</p>
          )}
          <div className="flex flex-wrap gap-3 mt-4 text-sm text-muted-foreground print:text-xs">
            <div>Format: {prompt.contentFormat}</div>
            <div>Lines: {lines.length}</div>
            <div>Characters: {prompt.promptText.length}</div>
            <div>Words: {prompt.promptText.split(/\s+/).filter(Boolean).length}</div>
            <div className="print:hidden">
              Posted {formatDistanceToNow(parseUtcDate(prompt.createdAt), { addSuffix: true })}
            </div>
          </div>
        </div>

        {/* Content with format-aware display */}
        <div className="relative rounded-lg border bg-[hsl(var(--code-bg))] border-border print:border-gray-300">
          {isMarkdown ? (
            <div className="p-6 print:p-4">
              <Suspense
                fallback={
                  <div className="space-y-2">
                    <pre className="whitespace-pre-wrap text-sm leading-relaxed font-mono text-[hsl(var(--code-text))] animate-pulse">
                      {prompt.promptText}
                    </pre>
                    <p className="text-xs text-muted-foreground">Loading markdown renderer...</p>
                  </div>
                }
              >
                <MarkdownRenderer
                  content={prompt.promptText}
                  className="prose prose-sm prose-invert max-w-none [&>*]:text-[hsl(var(--code-text))]"
                  onError={() => {
                    // Log error but don't break page - component handles error display
                    console.error('Markdown rendering failed in PromptViewer');
                  }}
                />
              </Suspense>
            </div>
          ) : (
            <pre className="p-6 overflow-x-auto print:p-4">
              <code className="block font-mono text-sm leading-relaxed text-[hsl(var(--code-text))] print:text-xs print:text-black">
                {lines.map((line, index) => (
                  <div key={index} className="table-row group">
                    <span className="table-cell pr-4 text-muted-foreground select-none text-right w-12 print:pr-2 print:w-8 print:text-gray-500">
                      {index + 1}
                    </span>
                    <span className="table-cell">{line || '\u00A0'}</span>
                  </div>
                ))}
              </code>
            </pre>
          )}
        </div>

        {/* Footer - Print only */}
        <div className="hidden print:block mt-8 pt-4 border-t text-xs text-gray-600">
          <div>Generated from PromptVault</div>
          <div>Prompt ID: {prompt.id}</div>
          <div>Created: {new Date(prompt.createdAt).toLocaleDateString()}</div>
          <div>
            URL: {window.location.origin}/prompt/{prompt.id}
          </div>
        </div>
      </div>
    </div>
  );
}
