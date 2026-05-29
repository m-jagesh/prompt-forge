/**
 * ReactionBar Component
 * Container for all reaction buttons on a comment
 */

import { cn } from '@shared/lib/utils';
import { useCommentReaction } from '../hooks';
import {
  ReactionButton,
  type ReactionType,
  getReactionType,
  getReactionValue,
} from './ReactionButton';

export interface ReactionCounts {
  like: number;
  helpful: number;
  insightful: number;
  funny: number;
  celebrate: number;
}

export interface ReactionBarProps {
  /**
   * Comment ID
   */
  commentId: string;
  /**
   * Prompt ID (for cache invalidation)
   */
  promptId: string;
  /**
   * Reaction counts by type
   */
  reactions: ReactionCounts;
  /**
   * User's current reaction (1-5) or null
   */
  userReaction?: number | null;
  /**
   * Whether reactions are disabled
   */
  disabled?: boolean;
  /**
   * Additional CSS classes
   */
  className?: string;
}

/**
 * Display all reaction options for a comment with counts and active states
 *
 * @example
 * ```tsx
 * <ReactionBar
 *   commentId="123"
 *   promptId="456"
 *   reactions={{
 *     like: 5,
 *     helpful: 3,
 *     insightful: 1,
 *     funny: 0,
 *     celebrate: 2
 *   }}
 *   userReaction={2}  // User clicked "Helpful"
 * />
 * ```
 */
export function ReactionBar({
  commentId,
  promptId,
  reactions,
  userReaction,
  disabled = false,
  className,
}: ReactionBarProps) {
  const { reactToComment, removeReaction, isLoading } = useCommentReaction({
    commentId,
    promptId,
  });

  // Convert user's numeric reaction to type
  const activeReactionType = userReaction ? getReactionType(userReaction) : null;

  // Handle reaction click
  const handleReactionClick = (type: ReactionType) => {
    if (disabled || isLoading) return;

    const reactionValue = getReactionValue(type);

    // If clicking the same reaction, toggle it off
    if (activeReactionType === type) {
      removeReaction();
    } else {
      // Otherwise, set this reaction (will replace existing if any)
      reactToComment(reactionValue);
    }
  };

  const reactionTypes: ReactionType[] = ['like', 'helpful', 'insightful', 'funny', 'celebrate'];

  return (
    <div
      className={cn('flex flex-wrap items-center gap-1.5', className)}
      role="group"
      aria-label="Comment reactions"
    >
      {reactionTypes.map((type) => (
        <ReactionButton
          key={type}
          type={type}
          count={reactions[type]}
          isActive={activeReactionType === type}
          disabled={disabled || isLoading}
          onClick={() => handleReactionClick(type)}
          size="sm"
        />
      ))}
    </div>
  );
}
