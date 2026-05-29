/**
 * FilterPanel Component
 *
 * Main filter UI container with 3 filter categories
 * Desktop: Sidebar layout
 * Mobile: Reused inside MobileFilterSheet
 *
 * Feature: 003-advanced-search-filters
 */

import { useFilterOptions } from '@features/search/hooks/useFilterOptions';
import { usePromptTypesConfig } from '@shared/hooks/useMetadataConfig';
import type { SearchFilters } from '@shared/types';
import { Button } from '@shared/ui/button';
import { Label } from '@shared/ui/label';
import { RadioGroup, RadioGroupItem } from '@shared/ui/radio-group';
import { Separator } from '@shared/ui/separator';
import { Skeleton } from '@shared/ui/skeleton';

export interface FilterPanelProps {
  /** Currently active filters */
  activeFilters: SearchFilters;
  /** Callback when filters change */
  onFiltersChange: (filters: SearchFilters) => void;
  /** Show warning banner for API failure */
  showWarning?: boolean;
}

export function FilterPanel({
  activeFilters,
  onFiltersChange,
  showWarning = false,
}: FilterPanelProps) {
  const { data: filterOptions, isLoading, isError } = useFilterOptions();

  // Dynamic prompt types configuration (only active types for filters)
  const {
    data: promptTypes,
    isLoading: promptTypesLoading,
    error: promptTypesError,
  } = usePromptTypesConfig();

  const handleClearAll = () => {
    onFiltersChange({
      promptType: undefined,
      targetModels: [],
      languages: [],
      useCaseTags: [],
    });
  };

  const hasActiveFilters =
    activeFilters.promptType !== undefined ||
    activeFilters.targetModels.length > 0 ||
    activeFilters.languages.length > 0 ||
    activeFilters.useCaseTags.length > 0;

  if (isLoading || promptTypesLoading) {
    return (
      <div className="space-y-6">
        <Skeleton className="h-6 w-32" />
        <Skeleton className="h-40 w-full" />
        <Skeleton className="h-40 w-full" />
        <Skeleton className="h-40 w-full" />
      </div>
    );
  }

  if ((isError || !filterOptions) && (promptTypesError || !promptTypes)) {
    return (
      <div className="space-y-4">
        <p className="text-sm text-muted-foreground">
          Unable to load filter options. Using defaults.
        </p>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Warning banner for API failure */}
      {showWarning && (
        <div className="bg-warning/10 border border-warning/20 rounded-md p-3">
          <p className="text-xs text-warning-foreground">
            ⚠️ Filter options may be incomplete. Some filters unavailable.
          </p>
        </div>
      )}

      {/* Header with Clear All */}
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-semibold text-foreground">Filters</h2>
        {hasActiveFilters && (
          <Button variant="ghost" size="sm" onClick={handleClearAll} className="text-xs">
            Clear All
          </Button>
        )}
      </div>

      <Separator />

      {/* Prompt Type Filter (Single Selection) */}
      <div className="space-y-3">
        <h3 className="text-sm font-medium text-foreground">Prompt Type</h3>
        <RadioGroup
          value={activeFilters.promptType || 'all'}
          onValueChange={(value) =>
            onFiltersChange({
              ...activeFilters,
              promptType: value === 'all' ? undefined : value,
            })
          }
        >
          {/* All Types Option */}
          <div className="flex items-center space-x-2">
            <RadioGroupItem value="all" id="type-all" />
            <Label htmlFor="type-all" className="text-sm font-normal cursor-pointer">
              All Types
            </Label>
          </div>

          {/* Individual Prompt Types (Only Active Types) */}
          {promptTypes?.map((type) => (
            <div key={type.name} className="flex items-center space-x-2">
              <RadioGroupItem value={type.name} id={`type-${type.name}`} />
              <Label
                htmlFor={`type-${type.name}`}
                className="text-sm font-normal cursor-pointer flex items-center gap-2"
              >
                <span>{type.icon}</span>
                <span>{type.displayName}</span>
              </Label>
            </div>
          ))}
        </RadioGroup>
      </div>
    </div>
  );
}
