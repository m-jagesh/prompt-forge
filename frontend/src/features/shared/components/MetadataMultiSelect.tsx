/**
 * MetadataMultiSelect Component
 *
 * Reusable multi-select component for metadata fields with:
 * - Loading skeleton state
 * - Error state with retry button
 * - Search/filter functionality
 * - Badge-based selected items display
 * - Support for archived metadata (in edit forms)
 */

import { AlertCircle, Check, RefreshCw, Search, X } from '@shared/icons';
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

export interface MetadataMultiSelectProps {
  label: string;
  values: string[];
  onChange: (values: string[]) => void;
  options: MetadataOption[];
  isLoading?: boolean;
  error?: Error | null;
  onRetry?: () => void;
  placeholder?: string;
  required?: boolean;
  disabled?: boolean;
  className?: string;
  maxHeight?: string;
  showArchivedOptions?: boolean; // For edit forms, show current archived values
  currentArchivedValues?: string[]; // If current values are archived, show them
}

/**
 * Multi-select component for metadata fields with loading and error states
 *
 * @example
 * ```tsx
 * const { data: aiModels, isLoading, error, refetch } = useAiModelsConfig();
 *
 * <MetadataMultiSelect
 *   label="AI Models"
 *   values={selectedModels}
 *   onChange={setSelectedModels}
 *   options={aiModels?.map(m => ({
 *     name: m.name,
 *     displayName: m.displayName
 *   })) || []}
 *   isLoading={isLoading}
 *   error={error}
 *   onRetry={refetch}
 *   placeholder="Select models"
 * />
 * ```
 */
export function MetadataMultiSelect({
  label,
  values,
  onChange,
  options,
  isLoading = false,
  error = null,
  onRetry,
  placeholder = 'Search and select options...',
  required = false,
  disabled = false,
  className,
  maxHeight = '300px',
  showArchivedOptions = false,
  currentArchivedValues = [],
}: MetadataMultiSelectProps) {
  const [searchQuery, setSearchQuery] = useState('');
  const [isOpen, setIsOpen] = useState(false);

  const handleToggle = (optionName: string) => {
    if (values.includes(optionName)) {
      onChange(values.filter((v) => v !== optionName));
    } else {
      onChange([...values, optionName]);
    }
  };

  const handleRemove = (optionName: string) => {
    onChange(values.filter((v) => v !== optionName));
  };

  // Show loading skeleton
  if (isLoading) {
    return (
      <div className={cn('space-y-2', className)}>
        <Skeleton className="h-4 w-24" /> {/* Label */}
        <Skeleton className="h-10 w-full" /> {/* Input */}
        <Skeleton className="h-6 w-32" /> {/* Badge placeholder */}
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

  // If editing and current values include archived items, add them to the list
  if (showArchivedOptions && currentArchivedValues.length > 0) {
    currentArchivedValues.forEach((archivedValue) => {
      const isArchived = !options.some((opt) => opt.name === archivedValue);
      if (isArchived) {
        optionsList.push({
          name: archivedValue,
          displayName: archivedValue,
          isArchived: true,
        });
      }
    });
  }

  // Filter options based on search query
  const filteredOptions = optionsList.filter((option) =>
    option.displayName.toLowerCase().includes(searchQuery.toLowerCase())
  );

  // Get selected options for display
  const selectedOptions = optionsList.filter((opt) => values.includes(opt.name));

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
            placeholder={placeholder}
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            onFocus={() => setIsOpen(true)}
            onBlur={() => setTimeout(() => setIsOpen(false), 200)}
            className="pl-9"
            disabled={disabled}
          />
        </div>

        {/* Dropdown Options */}
        {isOpen && filteredOptions.length > 0 && (
          <div className="absolute z-50 w-full mt-1 bg-popover border rounded-md shadow-md">
            <ScrollArea className="h-[300px] max-h-[calc(100vh-16rem)]">
              <div className="p-2 space-y-1">
                {filteredOptions.map((option) => {
                  const isSelected = values.includes(option.name);
                  return (
                    <button
                      key={option.name}
                      type="button"
                      className={cn(
                        'w-full flex items-center gap-2 px-3 py-2 text-sm rounded-sm hover:bg-accent transition-colors',
                        isSelected && 'bg-accent/50'
                      )}
                      onMouseDown={(e) => {
                        e.preventDefault();
                        handleToggle(option.name);
                      }}
                      disabled={disabled}
                    >
                      <div
                        className={cn(
                          'flex items-center justify-center w-4 h-4 border rounded',
                          isSelected
                            ? 'bg-primary border-primary text-primary-foreground'
                            : 'border-input'
                        )}
                      >
                        {isSelected && <Check className="h-3 w-3" />}
                      </div>
                      {option.icon && <span className="text-base">{option.icon}</span>}
                      <span className="flex-1 text-left">{option.displayName}</span>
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

      {/* Selected Items as Badges */}
      {selectedOptions.length > 0 && (
        <div className="flex flex-wrap gap-2">
          {selectedOptions.map((option) => (
            <Badge
              key={option.name}
              variant={option.isArchived ? 'secondary' : 'default'}
              className="gap-1 pl-2 pr-1 py-1 text-sm"
            >
              {option.icon && <span>{option.icon}</span>}
              <span>{option.displayName}</span>
              {option.isArchived && (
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
                onClick={() => handleRemove(option.name)}
                className="ml-1 hover:text-destructive transition-colors"
                disabled={disabled}
              >
                <X className="h-3 w-3" />
              </button>
            </Badge>
          ))}
        </div>
      )}

      {values.length > 0 && (
        <p className="text-xs text-muted-foreground">
          {values.length} {values.length === 1 ? 'item' : 'items'} selected
        </p>
      )}
    </div>
  );
}
