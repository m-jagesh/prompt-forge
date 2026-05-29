/**
 * ReactionButton Component
 * Individual reaction button with emoji and count
 */

import { cn } from '@shared/lib/utils';
import { Button } from '@shared/ui/button';

export type ReactionType = 'like' | 'helpful' | 'insightful' | 'funny' | 'celebrate';

export interface ReactionButtonProps {
  /**
   * Type of reaction
   */
  type: ReactionType;
  /**
   * Current count for this reaction
   */
  count: number;
  /**
   * Whether the current user has this reaction active
   */
  isActive?: boolean;
  /**
   * Whether the button is disabled
   */
  disabled?: boolean;
  /**
   * Click handler
   */
  onClick?: () => void;
  /**
   * Size variant
   */
  size?: 'sm' | 'md';
  /**
   * Additional CSS classes
   */
  className?: string;
}

/**
 * Reaction emoji and label mapping
 */
const REACTION_CONFIG: Record<ReactionType, { emoji: string; label: string; value: number }> = {
  like: { emoji: '👍', label: 'Like', value: 1 },
  helpful: { emoji: '💡', label: 'Helpful', value: 2 },
  insightful: { emoji: '🧠', label: 'Insightful', value: 3 },
  funny: { emoji: '😄', label: 'Funny', value: 4 },
  celebrate: { emoji: '🎉', label: 'Celebrate', value: 5 },
};

/**
 * Single reaction button with emoji, count, and active state
 *
 * @example
 * ```tsx
 * <ReactionButton
 *   type="helpful"
 *   count={5}
 *   isActive={true}
 *   onClick={() => handleReaction('helpful')}
 * />
 * ```
 */
export function ReactionButton({
  type,
  count,
  isActive = false,
  disabled = false,
  onClick,
  size = 'sm',
  className,
}: ReactionButtonProps) {
  const config = REACTION_CONFIG[type];

  const sizeClasses = {
    sm: 'h-7 px-2 text-xs',
    md: 'h-8 px-3 text-sm',
  };

  return (
    <Button
      type="button"
      variant={isActive ? 'default' : 'ghost'}
      size="sm"
      disabled={disabled}
      onClick={onClick}
      className={cn(
        'gap-1 transition-all',
        sizeClasses[size],
        isActive && 'bg-primary/10 text-primary hover:bg-primary/20 border border-primary/30',
        !isActive && 'hover:bg-muted/50',
        disabled && 'opacity-50 cursor-not-allowed',
        className
      )}
      title={`${config.label}${count > 0 ? ` (${count})` : ''}`}
    >
      <span className="text-base leading-none" role="img" aria-label={config.label}>
        {config.emoji}
      </span>
      {count > 0 && <span className="font-medium tabular-nums">{count}</span>}
    </Button>
  );
}

/**
 * Get reaction type from numeric value
 */
export function getReactionType(value: number): ReactionType | null {
  const entry = Object.entries(REACTION_CONFIG).find(([, config]) => config.value === value);
  return entry ? (entry[0] as ReactionType) : null;
}

/**
 * Get reaction value from type
 */
export function getReactionValue(type: ReactionType): number {
  return REACTION_CONFIG[type].value;
}
