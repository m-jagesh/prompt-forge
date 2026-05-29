/**
 * Read-only star rating display component
 * Shows average rating with fractional star fills and rating count
 * Used on prompt cards and detail pages for displaying aggregate ratings
 */
import { Star } from '@shared/icons';
import { cn } from '@shared/lib/utils';

interface RatingDisplayProps {
  /** Average rating value (0-5, can be fractional like 4.7) */
  averageRating: number | null;

  /** Total number of ratings */
  ratingCount: number;

  /** Size of the stars */
  size?: 'sm' | 'md' | 'lg';

  /** Show rating count text */
  showCount?: boolean;

  /** Additional CSS classes */
  className?: string;
}

const sizeConfig = {
  sm: {
    star: 'h-4 w-4',
    text: 'text-xs',
  },
  md: {
    star: 'h-5 w-5',
    text: 'text-sm',
  },
  lg: {
    star: 'h-6 w-6',
    text: 'text-base',
  },
};

/**
 * RatingDisplay Component
 *
 * Features:
 * - Displays 5 stars with fractional fills (e.g., 4.7 shows 4 full + 70% filled star)
 * - Shows "No ratings yet" for zero ratings
 * - Displays rating count with proper pluralization
 * - Responsive sizing (sm, md, lg)
 * - Uses CSS clip-path for precise fractional star rendering
 *
 * @example
 * <RatingDisplay
 *   averageRating={4.7}
 *   ratingCount={23}
 *   size="sm"
 *   showCount
 * />
 */
export function RatingDisplay({
  averageRating,
  ratingCount,
  size = 'md',
  showCount = true,
  className,
}: RatingDisplayProps) {
  const config = sizeConfig[size];

  // Handle zero/null ratings (T100)
  if (averageRating === null || ratingCount === 0) {
    return (
      <div
        className={cn('flex items-center gap-1.5 text-muted-foreground', config.text, className)}
      >
        <Star className={cn(config.star, 'fill-none')} />
        <span>No ratings yet</span>
      </div>
    );
  }

  // T102: Handle edge case - round to nearest 0.1, ensure 4.95+ shows as 5.0
  const displayRating = Math.min(5.0, Math.round(averageRating * 10) / 10);

  // Calculate full stars, partial star, and empty stars
  const fullStars = Math.floor(displayRating);
  const partialFill = displayRating - fullStars;
  const hasPartialStar = partialFill > 0;
  const emptyStars = 5 - fullStars - (hasPartialStar ? 1 : 0);

  // T101: Format large counts (1.2K, 1.5M)
  const formattedCount =
    ratingCount >= 1000 ? `${(ratingCount / 1000).toFixed(1)}K` : ratingCount.toLocaleString();

  return (
    <div
      className={cn('flex items-center gap-1.5', className)}
      aria-label={`${displayRating.toFixed(1)} out of 5 stars from ${ratingCount} rating${ratingCount !== 1 ? 's' : ''}`}
    >
      {/* Star visualization */}
      <div className="flex items-center gap-0.5" role="img" aria-hidden="true">
        {/* Full stars */}
        {Array.from({ length: fullStars }).map((_, i) => (
          <Star key={`full-${i}`} className={cn(config.star, 'fill-yellow-400 text-yellow-400')} />
        ))}

        {/* Partial star */}
        {hasPartialStar && (
          <div className="relative inline-block">
            {/* Background empty star */}
            <Star className={cn(config.star, 'fill-none text-gray-300 dark:text-gray-600')} />

            {/* Foreground filled portion */}
            <div
              className="absolute top-0 left-0 overflow-hidden"
              style={{ width: `${partialFill * 100}%` }}
            >
              <Star className={cn(config.star, 'fill-yellow-400 text-yellow-400')} />
            </div>
          </div>
        )}

        {/* Empty stars */}
        {Array.from({ length: emptyStars }).map((_, i) => (
          <Star
            key={`empty-${i}`}
            className={cn(config.star, 'fill-none text-gray-300 dark:text-gray-600')}
          />
        ))}
      </div>

      {/* Rating text */}
      {showCount && (
        <span className={cn('text-muted-foreground font-medium', config.text)}>
          {displayRating.toFixed(1)} ({formattedCount})
        </span>
      )}
    </div>
  );
}

/**
 * Utility function to format rating numbers
 * Converts large numbers to abbreviated format (e.g., 1200 → "1.2K")
 *
 * @param count - Rating count to format
 * @returns Formatted string
 */
export function formatRatingCount(count: number): string {
  if (count >= 1000000) {
    return `${(count / 1000000).toFixed(1)}M`;
  }
  if (count >= 1000) {
    return `${(count / 1000).toFixed(1)}K`;
  }
  return count.toString();
}
