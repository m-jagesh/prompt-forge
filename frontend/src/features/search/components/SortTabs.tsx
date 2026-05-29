import { SORT_OPTIONS } from '@shared/lib/constants';
import { SortMode } from '@shared/types';
import { Tabs, TabsList, TabsTrigger } from '@shared/ui/tabs';

interface SortTabsProps {
  value: SortMode;
  onChange: (mode: SortMode) => void;
}

/**
 * SortTabs component displays quick sort options as horizontal tabs
 * Shows primary sort modes based on SORT_OPTIONS.inTabs configuration
 *
 * @param value - Currently selected sort mode
 * @param onChange - Callback when sort mode changes
 *
 * @example
 * ```tsx
 * <SortTabs
 *   value={sortMode}
 *   onChange={setSortMode}
 * />
 * ```
 */
export function SortTabs({ value, onChange }: SortTabsProps) {
  // Filter to only show tabs
  const tabOptions = SORT_OPTIONS.filter((opt) => opt.inTabs);

  // Determine grid columns based on tab count
  const gridColsClass =
    {
      2: 'grid-cols-2',
      3: 'grid-cols-3',
      4: 'grid-cols-4',
      5: 'grid-cols-5',
      6: 'grid-cols-6',
    }[tabOptions.length] || 'grid-cols-4';

  return (
    <Tabs value={value} onValueChange={(val) => onChange(val as SortMode)}>
      <TabsList className={`grid w-full ${gridColsClass}`}>
        {tabOptions.map((option) => {
          const Icon = option.icon;
          return (
            <TabsTrigger
              key={option.id}
              value={option.id}
              className="flex items-center gap-1.5 text-xs sm:text-sm px-2 sm:px-4"
            >
              <Icon className="h-3.5 w-3.5 sm:h-4 sm:w-4 flex-shrink-0" />
              <span className="hidden md:inline truncate">{option.label}</span>
              <span className="md:hidden truncate">{option.label.split(' ')[0]}</span>
            </TabsTrigger>
          );
        })}
      </TabsList>
    </Tabs>
  );
}
