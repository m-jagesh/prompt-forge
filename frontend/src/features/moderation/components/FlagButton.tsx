/**
 * FlagButton Component
 * Displays a flag button to report inappropriate content
 * Opens a dialog for users to submit flag reports
 */

import { useAuth } from '@core/contexts/AuthContext';
import { Flag } from '@shared/icons';
import { Button } from '@shared/ui/button';
import { useState } from 'react';
import { FlagDialog } from './FlagDialog';

interface FlagButtonProps {
  /**
   * ID of the content to flag
   */
  contentId: string;
  /**
   * Type of content ('prompt' or 'comment')
   */
  contentType: 'prompt' | 'comment';
  /**
   * Callback function called when content is successfully flagged
   */
  onFlagged?: () => void;
  /**
   * Additional CSS classes
   */
  className?: string;
  /**
   * Show label text
   */
  showLabel?: boolean;
  /**
   * Button size
   */
  size?: 'default' | 'sm' | 'lg' | 'icon';
  /**
   * Button variant
   */
  variant?: 'default' | 'ghost' | 'outline' | 'secondary';
}

/**
 * Button component for flagging inappropriate content
 * Only visible to authenticated users
 * Opens FlagDialog modal on click
 *
 * @example
 * ```tsx
 * // Flag a prompt
 * <FlagButton
 *   contentId={promptId}
 *   contentType="prompt"
 *   onFlagged={() => console.log('Flagged!')}
 * />
 *
 * // Flag a comment
 * <FlagButton
 *   contentId={commentId}
 *   contentType="comment"
 * />
 * ```
 */
export function FlagButton({
  contentId,
  contentType,
  onFlagged,
  className,
  showLabel = true,
  size = 'sm',
  variant = 'ghost',
}: FlagButtonProps) {
  const [dialogOpen, setDialogOpen] = useState(false);
  const { isAuthenticated } = useAuth();

  // Don't show button if user is not authenticated
  if (!isAuthenticated) {
    return null;
  }

  const handleSuccess = () => {
    setDialogOpen(false);
    onFlagged?.();
  };

  return (
    <>
      <Button
        variant={variant}
        size={size}
        onClick={() => setDialogOpen(true)}
        className={`gap-1 hover:bg-red-50 hover:border-red-300 dark:hover:bg-red-950/20 dark:hover:border-red-800 ${className || ''}`}
        title={`Report this ${contentType}`}
        aria-label={`Report this ${contentType}`}
      >
        <Flag className="h-4 w-4 text-muted-foreground" />
        {showLabel && <span className="text-xs">Report</span>}
      </Button>

      <FlagDialog
        open={dialogOpen}
        onClose={() => setDialogOpen(false)}
        contentId={contentId}
        contentType={contentType}
        onSuccess={handleSuccess}
      />
    </>
  );
}
