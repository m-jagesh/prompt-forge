/**
 * HiddenContentWarning Component
 *
 * Displays a warning banner on hidden/moderated prompts or comments.
 * Visible only to:
 * - Content author (to see why their content was hidden)
 * - Admins and moderators (to review moderation actions)
 *
 * Shows moderation reason and timestamp.
 */

import { Alert, AlertDescription, AlertTitle } from '@shared/ui/alert';
import { Badge } from '@shared/ui/badge';
import { formatDistanceToNow } from 'date-fns';
import { AlertTriangle, Eye, EyeOff, Shield } from '@shared/icons';

interface HiddenContentWarningProps {
  /**
   * Type of content that is hidden
   */
  contentType: 'prompt' | 'comment';

  /**
   * Reason provided by moderator for hiding the content
   */
  moderationReason: string;

  /**
   * Timestamp when content was hidden (ISO string)
   */
  moderatedAt: string;

  /**
   * Name or ID of moderator who hid the content (optional)
   */
  moderatorName?: string;

  /**
   * Whether current user is the content author
   */
  isAuthor?: boolean;

  /**
   * Whether current user is admin/moderator
   */
  isAdmin?: boolean;

  /**
   * Optional CSS classes
   */
  className?: string;
}

/**
 * HiddenContentWarning displays moderation information for hidden content
 *
 * @example
 * ```tsx
 * <HiddenContentWarning
 *   contentType="prompt"
 *   moderationReason="Spam content detected"
 *   moderatedAt="2025-11-06T12:00:00Z"
 *   moderatorName="Admin User"
 *   isAuthor={true}
 * />
 * ```
 */
export function HiddenContentWarning({
  contentType,
  moderationReason,
  moderatedAt,
  moderatorName,
  isAuthor = false,
  isAdmin = false,
  className = '',
}: HiddenContentWarningProps) {
  const timeAgo = formatDistanceToNow(new Date(moderatedAt), { addSuffix: true });

  // Determine alert variant and icon based on user role
  const alertVariant = isAuthor ? 'destructive' : 'default';
  const Icon = isAuthor ? EyeOff : Shield;

  return (
    <Alert variant={alertVariant} className={`border-2 ${className}`}>
      <Icon className="h-5 w-5" />
      <AlertTitle className="flex items-center gap-2 mb-2">
        <span className="font-semibold">
          {isAuthor ? 'Your Content Has Been Hidden' : 'Content Hidden by Moderator'}
        </span>
        <Badge variant={isAuthor ? 'destructive' : 'secondary'} className="text-xs">
          {contentType === 'prompt' ? 'Hidden Prompt' : 'Hidden Comment'}
        </Badge>
      </AlertTitle>

      <AlertDescription className="space-y-2">
        {/* Moderation Reason */}
        <div className="flex items-start gap-2">
          <AlertTriangle className="h-4 w-4 mt-0.5 flex-shrink-0 text-muted-foreground" />
          <div className="flex-1">
            <p className="text-sm font-medium mb-1">Reason:</p>
            <p className="text-sm text-muted-foreground">{moderationReason}</p>
          </div>
        </div>

        {/* Moderation Metadata */}
        <div className="flex items-center gap-4 text-xs text-muted-foreground mt-3 pt-3 border-t">
          <span className="flex items-center gap-1">
            <Eye className="h-3 w-3" />
            Hidden {timeAgo}
          </span>

          {moderatorName && (
            <span className="flex items-center gap-1">
              <Shield className="h-3 w-3" />
              by {moderatorName}
            </span>
          )}
        </div>

        {/* Author-specific message */}
        {isAuthor && (
          <div className="mt-3 pt-3 border-t">
            <p className="text-sm text-muted-foreground">
              Your {contentType} has been hidden from public view due to a moderation review. If you
              believe this was done in error, please contact support.
            </p>
          </div>
        )}

        {/* Admin-specific message */}
        {isAdmin && !isAuthor && (
          <div className="mt-3 pt-3 border-t">
            <p className="text-sm text-muted-foreground">
              This {contentType} is hidden from regular users. You can see it because you are an
              administrator.
            </p>
          </div>
        )}
      </AlertDescription>
    </Alert>
  );
}

/**
 * Compact version of HiddenContentWarning for use in cards/lists
 */
export function HiddenContentBadge({
  contentType,
  className = '',
}: {
  contentType: 'prompt' | 'comment';
  className?: string;
}) {
  return (
    <Badge variant="destructive" className={`gap-1 ${className}`}>
      <EyeOff className="h-3 w-3" />
      Hidden {contentType}
    </Badge>
  );
}
