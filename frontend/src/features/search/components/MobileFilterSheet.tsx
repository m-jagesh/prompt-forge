/**
 * MobileFilterSheet Component
 *
 * Bottom sheet containing FilterPanel for mobile devices
 * Uses shadcn/ui Sheet component with mobile-optimized UX
 *
 * Feature: 003-advanced-search-filters
 * Phase: 8 - Mobile Responsive UI
 */

import { SearchFilters } from '@shared/types';
import { Sheet, SheetContent, SheetDescription, SheetHeader, SheetTitle } from '@shared/ui/sheet';
import { FilterPanel } from './FilterPanel';

export interface MobileFilterSheetProps {
  /** Whether the sheet is open */
  open: boolean;
  /** Callback when sheet open state changes */
  onOpenChange: (open: boolean) => void;
  /** Current active filters */
  activeFilters: SearchFilters;
  /** Callback when filters change */
  onFiltersChange: (filters: SearchFilters) => void;
  /** Whether to show warning banner */
  showWarning?: boolean;
}

export function MobileFilterSheet({
  open,
  onOpenChange,
  activeFilters,
  onFiltersChange,
  showWarning = false,
}: MobileFilterSheetProps) {
  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent side="bottom" className="h-[85vh] overflow-y-auto">
        <SheetHeader className="mb-6">
          <SheetTitle>Filter Prompts</SheetTitle>
          <SheetDescription>Select filters to narrow down your search results</SheetDescription>
        </SheetHeader>

        <FilterPanel
          activeFilters={activeFilters}
          onFiltersChange={onFiltersChange}
          showWarning={showWarning}
        />
      </SheetContent>
    </Sheet>
  );
}
