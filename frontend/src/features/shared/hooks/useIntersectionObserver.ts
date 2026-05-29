import { useCallback, useEffect, useRef } from 'react';

/**
 * Options for configuring the Intersection Observer
 * Extends native IntersectionObserverInit with documented defaults
 */
export interface IntersectionObserverOptions extends IntersectionObserverInit {
  /**
   * Margin around the root element (default: '100px')
   * Positive values trigger callback before element enters viewport
   */
  rootMargin?: string;

  /**
   * Threshold at which to trigger callback (default: 0.1)
   * Value between 0 and 1 representing percentage of visibility
   */
  threshold?: number | number[];
}

/**
 * Custom hook that wraps the Intersection Observer API for detecting when an element enters the viewport
 *
 * @param callback - Function to call when the target element intersects with the viewport
 * @param options - Configuration options for the Intersection Observer
 * @param options.rootMargin - Margin around the root (default: '100px' - triggers 100px before element enters viewport)
 * @param options.threshold - Percentage of visibility required to trigger (default: 0.1)
 * @returns React ref to attach to the target element
 *
 * @example
 * ```tsx
 * function InfiniteScrollList() {
 *   const loadMoreRef = useIntersectionObserver(
 *     () => {
 *       console.log('Load more items!');
 *     },
 *     { rootMargin: '100px', threshold: 0.1 }
 *   );
 *
 *   return (
 *     <div>
 *       {items.map(item => <Item key={item.id} {...item} />)}
 *       <div ref={loadMoreRef}>Loading trigger</div>
 *     </div>
 *   );
 * }
 * ```
 */
export function useIntersectionObserver(
  callback: () => void,
  options: IntersectionObserverOptions = {}
) {
  const observerRef = useRef<IntersectionObserver | null>(null);
  const targetRef = useRef<HTMLDivElement | null>(null);

  // Memoize callback to prevent observer recreation on every render
  const stableCallback = useCallback(callback, [callback]);

  useEffect(() => {
    // Default options: trigger 100px before element enters viewport, at 10% visibility
    const observerOptions: IntersectionObserverInit = {
      root: options.root ?? null,
      rootMargin: options.rootMargin ?? '100px',
      threshold: options.threshold ?? 0.1,
    };

    // Create IntersectionObserver instance
    observerRef.current = new IntersectionObserver((entries) => {
      entries.forEach((entry) => {
        // Trigger callback when element intersects (enters viewport)
        if (entry.isIntersecting) {
          stableCallback();
        }
      });
    }, observerOptions);

    // Start observing target element if it exists
    const currentTarget = targetRef.current;
    if (currentTarget) {
      observerRef.current.observe(currentTarget);
    }

    // Cleanup: disconnect observer on unmount
    return () => {
      if (observerRef.current) {
        observerRef.current.disconnect();
      }
    };
  }, [stableCallback, options.root, options.rootMargin, options.threshold]);

  return targetRef;
}
