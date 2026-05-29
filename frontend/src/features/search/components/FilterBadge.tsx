/**
 * FilterBadge Component
 *
 * Removable badge displaying an active filter
 * Shows category:value with X button to remove
 *
 * Feature: 003-advanced-search-filters
 */

import { X } from '@shared/icons';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';

export interface FilterBadgeProps {
  /** Filter category (e.g., "Model", "Language") */
  category: string;
  /** Filter value (e.g., "GPT-4", "Python") */
  value: string;
  /** Callback when remove button is clicked */
  onRemove: () => void;
}

export function FilterBadge({ category, value, onRemove }: FilterBadgeProps) {
  return (
    <Badge
      variant="secondary"
      className="pl-3 pr-1 py-1 flex items-center gap-2 text-sm animate-in fade-in slide-in-from-left-2 duration-200"
    >
      <span className="font-medium">{category}:</span>
      <span>{value}</span>
      <Button
        variant="ghost"
        size="icon"
        className="h-4 w-4 p-0 hover:bg-destructive hover:text-destructive-foreground rounded-full transition-colors duration-150"
        onClick={onRemove}
        aria-label={`Remove ${category}: ${value} filter`}
      >
        <X className="h-3 w-3" />
      </Button>
    </Badge>
  );
}
