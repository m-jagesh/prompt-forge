/**
 * DateRangePicker Component
 * Date range selector with presets for analytics
 */

import { cn } from '@shared/lib/utils';
import { Button } from '@shared/ui/button';
import { Calendar } from '@shared/ui/calendar';
import { Popover, PopoverContent, PopoverTrigger } from '@shared/ui/popover';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { format, subDays } from 'date-fns';
import { CalendarIcon } from '@shared/icons';
import { useState } from 'react';
import type { DateRange } from 'react-day-picker';

export interface DateRangePickerProps {
  /** Current date range */
  dateRange: DateRange | undefined;
  /** Callback when date range changes */
  onDateRangeChange: (range: DateRange | undefined) => void;
  /** Optional className */
  className?: string;
}

// Preset date ranges
const presets = [
  { label: 'Last 7 days', days: 7 },
  { label: 'Last 30 days', days: 30 },
  { label: 'Last 90 days', days: 90 },
] as const;

/**
 * DateRangePicker - Allows selecting a date range with presets or custom selection
 */
export function DateRangePicker({ dateRange, onDateRangeChange, className }: DateRangePickerProps) {
  const [selectedPreset, setSelectedPreset] = useState<string>('30');

  // Handle preset selection
  const handlePresetChange = (value: string) => {
    setSelectedPreset(value);
    const days = parseInt(value, 10);
    const end = new Date();
    const start = subDays(end, days);
    onDateRangeChange({ from: start, to: end });
  };

  // Handle custom date range selection
  const handleCustomSelect = (range: DateRange | undefined) => {
    setSelectedPreset('custom');
    onDateRangeChange(range);
  };

  // Format date range for display
  const formatDateRange = () => {
    if (!dateRange?.from) return 'Select date range';
    if (!dateRange.to) return format(dateRange.from, 'MMM dd, yyyy');
    return `${format(dateRange.from, 'MMM dd, yyyy')} - ${format(dateRange.to, 'MMM dd, yyyy')}`;
  };

  return (
    <div className={cn('flex items-center gap-2', className)}>
      {/* Preset Selector */}
      <Select value={selectedPreset} onValueChange={handlePresetChange}>
        <SelectTrigger className="w-[150px]">
          <SelectValue placeholder="Select period" />
        </SelectTrigger>
        <SelectContent>
          {presets.map((preset) => (
            <SelectItem key={preset.days} value={preset.days.toString()}>
              {preset.label}
            </SelectItem>
          ))}
          <SelectItem value="custom">Custom range</SelectItem>
        </SelectContent>
      </Select>

      {/* Calendar Popover */}
      <Popover>
        <PopoverTrigger asChild>
          <Button
            variant="outline"
            className={cn(
              'justify-start text-left font-normal',
              !dateRange && 'text-muted-foreground'
            )}
          >
            <CalendarIcon className="mr-2 h-4 w-4" />
            {formatDateRange()}
          </Button>
        </PopoverTrigger>
        <PopoverContent className="w-auto p-0" align="start">
          <Calendar
            mode="range"
            selected={dateRange}
            onSelect={handleCustomSelect}
            numberOfMonths={2}
            defaultMonth={dateRange?.from}
            disabled={(date) => date > new Date() || date < subDays(new Date(), 365)}
          />
        </PopoverContent>
      </Popover>
    </div>
  );
}
