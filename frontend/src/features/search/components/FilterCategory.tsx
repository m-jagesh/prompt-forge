/**
 * FilterCategory Component
 *
 * Reusable checkbox list for a single filter category
 * Used for Models, Languages, and Use Case Tags
 *
 * Feature: 003-advanced-search-filters
 * Performance: Optimized with React.memo to prevent unnecessary re-renders
 */

import { memo } from 'react';
import { Checkbox } from '@shared/ui/checkbox';
import { Label } from '@shared/ui/label';

export interface FilterCategoryProps {
  /** Category title (e.g., "Target AI Models") */
  title: string;
  /** Available options to display */
  options: string[];
  /** Currently selected values */
  selectedValues: string[];
  /** Callback when selection changes */
  onSelectionChange: (selected: string[]) => void;
  /** Optional: Show count badge next to each option */
  showCounts?: boolean;
  /** Optional: Option counts map */
  counts?: Record<string, number>;
}

function FilterCategoryComponent({
  title,
  options,
  selectedValues,
  onSelectionChange,
  showCounts = false,
  counts = {},
}: FilterCategoryProps) {
  const handleCheckboxChange = (option: string, checked: boolean) => {
    if (checked) {
      // Add to selection
      onSelectionChange([...selectedValues, option]);
    } else {
      // Remove from selection
      onSelectionChange(selectedValues.filter((v) => v !== option));
    }
  };

  // Sort options alphabetically (case-insensitive)
  const sortedOptions = [...options].sort((a, b) => a.toLowerCase().localeCompare(b.toLowerCase()));

  // Filter out options with zero results if counts are provided
  const visibleOptions =
    showCounts && counts
      ? sortedOptions.filter((option) => (counts[option] || 0) > 0)
      : sortedOptions;

  if (visibleOptions.length === 0) {
    return null; // Hide category if no options available
  }

  return (
    <div className="space-y-3">
      <h3 className="text-sm font-semibold text-foreground">{title}</h3>
      <div className="space-y-2">
        {visibleOptions.map((option) => {
          const isChecked = selectedValues.includes(option);
          const count = counts[option];

          return (
            <div key={option} className="flex items-center space-x-2">
              <Checkbox
                id={`filter-${title}-${option}`}
                checked={isChecked}
                onCheckedChange={(checked) => handleCheckboxChange(option, checked as boolean)}
                aria-label={`Filter by ${option}`}
              />
              <Label
                htmlFor={`filter-${title}-${option}`}
                className="text-sm font-normal cursor-pointer flex items-center gap-2"
              >
                <span>{option}</span>
                {showCounts && count !== undefined && (
                  <span className="text-xs text-muted-foreground">({count})</span>
                )}
              </Label>
            </div>
          );
        })}
      </div>
    </div>
  );
}

// Export memoized component to prevent unnecessary re-renders
export const FilterCategory = memo(FilterCategoryComponent);
