import { useEffect, useRef, useState } from 'react';
import { cn } from '../lib/utils';

interface LazyImageProps extends React.ImgHTMLAttributes<HTMLImageElement> {
  src: string;
  alt: string;
  className?: string;
  placeholderClassName?: string;
  threshold?: number; // Viewport threshold in pixels
  onLoad?: () => void;
  onError?: () => void;
  fallback?: React.ReactNode;
}

/**
 * LazyImage Component
 *
 * Implements lazy loading for images using Intersection Observer API.
 * Only loads images when they're about to enter the viewport, improving
 * initial page load time and reducing bandwidth consumption.
 *
 * @example
 * ```tsx
 * <LazyImage
 *   src="/api/users/avatar/123.jpg"
 *   alt="User avatar"
 *   className="h-10 w-10 rounded-full"
 *   fallback={<UserCircle className="h-10 w-10 text-muted-foreground" />}
 * />
 * ```
 */
export function LazyImage({
  src,
  alt,
  className,
  placeholderClassName,
  threshold = 200,
  onLoad,
  onError,
  fallback,
  ...props
}: LazyImageProps) {
  const [isLoaded, setIsLoaded] = useState(false);
  const [hasError, setHasError] = useState(false);
  const [isInView, setIsInView] = useState(false);
  const imgRef = useRef<HTMLImageElement>(null);

  useEffect(() => {
    if (!imgRef.current) return;

    // Create Intersection Observer to detect when image enters viewport
    const observer = new IntersectionObserver(
      ([entry]) => {
        if (entry.isIntersecting) {
          setIsInView(true);
          observer.disconnect(); // Stop observing after first intersection
        }
      },
      {
        rootMargin: `${threshold}px`, // Start loading N pixels before entering viewport
      }
    );

    observer.observe(imgRef.current);

    // Cleanup observer on unmount
    return () => {
      observer.disconnect();
    };
  }, [threshold]);

  const handleLoad = () => {
    setIsLoaded(true);
    onLoad?.();
  };

  const handleError = () => {
    setHasError(true);
    onError?.();
  };

  // Show custom fallback if provided
  if (hasError && fallback) {
    return <>{fallback}</>;
  }

  // Show default error state
  if (hasError) {
    return (
      <div
        className={cn(
          'flex items-center justify-center bg-muted text-muted-foreground rounded',
          className
        )}
        role="img"
        aria-label={alt}
      >
        <span className="text-sm">Failed to load</span>
      </div>
    );
  }

  return (
    <div className="relative inline-block">
      {/* Loading skeleton - shown while image is loading */}
      {!isLoaded && (
        <div
          className={cn('absolute inset-0 animate-pulse bg-muted rounded', placeholderClassName)}
          aria-hidden="true"
        />
      )}

      {/* Actual image - only loads when in viewport */}
      <img
        ref={imgRef}
        src={isInView ? src : undefined}
        alt={alt}
        className={cn(
          'transition-opacity duration-300',
          isLoaded ? 'opacity-100' : 'opacity-0',
          className
        )}
        onLoad={handleLoad}
        onError={handleError}
        loading="lazy" // Native browser lazy loading as fallback
        {...props}
      />
    </div>
  );
}
