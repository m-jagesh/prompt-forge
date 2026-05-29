import { promptsApi } from '@core/api';
import { useAuth } from '@core/contexts/AuthContext';
import { BookmarkButton } from '@features/bookmarks/components/BookmarkButton';
import { useIsBookmarked } from '@features/bookmarks/hooks/useBookmarks';
import { CommentList } from '@features/comments/components/CommentList';
import { HiddenContentWarning, ModerationHistoryBadge } from '@features/moderation/components';
import { FlagButton } from '@features/moderation/components/FlagButton';
import { CopyButton } from '@features/prompts/components/CopyButton';
import { DeletePromptDialog } from '@features/prompts/components/DeletePromptDialog';
import { PromptContentPreview } from '@features/prompts/components/PromptContentPreview';
import { RatingDisplay } from '@features/prompts/components/RatingDisplay';
import { RatingInput } from '@features/prompts/components/RatingInput';
import { useContentCreation } from '@features/prompts/hooks/useContentCreationAllowed';
import { useCurrentRating, useSubmitRating } from '@features/prompts/hooks/useRatings';
import { Header } from '@shared/components/Header';
import { toast } from '@shared/hooks/use-toast';
import { ArrowLeft, Pencil, Trash2 } from '@shared/icons';

import { extractUsername, parseUtcDate } from '@shared/lib/utils';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Card } from '@shared/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle } from '@shared/ui/dialog';
import { Skeleton } from '@shared/ui/skeleton';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { formatDistanceToNow } from 'date-fns';
import { lazy, startTransition, Suspense, useEffect, useMemo, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import PromptNotFound from './PromptNotFound';
// Lazy load versioning components for better code splitting
const VersionHistory = lazy(() =>
  import('@features/prompts/components/VersionHistory').then((m) => ({ default: m.VersionHistory }))
);
const VersionDetailModal = lazy(() =>
  import('@features/prompts/components/VersionDetailModal').then((m) => ({
    default: m.VersionDetailModal,
  }))
);

const PromptDetail = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const { isAuthenticated, user } = useAuth();
  const { allowed: canCreateContent, blockedReason } = useContentCreation();
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [versionHistoryOpen, setVersionHistoryOpen] = useState(false);
  const [selectedVersionNumber, setSelectedVersionNumber] = useState<number | null>(null);

  // Fetch prompt data with automatic view count increment
  const {
    data: prompt,
    isLoading: promptLoading,
    isError: promptError,
    error: promptErrorData,
  } = useQuery({
    queryKey: ['prompt', id],
    queryFn: async () => {
      if (!id) throw new Error('No prompt ID provided');

      // Get prompt data (view count increment happens on backend on first GET per session)
      const promptData = await promptsApi.getById(id);
      return promptData;
    },
    enabled: !!id,
    // Refetch when navigating back to ensure updated data is visible
    refetchOnMount: true,
    // Mark data as stale after 30 seconds to enable background refetching
    staleTime: 30000,
    // Don't refetch on every window focus to reduce API calls
    refetchOnWindowFocus: false,
    // Don't retry on 404 errors
    retry: (failureCount, error: any) => {
      // Don't retry on 404 (prompt not found/deleted)
      if (error?.response?.status === 404) {
        return false;
      }
      // Retry up to 3 times for other errors
      return failureCount < 3;
    },
  });

  // Check bookmark status for this prompt (Feature 1.5: Bookmarking System)
  // Only fetch for authenticated users to avoid unnecessary API calls
  const { isBookmarked: promptIsBookmarked, bookmarkId } = useIsBookmarked(
    id || '',
    isAuthenticated
  );

  // Check if current user owns this prompt (Feature 1.4: Prompt Edit/Delete)
  // Checks both authenticated user (ownerUserId) and anonymous session (authorSessionId)
  const isOwner = useMemo(() => {
    if (!prompt) return false;

    // Check if authenticated user owns the prompt
    if (user?.id && prompt.ownerUserId) {
      return user.id === prompt.ownerUserId;
    }

    // Check if anonymous session owns the prompt
    // if (prompt.authorSessionId) {
    //   const currentSessionId = getSessionId();
    //   return currentSessionId === prompt.authorSessionId;
    // }

    return false;
  }, [prompt, user?.id]);

  // Admins/Moderators should also be able to view version history
  const canViewHistory =
    isOwner || user?.roles?.includes('Admin') || user?.roles?.includes('Moderator');

  // Rating hooks - Only fetch for authenticated users
  const { data: currentRating, isLoading: ratingLoading } = useCurrentRating(id, isAuthenticated);
  const submitRating = useSubmitRating(id);

  // Check if current user is the prompt owner (prevent self-rating)
  const isOwnPrompt = isAuthenticated && user?.id === prompt?.ownerUserId;

  // Record view on mount (Feature: View tracking)
  useEffect(() => {
    if (id && prompt) {
      // Increment view count asynchronously, don't block UI
      promptsApi.incrementViewCount(id).catch((error) => {
        // Silently fail - view tracking shouldn't interrupt user experience
        console.debug('Failed to record view:', error);
      });
    }
  }, [id, prompt?.id]); // Only run when prompt is loaded

  // Edit/Delete handlers (Feature 1.4: Prompt Edit/Delete)
  const handleEdit = () => {
    navigate(`/prompt/${id}/edit`);
  };

  const handleEditHover = () => {
    // T096: Prefetch prompt data on edit button hover for better perceived performance
    if (id) {
      queryClient.prefetchQuery({
        queryKey: ['prompt', id],
        queryFn: () => promptsApi.getById(id),
      });
    }
  };

  const handleDelete = () => {
    setDeleteDialogOpen(true);
  };

  const handleRatingChange = (ratingValue: number) => {
    if (ratingValue === 0) {
      // 0 means remove rating - not implemented yet in useRatings
      toast({ title: 'Rating removed', description: 'Your rating has been removed' });
      return;
    }

    submitRating.mutate(ratingValue, {
      onSuccess: (data) => {
        // T106: Success toast with clear feedback
        toast({
          title: `✓ Rating submitted!`,
          description: `You rated this prompt ${ratingValue} ${ratingValue === 1 ? 'star' : 'stars'}. Community rating: ${data.averageRating?.toFixed(1) ?? 'N/A'} (${data.ratingCount} ${data.ratingCount === 1 ? 'rating' : 'ratings'})`,
        });
      },
      onError: (error: any) => {
        const errorMessage =
          error?.response?.data?.detail || error.message || 'Failed to submit rating';
        toast({
          title: 'Failed to submit rating',
          description: errorMessage,
          variant: 'destructive',
        });
      },
    });
  };

  if (promptLoading) {
    return (
      <div className="min-h-screen bg-background">
        <Header />
        <div className="container mx-auto px-4 py-8 max-w-5xl space-y-6">
          <Skeleton className="h-8 w-32" />
          <Skeleton className="h-12 w-3/4" />
          <Skeleton className="h-64 w-full" />
        </div>
      </div>
    );
  }

  // Show PromptNotFound for 404 errors or when prompt doesn't exist
  if (promptError || !prompt) {
    const is404 = (promptErrorData as any)?.response?.status === 404;

    // If it's a 404 or prompt doesn't exist, show the custom PromptNotFound page
    if (is404 || !prompt) {
      return <PromptNotFound />;
    }

    // For other errors, show generic error message
    return (
      <div className="min-h-screen bg-background flex items-center justify-center">
        <div className="text-center">
          <h2 className="text-2xl font-bold mb-4">Error loading prompt</h2>
          <p className="text-muted-foreground mb-4">
            {(promptErrorData as any)?.message || 'An unexpected error occurred'}
          </p>
          <Link to="/">
            <Button>Back to Home</Button>
          </Link>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-background">
      <Header />

      <div className="container mx-auto px-4 py-8 max-w-5xl">
        <Button
          variant="ghost"
          size="sm"
          className="gap-2 mb-6"
          onClick={() => startTransition(() => navigate(-1))}
        >
          <ArrowLeft className="w-4 h-4" />
          Back
        </Button>

        <div className="flex gap-6">
          {/* Content */}
          <div className="flex-1 space-y-6">
            {/* Moderation Warning - Show if prompt is hidden */}
            {prompt.isHidden && prompt.moderationReason && prompt.moderatedAt && (
              <HiddenContentWarning
                contentType="prompt"
                moderationReason={prompt.moderationReason}
                moderatedAt={prompt.moderatedAt}
                moderatorName={prompt.moderatedByUserId}
                isAuthor={isOwner}
                isAdmin={false} // TODO: Check if user has admin/moderator role
              />
            )}

            <div>
              <div className="flex items-start justify-between gap-4 mb-4">
                <div className="flex-1">
                  <div className="flex items-center gap-3 mb-2">
                    <h1 className="text-3xl font-bold text-foreground">{prompt.title}</h1>
                    {/* Moderation History Badge */}
                    {prompt.moderatedAt && (
                      <ModerationHistoryBadge
                        isHidden={prompt.isHidden}
                        moderatedAt={prompt.moderatedAt}
                        moderationReason={prompt.moderationReason}
                        moderatorName={prompt.moderatedByUserId}
                        contentType="prompt"
                        variant="compact"
                      />
                    )}
                    {/* Bookmark Button - Authenticated users only */}
                    {isAuthenticated && (
                      <div className="ml-auto">
                        <BookmarkButton
                          promptId={prompt.id}
                          initialBookmarkId={bookmarkId}
                          initialIsBookmarked={promptIsBookmarked}
                          showLabel={false}
                          size="sm"
                          variant="ghost"
                        />
                      </div>
                    )}
                  </div>
                </div>

                {/* Edit/Delete Controls - Visible to author only (Feature 1.4) */}
                {canViewHistory && (
                  <div className="flex gap-2">
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={handleEdit}
                      onMouseEnter={handleEditHover}
                      className="gap-2"
                    >
                      <Pencil className="w-4 h-4" />
                      Edit
                    </Button>
                    <Button
                      variant="destructive"
                      size="sm"
                      onClick={handleDelete}
                      className="gap-2"
                    >
                      <Trash2 className="w-4 h-4" />
                      Delete
                    </Button>
                  </div>
                )}
              </div>

              {prompt.description && (
                <p className="text-lg text-muted-foreground mb-4">{prompt.description}</p>
              )}

              {/* Prompt Type Badge - Prominent Display */}
              {prompt.promptType && (
                <div className="mb-4">
                  <Badge
                    variant="secondary"
                    className="gap-2 px-4 py-2 text-base bg-orange-100 dark:bg-orange-900/30 text-orange-800 dark:text-orange-200 border-orange-200 dark:border-orange-800"
                  >
                    <span className="font-semibold">{prompt.promptType}</span>
                  </Badge>
                </div>
              )}

              {prompt.useCaseTags && prompt.useCaseTags.length > 0 && (
                <div className="flex flex-wrap gap-2 mb-4">
                  {prompt.useCaseTags.map((tag, index) => (
                    <Badge key={index} variant="secondary">
                      {tag}
                    </Badge>
                  ))}
                </div>
              )}
              <p className="text-sm text-muted-foreground">
                Posted {formatDistanceToNow(parseUtcDate(prompt.createdAt), { addSuffix: true })}
                {prompt.updatedAt && (
                  <>
                    {' '}
                    • Last updated{' '}
                    {formatDistanceToNow(parseUtcDate(prompt.updatedAt), { addSuffix: true })}
                  </>
                )}{' '}
                • {prompt.viewCount || 0} views
                {prompt.ownerName && (
                  <>
                    {' '}
                    • Author:{' '}
                    <span className="font-medium">{extractUsername(prompt.ownerName)}</span>
                  </>
                )}
              </p>
            </div>

            {/* Prompt Text */}
            <Card className="p-6 bg-[hsl(var(--code-bg))] border-border">
              <div className="flex items-start justify-between gap-4 mb-4">
                <h2 className="text-lg font-semibold text-[hsl(var(--code-text))]">Prompt</h2>
                <div className="flex items-center gap-1 bg-background/80 rounded-md p-1 border border-border/50">
                  <CopyButton
                    promptId={prompt.id}
                    promptText={prompt.promptText}
                    contentFormat={prompt.contentFormat}
                    copyCount={prompt.copyCount}
                    variant="ghost"
                    size="sm"
                    showLabel={true}
                    showCount={false}
                  />
                  {!isOwner && (
                    <FlagButton
                      contentId={prompt.id}
                      contentType="prompt"
                      showLabel={false}
                      size="sm"
                      variant="ghost"
                    />
                  )}
                </div>
              </div>
              <PromptContentPreview
                content={prompt.promptText}
                promptId={prompt.id}
                contentFormat={prompt.contentFormat}
              />
            </Card>

            {/* Rating Section - Modern Minimal Stats Bar */}
            <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
              <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
                {/* Community Rating Stats */}
                <div className="flex-1">
                  <div className="flex items-center gap-3">
                    {/* <Star className="w-5 h-5 text-yellow-400 fill-yellow-400" /> */}
                    <div>
                      <div className="text-xs text-muted-foreground mb-1">Community Rating</div>
                      {prompt.averageRating !== null && prompt.ratingCount > 0 ? (
                        <div className="flex items-center gap-3">
                          <span className="text-2xl font-bold text-foreground">
                            {prompt.averageRating.toFixed(1)}
                          </span>
                          <div>
                            <RatingDisplay
                              averageRating={prompt.averageRating}
                              ratingCount={prompt.ratingCount}
                              size="sm"
                              showCount={false}
                            />
                            <p className="text-xs text-muted-foreground">
                              {prompt.ratingCount.toLocaleString()}{' '}
                              {prompt.ratingCount === 1 ? 'rating' : 'ratings'}
                            </p>
                          </div>
                        </div>
                      ) : (
                        <p className="text-sm text-muted-foreground">No ratings yet</p>
                      )}
                    </div>
                  </div>
                </div>

                {/* Divider */}
                <div className="hidden md:block w-px h-12 bg-border/50" />

                {/* Rate This Prompt - Authenticated users only */}
                {isAuthenticated ? (
                  <div className="flex-1">
                    <div className="flex items-center gap-3">
                      <div className="flex-1">
                        <div className="text-xs text-muted-foreground mb-2">Rate this Prompt</div>
                        <div className="flex flex-col sm:flex-row items-start sm:items-center gap-3">
                          <RatingInput
                            value={currentRating?.ratingValue ?? null}
                            onChange={handleRatingChange}
                            disabled={submitRating.isPending || ratingLoading}
                            size="md"
                            isOwnPrompt={isOwnPrompt}
                          />
                          {currentRating && (
                            <span className="text-xs text-muted-foreground">
                              You rated {currentRating.ratingValue} stars
                            </span>
                          )}
                        </div>
                      </div>
                    </div>
                  </div>
                ) : (
                  <div className="flex-1">
                    <div className="flex items-center gap-3">
                      <div className="flex-1">
                        <div className="text-xs text-muted-foreground mb-2">Rate this Prompt</div>
                        <Link to="/auth/login" className="text-sm text-primary hover:underline">
                          Login to rate
                        </Link>
                      </div>
                    </div>
                  </div>
                )}
              </div>
            </div>

            {/* Comments Section - Using new CommentList component (PROMPT-027) */}
            <CommentList
              promptId={id!}
              initialSort="newest"
              pageSize={20}
              maxDepth={3}
              hideVoting={true}
            />
          </div>
        </div>
      </div>

      {/* Version History Modal */}
      {prompt && id && (
        <Dialog open={versionHistoryOpen} onOpenChange={setVersionHistoryOpen}>
          <DialogContent className="max-w-2xl max-h-[80vh] overflow-y-auto">
            <DialogHeader>
              <DialogTitle>Version History</DialogTitle>
            </DialogHeader>
            <Suspense fallback={<Skeleton className="h-64 w-full" />}>
              <VersionHistory
                promptId={id}
                onVersionClick={(versionNumber) => {
                  setSelectedVersionNumber(versionNumber);
                  setVersionHistoryOpen(false);
                }}
              />
            </Suspense>
          </DialogContent>
        </Dialog>
      )}

      {/* Version Detail Modal */}
      {prompt && id && selectedVersionNumber !== null && (
        <Suspense fallback={null}>
          <VersionDetailModal
            promptId={id}
            versionNumber={selectedVersionNumber}
            open={selectedVersionNumber !== null}
            onClose={() => setSelectedVersionNumber(null)}
            isOwner={isOwner}
          />
        </Suspense>
      )}

      {/* Delete Prompt Dialog (Feature 1.4: User Story 3) */}
      {prompt && id && (
        <DeletePromptDialog
          promptId={id}
          promptTitle={prompt.title}
          commentCount={prompt.commentCount || 0}
          ratingCount={prompt.ratingCount}
          open={deleteDialogOpen}
          onOpenChange={setDeleteDialogOpen}
        />
      )}
    </div>
  );
};

export default PromptDetail;
