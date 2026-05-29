import { cn } from '@shared/lib/utils';
import { User } from 'lucide-react';

/**
 * Avatar Component
 * FEATURE_026: Displays user avatar with fallback to initials
 */

interface AvatarProps {
  src?: string | null;
  alt?: string;
  fallbackText?: string;
  size?: 'xs' | 'sm' | 'md' | 'lg' | 'xl';
  className?: string;
}

const sizeClasses = {
  xs: 'h-6 w-6 text-xs',
  sm: 'h-8 w-8 text-sm',
  md: 'h-10 w-10 text-base',
  lg: 'h-12 w-12 text-lg',
  xl: 'h-16 w-16 text-xl',
};

export function Avatar({
  src,
  alt = 'User avatar',
  fallbackText,
  size = 'md',
  className,
}: AvatarProps) {
  const sizeClass = sizeClasses[size];

  // Get initials from fallback text (first 2 characters)
  const initials = fallbackText
    ? fallbackText
        .split(' ')
        .map((n) => n[0])
        .join('')
        .toUpperCase()
        .slice(0, 2)
    : null;

  return (
    <div
      className={cn(
        'relative inline-flex items-center justify-center overflow-hidden rounded-full border border-gray-200 bg-gray-100',
        sizeClass,
        className
      )}
    >
      {src ? (
        <img
          src={src}
          alt={alt}
          className="h-full w-full object-cover"
          onError={(e) => {
            // Hide image on error and show fallback
            e.currentTarget.style.display = 'none';
          }}
        />
      ) : initials ? (
        <span className="font-medium text-gray-600">{initials}</span>
      ) : (
        <User className="h-1/2 w-1/2 text-gray-400" />
      )}
    </div>
  );
}
