/**
 * CommentItem Component
 * Displays a single comment with voting, replies, and actions
 */

import { useAuth } from '@core/contexts/AuthContext';
import { HiddenContentWarning } from '@features/moderation/components';
import { Avatar } from '@features/users/components/Avatar';
import { CommentText } from '@shared/components/CommentText';
import { Eye, EyeOff, MoreVertical, Pencil, Trash2 } from '@shared/icons';
import { cn, extractUsername, formatDistanceToNow, parseUtcDate } from '@shared/lib/utils';
import type { CommentResponse } from '@shared/types';
import { Button } from '@shared/ui/button';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@shared/ui/dropdown-menu';
import { useState } from 'react';
import { useCommentActions } from '../hooks';
import { CommentForm } from './CommentForm';
import { ReactionBar } from './ReactionBar';

export interface CommentItemProps {
  /**
   * Comment data
   */
  comment: CommentResponse;
  /**
   * Prompt ID (for cache invalidation)
   */
  promptId: string;
  /**
   * Nesting depth (0 = top-level)
   */
  depth?: number;
  /**
   * Maximum nesting depth before showing "View replies" link
   */
  maxDepth?: number;
  /**
   * Whether user can edit/delete (admin or author)
   */
  canModerate?: boolean;
  /**
   * Hide voting buttons and counts
   */
  hideVoting?: boolean;
  /**
   * Callback when view replies is clicked
   */
  onViewReplies?: (commentId: string) => void;
  /**
   * Additional CSS classes
   */
  className?: string;
}

/**
 * Individual comment display with voting, replies, and moderation
 *
 * @example
 * ```tsx
 * <CommentItem
 *   comment={comment}
 *   promptId={promptId}
 *   depth={0}
 *   maxDepth={3}
 *   canModerate={isAdmin}
 * />
 * ```
 */
export function CommentItem({
  comment,
  promptId,
  depth = 0,
  maxDepth = 3,
  canModerate = false,
  hideVoting = false,
  onViewReplies,
  className,
}: CommentItemProps) {
  const [isEditing, setIsEditing] = useState(false);

  // PROMPT-027: Get auth state for reply form
  const { user, isAuthenticated } = useAuth();

  const { updateComment, deleteComment, hideComment, unhideComment, isLoading } = useCommentActions(
    {
      promptId,
      parentId: comment.id, // Use current comment's ID as parent for replies
      onSuccess: () => {
        setIsEditing(false);
      },
    }
  );

  const isDeleted = comment.isDeleted;
  const isHidden = comment.isHidden || false;
  const moderationReason = comment.moderationReason;
  const moderatedAt = comment.moderatedAt;
  const moderatedByUserId = comment.moderatedByUserId;

  const replyCount = Array.isArray(comment.replies) ? comment.replies.length : 0;
  const hasReplies = replyCount > 0;
  const atMaxDepth = depth >= maxDepth;

  // Handle comment edit
  const handleEdit = async (text: string) => {
    await updateComment(comment.id, text);
  };

  // Handle comment delete
  const handleDelete = async () => {
    if (window.confirm('Are you sure you want to delete this comment?')) {
      await deleteComment(comment.id);
    }
  };

  // Handle hide/unhide (moderator)
  const handleToggleHidden = async () => {
    if (isHidden) {
      await unhideComment(comment.id);
    } else {
      await hideComment(comment.id);
    }
  };

  // Don't show deleted comments without content
  if (isDeleted && replyCount === 0) {
    return null;
  }

  return (
    <div
      className={cn(
        'group relative py-4 px-4 rounded-lg transition-colors',
        'hover:bg-muted/30',
        depth > 0 && 'ml-4 md:ml-6 border-l-2 border-primary/20 pl-4 md:pl-6',
        depth === 0 && 'border-b border-border/30 last:border-b-0',
        isHidden && 'opacity-50',
        className
      )}
      data-comment-id={comment.id}
    >
      {/* Comment Content - Full Width */}
      <div className="w-full">
        {/* Moderation Warning (if hidden) */}
        {isHidden && moderationReason && moderatedAt && (
          <div className="mb-3">
            <HiddenContentWarning
              contentType="comment"
              moderationReason={moderationReason}
              moderatedAt={moderatedAt}
              moderatorName={moderatedByUserId}
              isAuthor={canModerate} // TODO: Check if current user is author
              isAdmin={canModerate}
            />
          </div>
        )}

        {/* Author & Metadata */}
        <div className="flex items-center gap-2.5 mb-3">
          {/* Author Avatar */}
          <Avatar
            src={(comment as any).authorAvatarUrl}
            alt={`${extractUsername(comment.authorName)}'s avatar`}
            fallbackText={extractUsername(comment.authorName)}
            size="sm"
            className="flex-shrink-0"
          />
          <div className="flex items-center flex-wrap gap-2 text-sm flex-1">
            <span className="font-semibold text-foreground hover:underline cursor-pointer">
              {extractUsername(comment.authorName)}
            </span>
            {/* CS-41247: Author badge */}
            {comment.isAuthor && (
              <span className="inline-flex items-center px-2 py-0.5 rounded-md text-xs font-medium bg-primary/10 text-primary border border-primary/20">
                Author
              </span>
            )}
            <span className="text-muted-foreground/70">•</span>
            <time
              dateTime={comment.createdAt}
              title={parseUtcDate(comment.createdAt).toLocaleString()}
              className="text-muted-foreground text-xs hover:text-foreground transition-colors cursor-default"
            >
              {formatDistanceToNow(parseUtcDate(comment.createdAt))}
            </time>
            {isHidden && (
              <>
                <span className="text-muted-foreground/70">•</span>
                <span className="text-xs px-2 py-0.5 rounded-full bg-yellow-100 dark:bg-yellow-900/30 text-yellow-700 dark:text-yellow-400 font-medium">
                  hidden
                </span>
              </>
            )}
            {isDeleted && (
              <>
                <span className="text-muted-foreground/70">•</span>
                <span className="text-xs px-2 py-0.5 rounded-full bg-red-100 dark:bg-red-900/30 text-red-700 dark:text-red-400 font-medium">
                  deleted
                </span>
              </>
            )}
            {/* Reaction Bar - Inline with metadata */}
            {!isDeleted && !isEditing && comment.reactions && (
              <>
                <span className="text-muted-foreground/70">•</span>
                <ReactionBar
                  commentId={comment.id}
                  promptId={promptId}
                  reactions={comment.reactions}
                  userReaction={comment.userReaction}
                  disabled={isDeleted || isHidden}
                />
              </>
            )}
          </div>
        </div>

        {/* Comment Text */}
        {isEditing ? (
          <CommentForm
            mode="edit"
            initialValue={comment.commentText}
            onSubmit={handleEdit}
            onCancel={() => setIsEditing(false)}
            isLoading={isLoading}
            placeholder="Edit your comment..."
            submitLabel="Save"
          />
        ) : (
          <div className="prose prose-sm dark:prose-invert max-w-none mb-3">
            {isDeleted ? (
              <p className="text-muted-foreground italic text-sm">[Comment deleted]</p>
            ) : (
              <p className="whitespace-pre-wrap break-words text-sm leading-relaxed">
                <CommentText 
                  text={comment.commentText} 
                />
              </p>
            )}
          </div>
        )}

        {/* Action Buttons - Inline */}
        {!isDeleted && !isEditing && (
          <div className="flex items-center gap-0.5 text-sm">
            {/* View Replies Button */}
            {hasReplies && atMaxDepth && (
              <Button
                variant="ghost"
                size="sm"
                onClick={() => onViewReplies?.(comment.id)}
                className="h-7 px-2.5 text-muted-foreground hover:text-foreground hover:bg-muted/50 transition-colors"
              >
                View {replyCount} {replyCount === 1 ? 'reply' : 'replies'}
              </Button>
            )}

            {/* More Actions Menu */}
            {canModerate && (
              <DropdownMenu>
                <DropdownMenuTrigger asChild>
                  <Button
                    variant="ghost"
                    size="sm"
                    className="h-7 w-7 p-0 text-muted-foreground hover:text-foreground hover:bg-muted/50 opacity-0 group-hover:opacity-100 transition-all"
                  >
                    <MoreVertical className="h-4 w-4" />
                    <span className="sr-only">More actions</span>
                  </Button>
                </DropdownMenuTrigger>
                <DropdownMenuContent align="end">
                  <DropdownMenuItem onClick={() => setIsEditing(true)}>
                    <Pencil className="h-4 w-4 mr-2" />
                    Edit
                  </DropdownMenuItem>
                  <DropdownMenuItem
                    onClick={handleToggleHidden}
                    className="text-yellow-600 dark:text-yellow-400"
                  >
                    {isHidden ? (
                      <>
                        <Eye className="h-4 w-4 mr-2" />
                        Unhide
                      </>
                    ) : (
                      <>
                        <EyeOff className="h-4 w-4 mr-2" />
                        Hide
                      </>
                    )}
                  </DropdownMenuItem>
                  <DropdownMenuItem
                    onClick={handleDelete}
                    className="text-red-600 dark:text-red-400"
                  >
                    <Trash2 className="h-4 w-4 mr-2" />
                    Delete
                  </DropdownMenuItem>
                </DropdownMenuContent>
              </DropdownMenu>
            )}
          </div>
        )}

        {/* Nested Replies */}
        {hasReplies && !atMaxDepth && comment.replies && (
          <div className="mt-2">
            {comment.replies.map((reply) => (
              <CommentItem
                key={reply.id}
                comment={reply}
                promptId={promptId}
                depth={depth + 1}
                maxDepth={maxDepth}
                canModerate={canModerate}
                hideVoting={hideVoting}
                onViewReplies={onViewReplies}
              />
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
