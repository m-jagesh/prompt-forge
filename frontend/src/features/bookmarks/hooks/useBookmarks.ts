import type { BookmarkCheckResponse } from '@core/api/types.generated';
import { useAuth } from '@core/contexts/AuthContext';
import {
  addBookmark,
  BookmarkResponse,
  checkBookmarkStatus,
  getUserBookmarks,
  removeBookmark,
} from '@shared/lib/api/bookmarks';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

/**
 * Hook to fetch user's bookmarks
 */
export function useBookmarks() {
  const { isAuthenticated, accessToken } = useAuth();

  return useQuery<BookmarkResponse[], Error>({
    queryKey: ['bookmarks', accessToken],
    queryFn: getUserBookmarks,
    staleTime: 1000 * 60 * 5, // 5 minutes
    enabled: isAuthenticated && !!accessToken, // Only fetch when authenticated
  });
}

/**
 * Hook to add a bookmark with optimistic updates
 */
export function useAddBookmark() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: addBookmark,
    onMutate: async (promptId: string) => {
      // Cancel outgoing refetches
      await queryClient.cancelQueries({ queryKey: ['bookmarks'] });

      // Snapshot previous value
      const previousBookmarks = queryClient.getQueryData<BookmarkResponse[]>(['bookmarks']);

      // Optimistically update to the new value
      queryClient.setQueryData<BookmarkResponse[]>(['bookmarks'], (old) => {
        if (!old) return old;
        // Add a temporary bookmark (will be replaced by server response)
        const tempBookmark: BookmarkResponse = {
          id: 'temp-' + Date.now(),
          promptId,
          userId: 'current-user',
          createdAt: new Date().toISOString(),
        };
        return [tempBookmark, ...old];
      });

      return { previousBookmarks };
    },
    onError: (err, promptId, context) => {
      // Rollback on error
      if (context?.previousBookmarks) {
        queryClient.setQueryData(['bookmarks'], context.previousBookmarks);
      }
    },
    onSettled: (data) => {
      // Refetch after error or success
      queryClient.invalidateQueries({ queryKey: ['bookmarks'] });
      // Also invalidate the bookmark status for this specific prompt
      if (data) {
        queryClient.invalidateQueries({ queryKey: ['bookmark-status', data.promptId] });
      }
    },
  });
}

/**
 * Hook to remove a bookmark with optimistic updates
 */
export function useRemoveBookmark() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: removeBookmark,
    onMutate: async (bookmarkId: string) => {
      // Cancel outgoing refetches
      await queryClient.cancelQueries({ queryKey: ['bookmarks'] });

      // Snapshot previous value
      const previousBookmarks = queryClient.getQueryData<BookmarkResponse[]>(['bookmarks']);

      // Get the promptId from the bookmark we're removing
      const bookmarkToRemove = previousBookmarks?.find((b) => b.id === bookmarkId);

      // Optimistically update to the new value
      queryClient.setQueryData<BookmarkResponse[]>(['bookmarks'], (old) => {
        if (!old) return old;
        return old.filter((bookmark) => bookmark.id !== bookmarkId);
      });

      return { previousBookmarks, promptId: bookmarkToRemove?.promptId };
    },
    onError: (err, bookmarkId, context) => {
      // Rollback on error
      if (context?.previousBookmarks) {
        queryClient.setQueryData(['bookmarks'], context.previousBookmarks);
      }
    },
    onSettled: (data, error, variables, context) => {
      // Refetch after error or success
      queryClient.invalidateQueries({ queryKey: ['bookmarks'] });
      // Also invalidate the bookmark status for this specific prompt
      if (context?.promptId) {
        queryClient.invalidateQueries({ queryKey: ['bookmark-status', context.promptId] });
      }
    },
  });
}

/**
 * Hook to check if a specific prompt is bookmarked.
 * OPTIMIZED: Uses dedicated endpoint instead of fetching all bookmarks.
 */
export function useIsBookmarked(promptId: string, isAuthenticated = false) {
  const { data, isLoading } = useQuery<BookmarkCheckResponse, Error>({
    queryKey: ['bookmark-status', promptId],
    queryFn: () => checkBookmarkStatus(promptId),
    staleTime: 1000 * 60 * 5, // 5 minutes
    // Don't refetch on mount/window focus to reduce API calls
    refetchOnMount: false,
    refetchOnWindowFocus: false,
    // Only fetch if we have a valid promptId and user is authenticated
    enabled: !!promptId && isAuthenticated,
  });

  return {
    isBookmarked: data?.isBookmarked ?? false,
    bookmarkId: data?.bookmarkId,
    isLoading,
  };
}
