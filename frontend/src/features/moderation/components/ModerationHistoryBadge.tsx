/**
 * ModerationHistoryBadge Component
 *
 * Small badge indicator that shows if a prompt or comment has been moderated.
 * Displays on prompt cards and detail pages to provide transparency about
 * content moderation history.
 *
 * Shows different states:
 * - Currently hidden
 * - Previously moderated (but now visible)
 * - Never moderated
 */

import { Badge } from '@shared/ui/badge';
import { Tooltip, TooltipContent, TooltipProvider, TooltipTrigger } from '@shared/ui/tooltip';
import { formatDistanceToNow } from 'date-fns';
import { Eye, EyeOff, History, Shield } from '@shared/icons';

interface ModerationHistoryBadgeProps {
  /**
   * Whether the content is currently hidden
   */
  isHidden: boolean;

  /**
   * Timestamp when content was last moderated (ISO string)
   * If null/undefined, content has never been moderated
   */
  moderatedAt?: string | null;

  /**
   * Reason for moderation (optional)
   */
  moderationReason?: string;

  /**
   * Name of moderator (optional)
   */
  moderatorName?: string;

  /**
   * Type of content
   */
  contentType?: 'prompt' | 'comment';

  /**
   * Display variant: 'default' shows icon+text, 'compact' shows icon only
   */
  variant?: 'default' | 'compact';

  /**
   * Optional CSS classes
   */
  className?: string;
}

/**
 * ModerationHistoryBadge shows moderation status with tooltip details
 *
 * @example
 * ```tsx
 * // Hidden content
 * <ModerationHistoryBadge
 *   isHidden={true}
 *   moderatedAt="2025-11-06T12:00:00Z"
 *   moderationReason="Spam content"
 *   moderatorName="Admin User"
 * />
 *
 * // Previously moderated
 * <ModerationHistoryBadge
 *   isHidden={false}
 *   moderatedAt="2025-11-05T10:00:00Z"
 *   moderationReason="Reviewed and restored"
 * />
 *
 * // Compact variant for cards
 * <ModerationHistoryBadge
 *   isHidden={true}
 *   variant="compact"
 * />
 * ```
 */
export function ModerationHistoryBadge({
  isHidden,
  moderatedAt,
  moderationReason,
  moderatorName,
  contentType = 'prompt',
  variant = 'default',
  className = '',
}: ModerationHistoryBadgeProps) {
  // Don't render if never moderated
  if (!moderatedAt) {
    return null;
  }

  const timeAgo = formatDistanceToNow(new Date(moderatedAt), { addSuffix: true });

  // Determine badge appearance based on state
  const badgeVariant = isHidden ? 'destructive' : 'secondary';
  const Icon = isHidden ? EyeOff : History;
  const label = isHidden ? 'Hidden' : 'Moderated';

  // Build tooltip content
  const tooltipContent = (
    <div className="space-y-2 max-w-xs">
      <div className="flex items-center gap-2">
        <Shield className="h-4 w-4" />
        <span className="font-semibold">
          {isHidden ? `Hidden ${contentType}` : `Moderation History`}
        </span>
      </div>

      {moderationReason && (
        <div>
          <p className="text-xs font-medium mb-1">Reason:</p>
          <p className="text-xs text-muted-foreground">{moderationReason}</p>
        </div>
      )}

      <div className="flex items-center gap-3 text-xs text-muted-foreground pt-2 border-t">
        <span className="flex items-center gap-1">
          <Eye className="h-3 w-3" />
          {timeAgo}
        </span>

        {moderatorName && (
          <span className="flex items-center gap-1">
            <Shield className="h-3 w-3" />
            {moderatorName}
          </span>
        )}
      </div>
    </div>
  );

  // Compact variant (icon only)
  if (variant === 'compact') {
    return (
      <TooltipProvider>
        <Tooltip>
          <TooltipTrigger asChild>
            <Badge variant={badgeVariant} className={`p-1 h-6 w-6 justify-center ${className}`}>
              <Icon className="h-3 w-3" />
            </Badge>
          </TooltipTrigger>
          <TooltipContent side="top">{tooltipContent}</TooltipContent>
        </Tooltip>
      </TooltipProvider>
    );
  }

  // Default variant (icon + text)
  return (
    <TooltipProvider>
      <Tooltip>
        <TooltipTrigger asChild>
          <Badge variant={badgeVariant} className={`gap-1 cursor-help ${className}`}>
            <Icon className="h-3 w-3" />
            <span className="text-xs">{label}</span>
          </Badge>
        </TooltipTrigger>
        <TooltipContent side="top">{tooltipContent}</TooltipContent>
      </Tooltip>
    </TooltipProvider>
  );
}

/**
 * Inline text indicator for moderation status (alternative to badge)
 * Useful for detail pages or expanded views
 */
export function ModerationStatusText({
  isHidden,
  moderatedAt,
  moderationReason,
  moderatorName,
  className = '',
}: Omit<ModerationHistoryBadgeProps, 'variant' | 'contentType'>) {
  if (!moderatedAt) {
    return null;
  }

  const timeAgo = formatDistanceToNow(new Date(moderatedAt), { addSuffix: true });
  const Icon = isHidden ? EyeOff : History;

  return (
    <div className={`flex items-start gap-2 text-sm text-muted-foreground ${className}`}>
      <Icon className="h-4 w-4 mt-0.5 flex-shrink-0" />
      <div className="space-y-1">
        <p>
          <span className="font-medium">
            {isHidden ? 'Currently hidden' : 'Previously moderated'}
          </span>{' '}
          {timeAgo}
          {moderatorName && <> by {moderatorName}</>}
        </p>

        {moderationReason && <p className="text-xs italic">{moderationReason}</p>}
      </div>
    </div>
  );
}
