import { logger } from '@core/utils/logger';
import { Copy } from '@shared/icons';
import { Button } from '@shared/ui/button';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@shared/ui/dialog';
import { Textarea } from '@shared/ui/textarea';
import { useState } from 'react';

interface CopyFallbackModalProps {
  isOpen: boolean;
  onClose: () => void;
  promptText: string;
}

export function CopyFallbackModal({ isOpen, onClose, promptText }: CopyFallbackModalProps) {
  const [isCopied, setIsCopied] = useState(false);

  const handleManualCopy = () => {
    // Select all text in textarea
    const textarea = document.querySelector('textarea') as HTMLTextAreaElement;
    if (textarea) {
      textarea.select();
      textarea.setSelectionRange(0, textarea.value.length);

      // Try document.execCommand as fallback
      try {
        document.execCommand('copy');
        setIsCopied(true);
        setTimeout(() => setIsCopied(false), 2000);
      } catch (err) {
        // If even execCommand fails, user must copy manually
        logger.error('Copy failed:', err);
      }
    }
  };

  return (
    <Dialog open={isOpen} onOpenChange={onClose}>
      <DialogContent className="sm:max-w-[600px]">
        <DialogHeader>
          <DialogTitle>Copy Prompt Text</DialogTitle>
          <DialogDescription>
            Your browser doesn't support automatic copying. Please copy the text manually.
          </DialogDescription>
        </DialogHeader>

        <div className="space-y-4">
          <Textarea
            value={promptText}
            readOnly
            className="min-h-[200px] font-mono text-sm"
            onClick={(e) => (e.target as HTMLTextAreaElement).select()}
          />

          <div className="flex justify-end gap-2">
            <Button variant="outline" onClick={onClose}>
              Cancel
            </Button>
            <Button onClick={handleManualCopy}>
              <Copy className="h-4 w-4 mr-2" />
              {isCopied ? 'Copied!' : 'Copy to Clipboard'}
            </Button>
          </div>
        </div>
      </DialogContent>
    </Dialog>
  );
}
