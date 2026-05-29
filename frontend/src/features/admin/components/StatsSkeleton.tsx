/**
 * StatsSkeleton Component
 * Loading skeleton for Dashboard page
 */

import { Card, CardContent, CardHeader } from '@shared/ui/card';
import { Skeleton } from '@shared/ui/skeleton';

/**
 * StatsSkeleton - Loading skeleton matching Dashboard layout
 * Shows 4 sections with 4, 4, 4, and 3 cards respectively
 */
export function StatsSkeleton() {
  // Helper to render a single skeleton card
  const SkeletonCard = () => (
    <Card>
      <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
        <Skeleton className="h-4 w-24" />
        <Skeleton className="h-8 w-8 rounded-lg" />
      </CardHeader>
      <CardContent>
        <Skeleton className="h-8 w-16 mb-1" />
        <Skeleton className="h-3 w-32 mt-1" />
      </CardContent>
    </Card>
  );

  return (
    <div className="space-y-6">
      {/* Users Section */}
      <div className="space-y-3">
        <Skeleton className="h-6 w-16" />
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          {[1, 2, 3, 4].map((i) => (
            <SkeletonCard key={`users-${i}`} />
          ))}
        </div>
      </div>

      {/* Content Section */}
      <div className="space-y-3">
        <Skeleton className="h-6 w-20" />
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          {[1, 2, 3, 4].map((i) => (
            <SkeletonCard key={`content-${i}`} />
          ))}
        </div>
      </div>

      {/* Moderation Section */}
      <div className="space-y-3">
        <Skeleton className="h-6 w-28" />
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          {[1, 2, 3, 4].map((i) => (
            <SkeletonCard key={`moderation-${i}`} />
          ))}
        </div>
      </div>

      {/* Activity Section */}
      <div className="space-y-3">
        <Skeleton className="h-6 w-32" />
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {[1, 2, 3].map((i) => (
            <SkeletonCard key={`activity-${i}`} />
          ))}
        </div>
      </div>
    </div>
  );
}
