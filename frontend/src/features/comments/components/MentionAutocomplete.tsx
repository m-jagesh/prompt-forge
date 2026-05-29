import { Command, CommandEmpty, CommandGroup, CommandItem, CommandList } from '@shared/ui/command';
import { Popover, PopoverContent, PopoverTrigger } from '@shared/ui/popover';
import { AtSign, Loader2 } from '@shared/icons';
import { useEffect, useState } from 'react';
import { useUsernameSearch } from '../hooks/useMentions';

interface MentionAutocompleteProps {
  query: string;
  onSelect: (username: string) => void;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  triggerRef: React.RefObject<HTMLElement>;
}

/**
 * Autocomplete dropdown for @username mentions
 * FEATURE_026: User mentions in comments
 */
export function MentionAutocomplete({
  query,
  onSelect,
  open,
  onOpenChange,
  triggerRef,
}: MentionAutocompleteProps) {
  const { data, isLoading } = useUsernameSearch(query, open && query.length >= 2);
  const [selectedIndex, setSelectedIndex] = useState(0);

  // Reset selection when results change
  useEffect(() => {
    setSelectedIndex(0);
  }, [data?.usernames]);

  // Handle keyboard navigation
  useEffect(() => {
    if (!open) return;

    const handleKeyDown = (e: KeyboardEvent) => {
      if (!data?.usernames || data.usernames.length === 0) return;

      switch (e.key) {
        case 'ArrowDown':
          e.preventDefault();
          setSelectedIndex((prev) => (prev < data.usernames.length - 1 ? prev + 1 : prev));
          break;
        case 'ArrowUp':
          e.preventDefault();
          setSelectedIndex((prev) => (prev > 0 ? prev - 1 : 0));
          break;
        case 'Enter':
          e.preventDefault();
          if (data.usernames[selectedIndex]) {
            onSelect(data.usernames[selectedIndex]);
          }
          break;
        case 'Escape':
          e.preventDefault();
          onOpenChange(false);
          break;
      }
    };

    document.addEventListener('keydown', handleKeyDown);
    return () => document.removeEventListener('keydown', handleKeyDown);
  }, [open, data, selectedIndex, onSelect, onOpenChange]);

  if (!open) return null;

  return (
    <Popover open={open} onOpenChange={onOpenChange}>
      <PopoverTrigger asChild>
        <span ref={triggerRef as any} className="sr-only">
          Mention trigger
        </span>
      </PopoverTrigger>
      <PopoverContent className="w-64 p-0" align="start" side="bottom" sideOffset={4}>
        <Command>
          <CommandList>
            {isLoading ? (
              <div className="flex items-center justify-center py-6">
                <Loader2 className="h-4 w-4 animate-spin text-muted-foreground" />
                <span className="ml-2 text-sm text-muted-foreground">Searching...</span>
              </div>
            ) : data?.usernames && data.usernames.length > 0 ? (
              <CommandGroup heading="Users">
                {data.usernames.map((username, index) => (
                  <CommandItem
                    key={username}
                    value={username}
                    onSelect={() => onSelect(username)}
                    className={selectedIndex === index ? 'bg-accent' : ''}
                  >
                    <AtSign className="mr-2 h-4 w-4 text-muted-foreground" />
                    <span>{username}</span>
                  </CommandItem>
                ))}
              </CommandGroup>
            ) : query.length >= 2 ? (
              <CommandEmpty>No users found</CommandEmpty>
            ) : (
              <div className="py-6 text-center text-sm text-muted-foreground">
                Type at least 2 characters to search
              </div>
            )}
          </CommandList>
        </Command>
      </PopoverContent>
    </Popover>
  );
}
