import { Skeleton } from '@shared/ui/skeleton';

/**
 * Loading skeleton for the prompt list
 * Shows 10 skeleton items matching the PromptListItem layout
 */
export function PromptListSkeleton() {
  return (
    <div className="divide-y divide-border/30">
      {Array.from({ length: 10 }).map((_, i) => (
        <div key={i} className="py-6 px-6" data-testid="prompt-skeleton">
          {/* Metadata row (type, rating, stats) */}
          <div className="flex items-center gap-4 mb-2">
            <Skeleton className="h-5 w-16" /> {/* Type badge */}
            <Skeleton className="h-5 w-24" /> {/* Rating */}
            <Skeleton className="h-5 w-32" /> {/* Stats */}
          </div>

          {/* Title */}
          <Skeleton className="h-6 w-3/4 mb-2" />

          {/* Description */}
          <Skeleton className="h-4 w-full mb-1" />
          <Skeleton className="h-4 w-5/6 mb-3" />

          {/* Footer (tags, actions) */}
          <div className="flex items-center gap-3">
            <Skeleton className="h-4 w-20" />
            <Skeleton className="h-4 w-20" />
            <Skeleton className="h-4 w-20" />
          </div>
        </div>
      ))}
    </div>
  );
}
