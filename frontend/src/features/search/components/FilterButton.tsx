/**
 * FilterButton Component
 *
 * Mobile filter toggle button with active filter count badge
 * Triggers the mobile filter sheet to open
 *
 * Feature: 003-advanced-search-filters
 * Phase: 8 - Mobile Responsive UI
 */

import { SlidersHorizontal } from '@shared/icons';
import { Button } from '@shared/ui/button';
import { Badge } from '@shared/ui/badge';

export interface FilterButtonProps {
  /** Number of active filters */
  activeFilterCount: number;
  /** Callback when button is clicked */
  onClick: () => void;
  /** Additional CSS classes */
  className?: string;
}

export function FilterButton({ activeFilterCount, onClick, className = '' }: FilterButtonProps) {
  return (
    <Button
      variant="outline"
      size="default"
      onClick={onClick}
      className={`gap-2 ${className}`}
      aria-label={`Open filters${activeFilterCount > 0 ? ` (${activeFilterCount} active)` : ''}`}
    >
      <SlidersHorizontal className="h-4 w-4" />
      <span>Filters</span>
      {activeFilterCount > 0 && (
        <Badge
          variant="secondary"
          className="ml-1 px-2 py-0 h-5 min-w-[20px] flex items-center justify-center"
        >
          {activeFilterCount}
        </Badge>
      )}
    </Button>
  );
}
