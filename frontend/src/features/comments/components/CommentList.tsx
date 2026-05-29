/**
 * CommentList Component
 * Displays a list of comments with sorting, pagination, and creation form
 */

import { useAuth } from '@core/contexts/AuthContext';
import { AlertCircle, Loader2, MessageSquare } from '@shared/icons';
import { cn } from '@shared/lib/utils';
import type { CommentSort } from '@shared/types';
import { Button } from '@shared/ui/button';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Skeleton } from '@shared/ui/skeleton';
import { useState } from 'react';
import { useCommentActions, useComments } from '../hooks';
import { CommentForm } from './CommentForm';
import { CommentItem } from './CommentItem';

export interface CommentListProps {
  /**
   * Prompt ID to fetch comments for
   */
  promptId: string;
  /**
   * Initial sort order
   */
  initialSort?: CommentSort;
  /**
   * Maximum nesting depth
   */
  maxDepth?: number;
  /**
   * Number of comments to load per page
   */
  pageSize?: number;
  /**
   * Whether user can moderate comments
   */
  canModerate?: boolean;
  /**
   * Hide voting buttons and counts from comments
   */
  hideVoting?: boolean;
  /**
   * Additional CSS classes
   */
  className?: string;
}

/**
 * Main comment list component with sorting, pagination, and replies (v2 API)
 *
 * @example
 * ```tsx
 * <CommentList
 *   promptId={prompt.id}
 *   initialSort="top"
 *   maxDepth={3}
 *   canModerate={isAdmin}
 * />
 * ```
 */
export function CommentList({
  promptId,
  initialSort = 'newest',
  maxDepth = 3,
  pageSize = 20,
  canModerate = false,
  hideVoting = false,
  className,
}: CommentListProps) {
  const [selectedSort, setSelectedSort] = useState<CommentSort>(initialSort);

  // PROMPT-027: Get auth state
  const { user, isAuthenticated } = useAuth();

  // Fetch comments
  const {
    comments,
    isLoading,
    isError,
    error,
    hasMore,
    loadMore,
    isLoadingMore,
    isFetching,
    setSort,
    refetch,
  } = useComments(promptId, {
    pageSize,
    sort: selectedSort,
    depth: maxDepth,
  });

  // Comment actions (for creating top-level comments)
  const { createComment, isLoading: isCreating } = useCommentActions({
    promptId,
    onSuccess: () => {
      refetch();
    },
  });

  const handleSortChange = (sort: CommentSort) => {
    setSelectedSort(sort);
    setSort(sort);
  };

  const handleCreateComment = async (text: string, guestInfo?: { name: string; email: string }) => {
    // PROMPT-027: Only send author info for anonymous users
    // For authenticated users, don't send authorName/authorEmail at all (backend uses user from token)
    const commentData: any = {
      commentText: text,
    };

    if (!isAuthenticated && guestInfo) {
      commentData.authorName = guestInfo.name;
      commentData.authorEmail = guestInfo.email;
    }

    await createComment(commentData);
  };

  // Build comment tree from flat list
  const buildCommentTree = (flatComments: any[]) => {
    const commentMap = new Map();
    const topLevelComments: any[] = [];

    // First pass: create map of all comments
    flatComments.forEach((comment) => {
      commentMap.set(comment.id, { ...comment, replies: [] });
    });

    // Second pass: build tree structure
    flatComments.forEach((comment) => {
      const commentWithReplies = commentMap.get(comment.id);

      if (comment.parentCommentId) {
        // This is a reply - add to parent's replies array
        const parent = commentMap.get(comment.parentCommentId);
        if (parent) {
          parent.replies.push(commentWithReplies);
        }
      } else {
        // This is a top-level comment
        topLevelComments.push(commentWithReplies);
      }
    });

    return topLevelComments;
  };

  // Build the comment tree
  const commentTree = buildCommentTree(comments);

  // Count total comments including replies
  const totalCommentCount = comments.length;

  return (
    <div className={cn('comment-list space-y-6', className)}>
      {/* Header with Sort Controls - Modern Minimal */}
      <div className="border-t border-border/50 pt-8">
        <div className="flex items-center justify-between mb-6">
          <div className="flex items-center gap-3">
            <div className="p-2 bg-primary/10 rounded-lg">
              <MessageSquare className="h-5 w-5 text-primary" />
            </div>
            <div>
              <h2 className="text-xl font-semibold text-foreground">
                Discussion
                {!isLoading && (
                  <span className="ml-2 text-sm font-normal text-muted-foreground">
                    {totalCommentCount} {totalCommentCount === 1 ? 'comment' : 'comments'}
                  </span>
                )}
              </h2>
              <p className="text-xs text-muted-foreground">Share your thoughts and feedback</p>
            </div>
          </div>

          {/* Sort Selector - Available to all users */}
          <Select
            value={selectedSort}
            onValueChange={handleSortChange}
            disabled={isLoading || isFetching}
            aria-label="Sort comments by"
          >
            <SelectTrigger className="w-[140px]" data-testid="comment-sort-select">
              {isFetching && !isLoading ? (
                <>
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                  <SelectValue placeholder="Sort by" />
                </>
              ) : (
                <SelectValue placeholder="Sort by" />
              )}
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="newest">Newest</SelectItem>
              <SelectItem value="oldest">Oldest</SelectItem>
              <SelectItem value="top">Top</SelectItem>
            </SelectContent>
          </Select>
        </div>
      </div>

      {/* Create Comment Form - Only for authenticated users */}
      {isAuthenticated ? (
        <CommentForm
          mode="create"
          onSubmit={handleCreateComment}
          isLoading={isCreating}
          placeholder="Share your thoughts..."
          submitLabel="Post Comment"
          isAuthenticated={isAuthenticated}
          currentUser={
            user
              ? {
                  displayName: user.displayName,
                  email: user.email,
                }
              : undefined
          }
        />
      ) : (
        <div className="rounded-lg border border-border/50 bg-muted/20 p-6 text-center">
          <p className="text-sm text-muted-foreground mb-3">
            Sign in to join the conversation and share your thoughts.
          </p>
          <Button variant="default" size="sm" asChild>
            <a href="/auth/login">Sign In to Comment</a>
          </Button>
        </div>
      )}

      {/* Loading State */}
      {isLoading && (
        <div className="space-y-4">
          {Array.from({ length: 3 }).map((_, i) => (
            <CommentSkeleton key={i} />
          ))}
        </div>
      )}

      {/* Error State */}
      {isError && (
        <div className="rounded-lg border border-red-200 dark:border-red-800 bg-red-50 dark:bg-red-900/20 p-4">
          <div className="flex items-center gap-3 mb-3">
            <AlertCircle className="h-5 w-5 text-red-600 dark:text-red-400 flex-shrink-0" />
            <div className="flex-1">
              <h3 className="text-sm font-semibold text-red-800 dark:text-red-200">
                Failed to load comments
              </h3>
              <p className="text-sm text-red-700 dark:text-red-300 mt-1">
                {error instanceof Error ? error.message : 'An unexpected error occurred'}
              </p>
            </div>
          </div>
          <Button
            variant="outline"
            size="sm"
            onClick={() => refetch()}
            className="w-full sm:w-auto"
          >
            <Loader2 className="mr-2 h-4 w-4" />
            Retry
          </Button>
        </div>
      )}

      {/* Comments List */}
      {!isLoading && !isError && commentTree.length > 0 && (
        <div className="space-y-1">
          {commentTree.map((comment) => (
            <CommentItem
              key={comment.id}
              comment={comment}
              promptId={promptId}
              depth={0}
              maxDepth={maxDepth}
              canModerate={canModerate}
              hideVoting={hideVoting}
            />
          ))}
        </div>
      )}

      {/* Empty State */}
      {!isLoading && !isError && commentTree.length === 0 && (
        <div className="text-center py-12 px-4 rounded-lg bg-muted/20 border border-border/50 border-dashed">
          <div className="inline-flex items-center justify-center w-16 h-16 rounded-full bg-muted/50 mb-4">
            <MessageSquare className="h-8 w-8 text-muted-foreground" />
          </div>
          <h3 className="text-lg font-semibold mb-2">No comments yet</h3>
          <p className="text-sm text-muted-foreground">
            Be the first to share your thoughts and start the conversation!
          </p>
        </div>
      )}

      {/* Load More Button */}
      {!isLoading && !isError && hasMore && (
        <div className="flex justify-center pt-4">
          <Button variant="outline" onClick={loadMore} disabled={isLoadingMore}>
            {isLoadingMore && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
            Load More Comments
          </Button>
        </div>
      )}
    </div>
  );
}

/**
 * Skeleton loader for comment items
 */
function CommentSkeleton() {
  return (
    <div className="flex-1 space-y-2">
      <div className="flex items-center gap-2">
        <Skeleton className="h-4 w-24" />
        <Skeleton className="h-4 w-16" />
      </div>
      <Skeleton className="h-20 w-full" />
      <div className="flex items-center gap-2">
        <Skeleton className="h-6 w-16" />
        <Skeleton className="h-6 w-16" />
      </div>
    </div>
  );
}
