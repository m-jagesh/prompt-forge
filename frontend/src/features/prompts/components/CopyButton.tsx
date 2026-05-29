import { usePromptCopy } from '@features/prompts/hooks/usePromptCopy';
import { Check, ChevronDown, Copy } from '@shared/icons';
import { Button } from '@shared/ui/button';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@shared/ui/dropdown-menu';
import { useEffect, useState } from 'react';
import removeMd from 'remove-markdown';

type CopyFormat = 'markdown' | 'plaintext';

interface CopyButtonProps {
  promptId: string;
  promptText: string;
  contentFormat?: string;
  copyCount?: number;
  variant?: 'default' | 'ghost' | 'outline';
  size?: 'default' | 'sm' | 'lg' | 'icon';
  showLabel?: boolean;
  showCount?: boolean;
  onCopySuccess?: () => void;
}

export function CopyButton({
  promptId,
  promptText,
  contentFormat = 'PlainText',
  copyCount = 0,
  variant = 'ghost',
  size = 'sm',
  showLabel = true,
  showCount = false,
  onCopySuccess,
}: CopyButtonProps) {
  const [showCheckmark, setShowCheckmark] = useState(false);
  const [lastCopyFormat, setLastCopyFormat] = useState<CopyFormat | null>(null);

  const isMarkdown = contentFormat === 'Markdown';

  const { copy, isLoading } = usePromptCopy({
    promptId,
    promptText,
    onSuccess: () => {
      setShowCheckmark(true);
      onCopySuccess?.();
    },
  });

  // Reset checkmark after 2 seconds
  useEffect(() => {
    if (showCheckmark) {
      const timer = setTimeout(() => {
        setShowCheckmark(false);
        setLastCopyFormat(null);
      }, 2000);
      return () => clearTimeout(timer);
    }
  }, [showCheckmark]);

  const handleCopy = async (format: CopyFormat = 'markdown') => {
    if (isLoading || showCheckmark) return;

    try {
      let textToCopy = promptText;

      // Validate input
      if (!promptText || typeof promptText !== 'string') {
        console.error('Invalid prompt text for copying');
        return;
      }

      // Convert markdown to plain text if requested
      if (format === 'plaintext' && isMarkdown) {
        const stripped = removeMd(promptText);
        // Validate remove-markdown output
        if (stripped && typeof stripped === 'string') {
          textToCopy = stripped;
        } else {
          console.error('Remove-markdown produced invalid output, falling back to original');
          // Fallback to original text rather than copying nothing
          textToCopy = promptText;
        }
      }

      // Update the copy text and trigger copy
      setLastCopyFormat(format);
      await copy(textToCopy);
    } catch (error) {
      console.error('Error during copy operation:', error);
      // Reset state on error
      setShowCheckmark(false);
      setLastCopyFormat(null);
    }
  };

  const getCheckmarkLabel = () => {
    if (!showCheckmark) return 'Copy';
    if (lastCopyFormat === 'plaintext') return 'Copied as Plain Text!';
    if (isMarkdown) return 'Copied as Markdown!';
    return 'Copied!';
  };

  // For plain text prompts, use simple button (existing behavior)
  if (!isMarkdown) {
    return (
      <Button
        variant={variant}
        size={size}
        onClick={() => handleCopy('markdown')}
        disabled={isLoading || showCheckmark}
        className="gap-2 hover:bg-accent/50"
        aria-label={showCheckmark ? 'Prompt copied to clipboard' : 'Copy prompt to clipboard'}
        aria-live="polite"
      >
        {showCheckmark ? (
          <Check className="h-4 w-4 text-green-500" aria-hidden="true" />
        ) : (
          <Copy
            className="h-4 w-4 text-foreground/70 group-hover:text-foreground"
            aria-hidden="true"
          />
        )}

        {showLabel && <span className="text-sm">{getCheckmarkLabel()}</span>}

        {showCount && copyCount > 0 && (
          <span className="text-xs text-muted-foreground" aria-label={`${copyCount} copies`}>
            ({copyCount})
          </span>
        )}
      </Button>
    );
  }

  // For markdown prompts, use dropdown menu with copy options
  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button
          variant={variant}
          size={size}
          disabled={isLoading || showCheckmark}
          className="gap-2 hover:bg-accent/50"
          aria-label="Copy prompt menu"
        >
          {showCheckmark ? (
            <Check className="h-4 w-4 text-green-500" aria-hidden="true" />
          ) : (
            <Copy
              className="h-4 w-4 text-foreground/70 group-hover:text-foreground"
              aria-hidden="true"
            />
          )}

          {showLabel && <span className="text-sm">{getCheckmarkLabel()}</span>}

          {showCount && copyCount > 0 && (
            <span className="text-xs text-muted-foreground" aria-label={`${copyCount} copies`}>
              ({copyCount})
            </span>
          )}

          {!showCheckmark && <ChevronDown className="h-3 w-3 ml-1 opacity-50" aria-hidden="true" />}
        </Button>
      </DropdownMenuTrigger>

      <DropdownMenuContent align="end" className="w-56">
        <DropdownMenuItem
          onClick={() => handleCopy('markdown')}
          disabled={isLoading || showCheckmark}
        >
          <Copy className="mr-2 h-4 w-4" />
          <div className="flex flex-col">
            <span className="font-medium">Copy as Markdown</span>
            <span className="text-xs text-muted-foreground">Preserves formatting syntax</span>
          </div>
        </DropdownMenuItem>

        <DropdownMenuItem
          onClick={() => handleCopy('plaintext')}
          disabled={isLoading || showCheckmark}
        >
          <Copy className="mr-2 h-4 w-4" />
          <div className="flex flex-col">
            <span className="font-medium">Copy as Plain Text</span>
            <span className="text-xs text-muted-foreground">Strips markdown formatting</span>
          </div>
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
