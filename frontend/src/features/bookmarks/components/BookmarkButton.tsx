import { useAddBookmark, useRemoveBookmark } from '@features/bookmarks/hooks/useBookmarks';
import { useToast } from '@shared/hooks/use-toast';
import { Bookmark } from '@shared/icons';
import { Button } from '@shared/ui/button';
import { useEffect, useState } from 'react';

/**
 * Props for BookmarkButton component.
 *
 * CRITICAL: promptId must remain stable for component lifetime.
 * If parent changes promptId, bookmark state becomes inconsistent.
 * Mount a new component instance instead of changing promptId.
 */
interface BookmarkButtonProps {
  promptId: string;
  initialBookmarkId?: string;
  initialIsBookmarked?: boolean;
  onBookmarkChange?: (isBookmarked: boolean) => void;
  showLabel?: boolean;
  size?: 'sm' | 'default' | 'lg' | 'icon';
  variant?: 'default' | 'ghost' | 'outline' | 'secondary';
}

export function BookmarkButton({
  promptId,
  initialBookmarkId,
  initialIsBookmarked = false,
  onBookmarkChange,
  showLabel = true,
  size = 'sm',
  variant = 'ghost',
}: BookmarkButtonProps) {
  const [isBookmarked, setIsBookmarked] = useState(initialIsBookmarked);
  const [bookmarkId, setBookmarkId] = useState<string | undefined>(initialBookmarkId);
  const { toast } = useToast();

  const addBookmarkMutation = useAddBookmark();
  const removeBookmarkMutation = useRemoveBookmark();

  const isLoading = addBookmarkMutation.isPending || removeBookmarkMutation.isPending;

  // Sync local state with props when they change (e.g., after page refresh)
  // Only sync if not currently mutating to avoid overriding optimistic updates
  useEffect(() => {
    if (!isLoading) {
      setIsBookmarked(initialIsBookmarked);
      setBookmarkId(initialBookmarkId);
    }
    // CRITICAL: Do NOT add isLoading to dependencies.
    // Including isLoading would cause effect to re-run when mutations complete,
    // potentially overwriting user's optimistic updates with stale prop values.
    // The !isLoading check inside the effect is sufficient protection.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [initialIsBookmarked, initialBookmarkId]);

  const handleToggle = async () => {
    // Prevent double-click / rapid toggle
    if (isLoading) return;

    // Guard against invalid state: bookmarked but no valid ID to remove
    // Check both undefined/null and empty string
    if (isBookmarked && (!bookmarkId || bookmarkId.trim() === '')) {
      toast({
        variant: 'destructive',
        title: 'Invalid state',
        description: 'Please refresh the page to sync bookmark status.',
      });
      return;
    }

    try {
      if (isBookmarked && bookmarkId) {
        // Remove bookmark
        await removeBookmarkMutation.mutateAsync(bookmarkId);
        setIsBookmarked(false);
        setBookmarkId(undefined);

        // Safely call callback - handle both sync and async exceptions
        try {
          await Promise.resolve(onBookmarkChange?.(false));
        } catch (callbackError) {
          console.error('BookmarkButton: onBookmarkChange callback failed', callbackError);
        }

        toast({
          title: 'Bookmark removed',
          description: 'Prompt removed from your bookmarks',
        });
      } else {
        // Add bookmark
        const response = await addBookmarkMutation.mutateAsync(promptId);

        // Validate response contains bookmark ID
        if (!response?.id) {
          throw new Error('Server did not return bookmark ID');
        }

        setIsBookmarked(true);
        setBookmarkId(response.id);

        // Safely call callback - handle both sync and async exceptions
        try {
          await Promise.resolve(onBookmarkChange?.(true));
        } catch (callbackError) {
          console.error('BookmarkButton: onBookmarkChange callback failed', callbackError);
        }

        toast({
          title: 'Bookmarked!',
          description: 'Prompt added to your bookmarks',
        });
      }
    } catch (error) {
      const errorMessage = error instanceof Error ? error.message : 'Something went wrong';

      // Handle specific errors
      if (errorMessage.includes('Already bookmarked')) {
        // Don't set isBookmarked=true without bookmarkId - would create broken state
        // Instead, inform user and let them refresh to get proper state from server
        toast({
          variant: 'default',
          title: 'Already bookmarked',
          description:
            'This prompt is already in your bookmarks. Please refresh the page to see updated state.',
        });
      } else if (errorMessage.includes('Not authenticated')) {
        toast({
          variant: 'destructive',
          title: 'Authentication required',
          description: 'Please log in to bookmark prompts',
        });
      } else {
        toast({
          variant: 'destructive',
          title: 'Error',
          description: errorMessage,
        });
      }
    }
  };

  return (
    <Button
      variant={variant}
      size={size}
      onClick={handleToggle}
      disabled={isLoading}
      className="gap-2 hover:bg-accent/50"
      aria-label={isBookmarked ? 'Remove bookmark' : 'Add bookmark'}
    >
      <Bookmark
        className={`h-4 w-4 transition-colors ${
          isBookmarked ? 'fill-primary text-primary' : 'text-foreground/70 hover:text-foreground'
        }`}
      />
      {showLabel && <span className="text-sm">{isBookmarked ? 'Bookmarked' : 'Bookmark'}</span>}
    </Button>
  );
}
