/**
 * ModeratorTable Component
 * Table displaying moderators with activity metrics
 */

import type { ModeratorListItemResponse } from '@core/api/types.generated';
import { Badge } from '@shared/ui/badge';
import { Skeleton } from '@shared/ui/skeleton';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { format, formatDistanceToNow } from 'date-fns';
import { Shield } from '@shared/icons';

export interface ModeratorTableProps {
  /** List of moderators to display */
  moderators: ModeratorListItemResponse[];
  /** Whether data is loading */
  isLoading: boolean;
}

/**
 * ModeratorTable - Displays moderators with activity metrics in a table
 *
 * Columns:
 * - Name: Moderator username
 * - Email: Moderator email
 * - Assigned: Date when moderator role was assigned
 * - Flags Reviewed: Count of flags reviewed in last 30 days
 * - Action Breakdown: Hide/Unhide/Dismiss action counts
 * - Last Active: Relative time since last moderation activity
 */
export function ModeratorTable({ moderators, isLoading }: ModeratorTableProps) {
  // Format date helper
  const formatDate = (dateStr: string) => {
    try {
      return format(new Date(dateStr), 'MMM dd, yyyy');
    } catch {
      return 'Invalid date';
    }
  };

  // Format last active helper
  const formatLastActive = (dateStr?: string) => {
    if (!dateStr) return 'Never active';
    try {
      return formatDistanceToNow(new Date(dateStr), { addSuffix: true });
    } catch {
      return 'Invalid date';
    }
  };

  // Loading skeleton
  if (isLoading) {
    return (
      <div className="border border-border/50 rounded-lg overflow-hidden bg-muted/20">
        <Table>
          <TableHeader>
            <TableRow className="bg-muted/50 hover:bg-muted/50">
              <TableHead className="font-semibold">Name</TableHead>
              <TableHead className="font-semibold">Email</TableHead>
              <TableHead className="font-semibold">Assigned</TableHead>
              <TableHead className="font-semibold">Flags Reviewed</TableHead>
              <TableHead className="font-semibold">Action Breakdown</TableHead>
              <TableHead className="font-semibold">Last Active</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {[...Array(5)].map((_, i) => (
              <TableRow key={i}>
                <TableCell>
                  <Skeleton className="h-4 w-32" />
                </TableCell>
                <TableCell>
                  <Skeleton className="h-4 w-48" />
                </TableCell>
                <TableCell>
                  <Skeleton className="h-4 w-24" />
                </TableCell>
                <TableCell>
                  <Skeleton className="h-4 w-12" />
                </TableCell>
                <TableCell>
                  <Skeleton className="h-4 w-40" />
                </TableCell>
                <TableCell>
                  <Skeleton className="h-4 w-32" />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </div>
    );
  }

  // Empty state
  if (moderators.length === 0) {
    return (
      <div className="flex flex-col items-center justify-center py-12 border border-border/50 rounded-lg bg-muted/20">
        <Shield className="h-12 w-12 text-muted-foreground/20 mb-4" />
        <p className="text-muted-foreground">No moderators found matching your search</p>
      </div>
    );
  }

  return (
    <div className="border border-border/50 rounded-lg overflow-hidden bg-muted/20">
      <Table>
        <TableHeader>
          <TableRow className="bg-muted/50 hover:bg-muted/50">
            <TableHead className="font-semibold">Name</TableHead>
            <TableHead className="font-semibold">Email</TableHead>
            <TableHead className="font-semibold">Assigned</TableHead>
            <TableHead className="font-semibold">Flags Reviewed</TableHead>
            <TableHead className="font-semibold">Action Breakdown</TableHead>
            <TableHead className="font-semibold">Last Active</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {moderators.map((moderator) => (
            <TableRow key={moderator.userId} className="hover:bg-muted/40 transition-colors">
              {/* Name Column */}
              <TableCell className="font-medium">
                <div className="flex items-center gap-2">
                  <Shield className="h-4 w-4 text-blue-600" />
                  {moderator.userName}
                </div>
              </TableCell>

              {/* Email Column */}
              <TableCell className="text-muted-foreground">{moderator.email}</TableCell>

              {/* Assigned Date Column */}
              <TableCell className="text-sm">{formatDate(moderator.assignedDate)}</TableCell>

              {/* Flags Reviewed Column */}
              <TableCell>
                <div className="flex items-center justify-center">
                  <Badge variant="secondary" className="font-mono">
                    {moderator.flagsReviewed}
                  </Badge>
                </div>
              </TableCell>

              {/* Action Breakdown Column */}
              <TableCell>
                <div className="flex gap-2 flex-wrap">
                  <Badge variant="outline" className="text-xs">
                    Hide: {moderator.actionsHide}
                  </Badge>
                  <Badge variant="outline" className="text-xs">
                    Unhide: {moderator.actionsUnhide}
                  </Badge>
                  <Badge variant="outline" className="text-xs">
                    Dismiss: {moderator.actionsDismiss}
                  </Badge>
                </div>
              </TableCell>

              {/* Last Active Column */}
              <TableCell className="text-sm text-muted-foreground">
                {formatLastActive(moderator.lastActiveDate ?? undefined)}
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </div>
  );
}
