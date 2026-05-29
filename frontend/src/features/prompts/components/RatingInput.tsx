/**
 * Interactive 5-star rating input component
 * Allows users to submit ratings with visual feedback
 * Supports keyboard navigation and ARIA labels for accessibility
 */
import { useContentCreationAllowed } from '@features/prompts/hooks/useContentCreationAllowed';
import { Star } from '@shared/icons';
import { cn } from '@shared/lib/utils';
import { useState } from 'react';

interface RatingInputProps {
  /** Current rating value (1-5, or null if no rating) */
  value: number | null;

  /** Callback when user selects a rating */
  onChange: (rating: number) => void;

  /** Whether the input is disabled (e.g., during submission) */
  disabled?: boolean;

  /** Size of the stars */
  size?: 'sm' | 'md' | 'lg';

  /** Show rating value as text */
  showValue?: boolean;

  /** Additional CSS classes */
  className?: string;

  /** Whether this is the user's own prompt (prevents self-rating) */
  isOwnPrompt?: boolean;
}

const sizeConfig = {
  sm: 'h-4 w-4',
  md: 'h-6 w-6',
  lg: 'h-8 w-8',
};

/**
 * RatingInput Component
 *
 * Features:
 * - 5 clickable stars
 * - Hover preview shows what rating will be selected
 * - Keyboard navigation (Arrow keys, Enter, Space)
 * - ARIA labels for screen readers
 * - Disabled state during submission
 * - Click same rating to remove (optional deselect)
 *
 * @example
 * <RatingInput
 *   value={currentRating?.ratingValue ?? null}
 *   onChange={(rating) => submitRating(rating)}
 *   disabled={isSubmitting}
 * />
 */
export function RatingInput({
  value,
  onChange,
  disabled = false,
  size = 'md',
  showValue = false,
  className,
  isOwnPrompt = false,
}: RatingInputProps) {
  const [hoverRating, setHoverRating] = useState<number | null>(null);
  const canCreateContent = useContentCreationAllowed();

  // Disable if user cannot create content (Admin/Moderator) OR if this is their own prompt
  const isDisabled = disabled || !canCreateContent || isOwnPrompt;

  // Display hover rating if hovering, otherwise show actual value
  const displayRating = hoverRating ?? value ?? 0;

  const handleClick = (rating: number) => {
    if (isDisabled) return;

    // Debounce: prevent rapid multiple submissions
    // Note: onChange handler should implement actual debouncing at mutation level
    // This is just a safeguard - debouncing happens in the mutation hook

    // If clicking the same rating, remove it (toggle off)
    if (rating === value) {
      onChange(0); // 0 means remove rating
    } else {
      onChange(rating);
    }
  };

  const handleKeyDown = (event: React.KeyboardEvent, rating: number) => {
    if (isDisabled) return;

    // T103: Enhanced keyboard navigation
    if (event.key === 'Enter' || event.key === ' ') {
      event.preventDefault();
      handleClick(rating);
    } else if (event.key === 'ArrowRight' || event.key === 'ArrowUp') {
      event.preventDefault();
      // Move to next star (up to 5)
      const nextRating = Math.min(5, rating + 1);
      onChange(nextRating);
    } else if (event.key === 'ArrowLeft' || event.key === 'ArrowDown') {
      event.preventDefault();
      // Move to previous star (down to 1)
      const prevRating = Math.max(1, rating - 1);
      onChange(prevRating);
    }
  };

  return (
    <div
      className={cn('flex items-center gap-1', className)}
      role="radiogroup"
      aria-label="Rate this prompt"
      aria-describedby={showValue ? 'rating-value' : undefined}
    >
      {[1, 2, 3, 4, 5].map((star) => {
        const isActive = star <= displayRating;
        const isHovering = hoverRating !== null;

        return (
          <button
            key={star}
            type="button"
            role="radio"
            aria-checked={star === value}
            aria-label={`Rate ${star} star${star !== 1 ? 's' : ''}`}
            disabled={isDisabled}
            onClick={() => handleClick(star)}
            onKeyDown={(e) => handleKeyDown(e, star)}
            onMouseEnter={() => !isDisabled && setHoverRating(star)}
            onMouseLeave={() => setHoverRating(null)}
            className={cn(
              'transition-all duration-150 ease-in-out',
              // T104: Enhanced focus-visible styling
              'focus:outline-none focus-visible:ring-2 focus-visible:ring-primary focus-visible:ring-offset-2 rounded',
              'focus-visible:scale-110',
              isDisabled ? 'cursor-not-allowed opacity-50' : 'cursor-pointer hover:scale-110',
              'inline-flex items-center justify-center'
            )}
          >
            <Star
              className={cn(
                sizeConfig[size],
                'transition-colors duration-150',
                isActive
                  ? 'fill-yellow-400 text-yellow-400'
                  : 'fill-none text-gray-300 dark:text-gray-600',
                isHovering && isActive && 'fill-yellow-500 text-yellow-500'
              )}
            />
          </button>
        );
      })}

      {showValue && (
        <span id="rating-value" className="ml-2 text-sm font-medium text-muted-foreground">
          {displayRating > 0 ? `${displayRating}/5` : 'Not rated'}
        </span>
      )}

      {isOwnPrompt && (
        <p className="text-xs text-muted-foreground italic ml-2">You cannot rate your own prompt</p>
      )}
    </div>
  );
}
