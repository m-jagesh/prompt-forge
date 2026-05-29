/**
 * CommentThread Component
 * Renders a single flat comment without nested replies
 * Modern minimal design without card wrappers
 * Fully accessible with ARIA attributes
 */
import { FlagButton } from '@features/moderation/components';
import { HiddenContentBadge } from '@features/moderation/components/HiddenContentBadge';
import { parseUtcDate } from '@shared/lib/utils';
import type { CommentResponse } from '@shared/types';
import { formatDistanceToNow } from 'date-fns';

interface CommentThreadProps {
  comment: CommentResponse;
  promptId: string;
}

export const CommentThread = ({ comment, promptId }: CommentThreadProps) => {
  return (
    <div className="space-y-3" role="article" aria-label={`Comment by ${comment.authorName}`}>
      {/* Comment Item - No Card */}
      <div className="py-3 px-3 rounded-lg border-l-2 transition-colors border-transparent hover:bg-muted/30 hover:border-primary/40">
        {/* Comment Header */}
        <div className="flex items-start justify-between mb-2">
          <div className="flex-1 min-w-0">
            <div className="flex items-center gap-2 flex-wrap">
              <p className="font-semibold text-sm text-foreground truncate">{comment.authorName}</p>
              <p className="text-xs text-muted-foreground shrink-0">
                {formatDistanceToNow(parseUtcDate(comment.createdAt), { addSuffix: true })}
              </p>
            </div>
          </div>

          {/* Action Buttons */}
          <div className="flex items-center gap-1 shrink-0">
            <FlagButton contentId={comment.id} contentType="comment" />
          </div>
        </div>

        {/* Hidden Content Badge - Visible to comment author only */}
        {comment.isHidden && comment.authorEmail === localStorage.getItem('lastCommentEmail') && (
          <div className="mb-2">
            <HiddenContentBadge reason={comment.moderationReason} showHelpText={false} />
          </div>
        )}

        {/* Comment Text */}
        {comment.isDeleted ? (
          <p className="text-sm text-muted-foreground italic">[deleted]</p>
        ) : (
          <p className="text-sm text-foreground whitespace-pre-wrap leading-relaxed mb-2">
            {comment.commentText}
          </p>
        )}
      </div>
    </div>
  );
};
