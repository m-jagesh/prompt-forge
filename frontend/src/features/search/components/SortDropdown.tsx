import { SORT_OPTIONS } from '@shared/lib/constants';
import { SortMode } from '@shared/types';
import { Button } from '@shared/ui/button';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@shared/ui/dropdown-menu';
import { Check, ChevronDown } from '@shared/icons';

interface SortDropdownProps {
  value: SortMode;
  onChange: (mode: SortMode) => void;
}

/**
 * SortDropdown component provides access to all 6 sort options
 * Shows current selection with checkmark indicator
 *
 * @param value - Currently selected sort mode
 * @param onChange - Callback when sort mode changes
 *
 * @example
 * ```tsx
 * <SortDropdown
 *   value={sortMode}
 *   onChange={setSortMode}
 * />
 * ```
 */
export function SortDropdown({ value, onChange }: SortDropdownProps) {
  const currentOption = SORT_OPTIONS.find((opt) => opt.id === value);

  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button variant="outline" className="gap-2 w-full sm:w-auto">
          {currentOption?.icon && <currentOption.icon className="h-4 w-4" />}
          <span>Sort: {currentOption?.label || 'Recent'}</span>
          <ChevronDown className="h-4 w-4 opacity-50" />
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end" className="w-56">
        {SORT_OPTIONS.map((option) => {
          const Icon = option.icon;
          const isSelected = option.id === value;

          return (
            <DropdownMenuItem
              key={option.id}
              onClick={() => onChange(option.id as SortMode)}
              className="flex items-center gap-3 cursor-pointer"
            >
              <Icon className="h-4 w-4" />
              <div className="flex-1">
                <div className="font-medium">{option.label}</div>
                <div className="text-xs text-muted-foreground">{option.description}</div>
              </div>
              {isSelected && <Check className="h-4 w-4" />}
            </DropdownMenuItem>
          );
        })}
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
