/**
 * MetadataSelect Component
 *
 * Reusable select component for metadata fields with:
 * - Loading skeleton state
 * - Error state with retry button
 * - Search/filter functionality
 * - Badge display for selected item
 * - Support for archived metadata (in edit forms)
 */

import { AlertCircle, Check, ChevronDown, RefreshCw, Search, X } from '@shared/icons';
import { cn } from '@shared/lib/utils';
import { Alert, AlertDescription, AlertTitle } from '@shared/ui/alert';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { ScrollArea } from '@shared/ui/scroll-area';
import { Skeleton } from '@shared/ui/skeleton';
import { Tooltip, TooltipContent, TooltipProvider, TooltipTrigger } from '@shared/ui/tooltip';
import { useState } from 'react';

export interface MetadataOption {
  name: string;
  displayName: string;
  icon?: string;
  isArchived?: boolean;
}

export interface MetadataSelectProps {
  label: string;
  value: string;
  onChange: (value: string) => void;
  options: MetadataOption[];
  isLoading?: boolean;
  error?: Error | null;
  onRetry?: () => void;
  placeholder?: string;
  required?: boolean;
  disabled?: boolean;
  className?: string;
  showArchivedOptions?: boolean; // For edit forms, show current archived value
  currentArchivedValue?: string; // If current value is archived, show it
}

/**
 * Select component for metadata fields with loading and error states
 *
 * @example
 * ```tsx
 * const { data: promptTypes, isLoading, error, refetch } = usePromptTypesConfig();
 *
 * <MetadataSelect
 *   label="Prompt Type"
 *   value={promptType}
 *   onChange={setPromptType}
 *   options={promptTypes?.map(t => ({
 *     name: t.name,
 *     displayName: t.displayName,
 *     icon: t.icon
 *   })) || []}
 *   isLoading={isLoading}
 *   error={error}
 *   onRetry={refetch}
 *   placeholder="Select a type"
 *   required
 * />
 * ```
 */
export function MetadataSelect({
  label,
  value,
  onChange,
  options,
  isLoading = false,
  error = null,
  onRetry,
  placeholder = 'Search and select...',
  required = false,
  disabled = false,
  className,
  showArchivedOptions = false,
  currentArchivedValue,
}: MetadataSelectProps) {
  const [searchQuery, setSearchQuery] = useState('');
  const [isOpen, setIsOpen] = useState(false);

  const handleSelect = (optionName: string) => {
    onChange(optionName);
    setIsOpen(false);
    setSearchQuery('');
  };

  const handleClear = () => {
    onChange('');
    setSearchQuery('');
  };

  // Show loading skeleton
  if (isLoading) {
    return (
      <div className={cn('space-y-2', className)}>
        <Skeleton className="h-4 w-24" /> {/* Label */}
        <Skeleton className="h-10 w-full" /> {/* Input */}
      </div>
    );
  }

  // Show error state with retry
  if (error && onRetry) {
    return (
      <div className={cn('space-y-2', className)}>
        <Label>{label}</Label>
        <Alert variant="destructive">
          <AlertCircle className="h-4 w-4" />
          <AlertTitle>Error loading options</AlertTitle>
          <AlertDescription className="flex items-center gap-2 mt-2">
            <span className="flex-1">Failed to load {label.toLowerCase()}.</span>
            <Button variant="outline" size="sm" onClick={onRetry}>
              <RefreshCw className="h-3 w-3 mr-1" />
              Retry
            </Button>
          </AlertDescription>
        </Alert>
      </div>
    );
  }

  // Prepare options list
  const optionsList: MetadataOption[] = [...options];

  // If editing and current value is archived, add it to the list
  if (showArchivedOptions && currentArchivedValue) {
    const isCurrentArchived = !options.some((opt) => opt.name === currentArchivedValue);
    if (isCurrentArchived) {
      optionsList.push({
        name: currentArchivedValue,
        displayName: currentArchivedValue,
        isArchived: true,
      });
    }
  }

  // Filter options based on search query
  const filteredOptions = optionsList.filter((option) =>
    option.displayName.toLowerCase().includes(searchQuery.toLowerCase())
  );

  // Get selected option for display
  const selectedOption = optionsList.find((opt) => opt.name === value);

  return (
    <div className={cn('space-y-3', className)}>
      <Label>
        {label}
        {required && <span className="text-destructive ml-1">*</span>}
      </Label>

      {/* Search Input with Dropdown */}
      <div className="relative">
        <div className="relative">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
          <Input
            placeholder={selectedOption ? selectedOption.displayName : placeholder}
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            onFocus={() => setIsOpen(true)}
            onBlur={() => setTimeout(() => setIsOpen(false), 200)}
            className="pl-9 pr-9"
            disabled={disabled}
          />
          <ChevronDown className="absolute right-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
        </div>

        {/* Dropdown Options */}
        {isOpen && filteredOptions.length > 0 && (
          <div className="absolute z-50 w-full mt-1 bg-popover border rounded-md shadow-md">
            <ScrollArea className="h-[300px] max-h-[calc(100vh-16rem)]">
              <div className="p-2 space-y-1">
                {filteredOptions.map((option) => {
                  const isSelected = value === option.name;
                  return (
                    <button
                      key={option.name}
                      type="button"
                      className={cn(
                        'w-full flex items-center gap-2 px-3 py-2 text-sm rounded-sm hover:bg-accent transition-colors',
                        isSelected && 'bg-accent'
                      )}
                      onMouseDown={(e) => {
                        e.preventDefault();
                        handleSelect(option.name);
                      }}
                      disabled={disabled}
                    >
                      {option.icon && <span className="text-base">{option.icon}</span>}
                      <span className="flex-1 text-left">{option.displayName}</span>
                      {isSelected && <Check className="h-4 w-4 text-primary" />}
                      {option.isArchived && (
                        <Badge variant="secondary" className="text-xs">
                          Archived
                        </Badge>
                      )}
                    </button>
                  );
                })}
              </div>
            </ScrollArea>
          </div>
        )}
      </div>

      {/* Selected Item as Badge */}
      {selectedOption && (
        <div className="flex items-center gap-2">
          <Badge
            variant={selectedOption.isArchived ? 'secondary' : 'default'}
            className="gap-1 pl-2 pr-1 py-1 text-sm"
          >
            {selectedOption.icon && <span>{selectedOption.icon}</span>}
            <span>{selectedOption.displayName}</span>
            {selectedOption.isArchived && (
              <TooltipProvider>
                <Tooltip>
                  <TooltipTrigger asChild>
                    <span className="text-xs opacity-70">(Archived)</span>
                  </TooltipTrigger>
                  <TooltipContent>
                    <p className="text-xs max-w-xs">
                      This option is no longer active but was used when this prompt was created.
                    </p>
                  </TooltipContent>
                </Tooltip>
              </TooltipProvider>
            )}
            <button
              type="button"
              onClick={handleClear}
              className="ml-1 hover:text-destructive transition-colors"
              disabled={disabled}
            >
              <X className="h-3 w-3" />
            </button>
          </Badge>
        </div>
      )}
    </div>
  );
}
