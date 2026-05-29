/**
 * useComments Hook
 * React Query hook for fetching threaded comments with cursor pagination
 */

import { getReplies, listComments } from '@core/api/comments-v2';
import type { CommentResponse, CommentSort, ListCommentsParams } from '@shared/types';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';

interface UseCommentsOptions {
  /**
   * Number of comments per page
   * @default 20
   */
  pageSize?: number;
  /**
   * Sort order
   * @default 'newest'
   */
  sort?: CommentSort;
  /**
   * Maximum nesting depth
   * @default 0 (top-level only)
   */
  depth?: number;
  /**
   * Whether to enable the query
   * @default true
   */
  enabled?: boolean;
}

interface UseCommentsReturn {
  /**
   * Array of comment objects
   */
  comments: CommentResponse[];
  /**
   * Loading state
   */
  isLoading: boolean;
  /**
   * Error state
   */
  isError: boolean;
  /**
   * Error object
   */
  error: Error | null;
  /**
   * Whether there are more comments to load
   */
  hasMore: boolean;
  /**
   * Load next page of comments
   */
  loadMore: () => void;
  /**
   * Current cursor position
   */
  cursor: string | undefined;
  /**
   * Whether loading more comments
   */
  isLoadingMore: boolean;
  /**
   * Whether currently fetching (initial or pagination)
   */
  isFetching: boolean;
  /**
   * Refetch comments
   */
  refetch: () => void;
  /**
   * Change sort order
   */
  setSort: (sort: CommentSort) => void;
  /**
   * Current sort order
   */
  currentSort: CommentSort;
}

/**
 * Hook for fetching prompt comments with cursor-based pagination
 * Supports threaded comments, sorting, and infinite scrolling
 *
 * @param promptId - The prompt ID to fetch comments for
 * @param options - Configuration options
 *
 * @example
 * ```tsx
 * function CommentList({ promptId }: { promptId: string }) {
 *   const { comments, loadMore, hasMore, isLoading, setSort } = useComments(promptId);
 *
 *   if (isLoading) return <div>Loading...</div>;
 *
 *   return (
 *     <div>
 *       <select onChange={e => setSort(e.target.value as CommentSort)}>
 *         <option value="newest">Newest</option>
 *         <option value="oldest">Oldest</option>
 *         <option value="top">Top</option>
 *       </select>
 *       {comments.map(comment => <CommentItem key={comment.id} comment={comment} />)}
 *       {hasMore && <button onClick={loadMore}>Load More</button>}
 *     </div>
 *   );
 * }
 * ```
 */
export function useComments(promptId: string, options: UseCommentsOptions = {}): UseCommentsReturn {
  const { pageSize = 20, sort = 'newest', depth = 0, enabled = true } = options;

  const [cursor, setCursor] = useState<string | undefined>(undefined);
  const [currentSort, setCurrentSort] = useState<CommentSort>(sort);
  const [allComments, setAllComments] = useState<CommentResponse[]>([]);
  const [hasMore, setHasMore] = useState(true);
  const queryClient = useQueryClient();

  const params: ListCommentsParams = {
    cursor,
    pageSize,
    sort: currentSort,
    depth,
  };

  const {
    data,
    isLoading,
    isError,
    error,
    isFetching,
    refetch: refetchQuery,
  } = useQuery({
    queryKey: ['comments', promptId, params],
    queryFn: () => listComments(promptId, params),
    enabled,
    staleTime: 30000, // 30 seconds
    gcTime: 300000, // 5 minutes
  });

  // Update comments when data changes
  if (data) {
    const newComments = data.comments || data.items || [];

    if (cursor === undefined) {
      // First page - replace all comments
      if (JSON.stringify(allComments) !== JSON.stringify(newComments)) {
        setAllComments(newComments);
      }
    } else {
      // Subsequent pages - append comments
      const existingIds = new Set(allComments.map((c) => c.id));
      const uniqueNewComments = newComments.filter((c) => !existingIds.has(c.id));

      if (uniqueNewComments.length > 0) {
        setAllComments((prev) => [...prev, ...uniqueNewComments]);
      }
    }

    // Update hasMore flag
    const newHasMore = data.hasMore ?? data.meta?.hasMore ?? false;
    if (newHasMore !== hasMore) {
      setHasMore(newHasMore);
    }
  }

  const loadMore = () => {
    if (hasMore && !isFetching && data) {
      const nextCursor = data.nextCursor || data.meta?.cursor;
      if (nextCursor) {
        setCursor(nextCursor);
      }
    }
  };

  const handleSetSort = (newSort: CommentSort) => {
    setCurrentSort(newSort);
    setCursor(undefined); // Reset cursor when sorting changes
    setAllComments([]); // Clear comments
    setHasMore(true); // Reset hasMore
    // Trigger refetch with new sort order
    refetchQuery();
  };

  const refetch = () => {
    setCursor(undefined);
    setAllComments([]);
    setHasMore(true);
    refetchQuery();
  };

  return {
    comments: allComments,
    isLoading: isLoading && cursor === undefined,
    isError,
    error: error as Error | null,
    hasMore,
    loadMore,
    cursor,
    isLoadingMore: isFetching && cursor !== undefined,
    isFetching,
    refetch,
    setSort: handleSetSort,
    currentSort,
  };
}

/**
 * Hook for fetching comment replies (nested comments)
 *
 * @param commentId - The parent comment ID
 * @param options - Configuration options
 */
export function useCommentReplies(
  commentId: string,
  options: UseCommentsOptions = {}
): UseCommentsReturn {
  const { pageSize = 10, sort = 'oldest', depth = 1, enabled = true } = options;

  const [cursor, setCursor] = useState<string | undefined>(undefined);
  const [currentSort, setCurrentSort] = useState<CommentSort>(sort);
  const [allComments, setAllComments] = useState<CommentResponse[]>([]);
  const [hasMore, setHasMore] = useState(true);
  const queryClient = useQueryClient();

  const params: ListCommentsParams = {
    cursor,
    pageSize,
    sort: currentSort,
    depth,
  };

  const {
    data,
    isLoading,
    isError,
    error,
    isFetching,
    refetch: refetchQuery,
  } = useQuery({
    queryKey: ['comment-replies', commentId, params],
    queryFn: () => getReplies(commentId, params),
    enabled,
    staleTime: 30000,
    gcTime: 300000,
  });

  // Update comments when data changes
  if (data) {
    const newComments = data.comments || data.items || [];

    if (cursor === undefined) {
      // First page
      if (JSON.stringify(allComments) !== JSON.stringify(newComments)) {
        setAllComments(newComments);
      }
    } else {
      // Subsequent pages
      const existingIds = new Set(allComments.map((c) => c.id));
      const uniqueNewComments = newComments.filter((c) => !existingIds.has(c.id));

      if (uniqueNewComments.length > 0) {
        setAllComments((prev) => [...prev, ...uniqueNewComments]);
      }
    }

    const newHasMore = data.hasMore ?? data.meta?.hasMore ?? false;
    if (newHasMore !== hasMore) {
      setHasMore(newHasMore);
    }
  }

  const loadMore = () => {
    if (hasMore && !isFetching && data) {
      const nextCursor = data.nextCursor || data.meta?.cursor;
      if (nextCursor) {
        setCursor(nextCursor);
      }
    }
  };

  const handleSetSort = (newSort: CommentSort) => {
    setCurrentSort(newSort);
    setCursor(undefined);
    setAllComments([]);
    setHasMore(true);
    // Trigger refetch with new sort order
    refetchQuery();
  };

  const refetch = () => {
    setCursor(undefined);
    setAllComments([]);
    setHasMore(true);
    refetchQuery();
  };

  return {
    comments: allComments,
    isLoading: isLoading && cursor === undefined,
    isError,
    error: error as Error | null,
    hasMore,
    loadMore,
    cursor,
    isLoadingMore: isFetching && cursor !== undefined,
    refetch,
    setSort: handleSetSort,
    currentSort,
  };
}
