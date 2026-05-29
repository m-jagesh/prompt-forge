import { moderationApi } from '@core/api/moderation';
import type {
  HideContentRequest,
  ModerationQueueItemResponse,
  UnhideContentRequest,
} from '@core/api/types.generated';
import { useToast } from '@shared/hooks/use-toast';
import { AlertCircle, Check, Eye, EyeOff, Loader2, X } from '@shared/icons';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@shared/ui/dialog';
import { Label } from '@shared/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { Textarea } from '@shared/ui/textarea';
import { useInfiniteQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';

const FLAG_REASONS = [
  { value: 'all', label: 'All Reasons' },
  { value: 'Spam', label: 'Spam' },
  { value: 'OffensiveLanguage', label: 'Offensive Language' },
  { value: 'CopyrightInfringement', label: 'Copyright Infringement' },
  { value: 'MisleadingInformation', label: 'Misleading Information' },
  { value: 'Other', label: 'Other' },
];

const STATUS_OPTIONS = [
  { value: 'pending', label: 'Pending' },
  { value: 'resolved', label: 'Resolved' },
  { value: 'dismissed', label: 'Dismissed' },
  { value: 'content_deleted', label: 'Content Deleted' },
];

/**
 * ModerationQueue page - Allows admins and moderators to review flagged content
 */
function ModerationQueue() {
  const [statusFilter, setStatusFilter] = useState<
    'pending' | 'resolved' | 'dismissed' | 'content_deleted'
  >('pending');
  const [reasonFilter, setReasonFilter] = useState<string>('all');
  const [contentTypeFilter, setContentTypeFilter] = useState<'prompt' | 'comment' | undefined>(
    undefined
  );

  const [reviewDialogOpen, setReviewDialogOpen] = useState(false);
  const [hideDialogOpen, setHideDialogOpen] = useState(false);
  const [unhideDialogOpen, setUnhideDialogOpen] = useState(false);
  const [selectedItem, setSelectedItem] = useState<ModerationQueueItemResponse | null>(null);

  const [resolutionNotes, setResolutionNotes] = useState('');
  const [hideReason, setHideReason] = useState('');
  const [unhideNotes, setUnhideNotes] = useState('');

  const queryClient = useQueryClient();
  const { toast } = useToast();

  // Fetch moderation queue with cursor pagination
  const { data, isLoading, error, fetchNextPage, hasNextPage, isFetchingNextPage } =
    useInfiniteQuery({
      queryKey: ['moderation', 'queue', statusFilter, reasonFilter, contentTypeFilter],
      queryFn: ({ pageParam }) =>
        moderationApi.getQueue({
          status: statusFilter,
          reason: reasonFilter !== 'all' ? reasonFilter : undefined,
          contentType: contentTypeFilter,
          cursor: pageParam,
          limit: 20,
        }),
      getNextPageParam: (lastPage) => (lastPage.hasMore ? lastPage.nextCursor : undefined),
      initialPageParam: undefined as string | undefined,
    });

  // Review flag mutation
  const reviewFlagMutation = useMutation({
    mutationFn: ({
      flagId,
      newStatus,
      notes,
    }: {
      flagId: string;
      newStatus: 'resolved' | 'dismissed' | 'content_deleted';
      notes?: string;
    }) =>
      moderationApi.reviewFlag(flagId, newStatus, {
        resolutionNotes: notes,
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['moderation', 'queue'] });
      // Invalidate prompts cache so hidden content disappears from lists/search
      queryClient.invalidateQueries({ queryKey: ['prompts'] });
      toast({
        title: 'Flag Reviewed',
        description: 'The flag has been reviewed successfully.',
      });
      setReviewDialogOpen(false);
      setResolutionNotes('');
      setSelectedItem(null);
    },
    onError: (error: any) => {
      const status = error?.response?.status;
      let message = 'Failed to review flag. Please try again.';

      if (status === 409) {
        message = 'This flag has been modified by another moderator. Please refresh and try again.';
      } else if (error?.response?.data?.detail) {
        message = error.response.data.detail;
      }

      toast({
        title: 'Error Reviewing Flag',
        description: message,
        variant: 'destructive',
      });
    },
  });

  // Hide content mutation
  const hideContentMutation = useMutation({
    mutationFn: ({
      contentId,
      contentType,
      reason,
      flagId,
    }: {
      contentId: string;
      contentType: 'prompt' | 'comment';
      reason: string;
      flagId?: string;
    }) => {
      const request: HideContentRequest = { reason, flagId };
      return contentType === 'prompt'
        ? moderationApi.hidePrompt(contentId, request)
        : moderationApi.hideComment(contentId, request);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['moderation', 'queue'] });
      // Invalidate prompts cache so hidden content disappears from lists/search
      queryClient.invalidateQueries({ queryKey: ['prompts'] });
      toast({
        title: 'Content Hidden',
        description: 'The content has been hidden successfully.',
      });
      setHideDialogOpen(false);
      setHideReason('');
      setSelectedItem(null);
    },
    onError: (error: any) => {
      toast({
        title: 'Error Hiding Content',
        description: error?.response?.data?.detail || 'Failed to hide content. Please try again.',
        variant: 'destructive',
      });
    },
  });

  // Unhide content mutation
  const unhideContentMutation = useMutation({
    mutationFn: ({
      contentId,
      contentType,
      notes,
    }: {
      contentId: string;
      contentType: 'prompt' | 'comment';
      notes?: string;
    }) => {
      const request: UnhideContentRequest = { notes };
      return contentType === 'prompt'
        ? moderationApi.unhidePrompt(contentId, request)
        : moderationApi.unhideComment(contentId, request);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['moderation', 'queue'] });
      // Invalidate prompts cache so unhidden content reappears in lists/search
      queryClient.invalidateQueries({ queryKey: ['prompts'] });
      toast({
        title: 'Content Restored',
        description: 'The content is now visible to all users.',
      });
      setUnhideDialogOpen(false);
      setUnhideNotes('');
      setSelectedItem(null);
    },
    onError: (error: any) => {
      toast({
        title: 'Error Restoring Content',
        description:
          error?.response?.data?.detail || 'Failed to restore content. Please try again.',
        variant: 'destructive',
      });
    },
  });

  const handleReviewClick = (item: ModerationQueueItemResponse) => {
    setSelectedItem(item);
    setReviewDialogOpen(true);
  };

  const handleHideClick = (item: ModerationQueueItemResponse) => {
    setSelectedItem(item);
    setHideDialogOpen(true);
  };

  const handleUnhideClick = (item: ModerationQueueItemResponse) => {
    setSelectedItem(item);
    setUnhideDialogOpen(true);
  };

  const confirmReview = (newStatus: 'resolved' | 'dismissed' | 'content_deleted') => {
    if (!selectedItem) return;

    reviewFlagMutation.mutate({
      flagId: selectedItem.flag.id,
      newStatus,
      notes: resolutionNotes.trim() || undefined,
    });
  };

  const confirmHide = () => {
    if (!selectedItem || !hideReason.trim()) {
      toast({
        title: 'Reason Required',
        description: 'Please provide a reason for hiding this content.',
        variant: 'destructive',
      });
      return;
    }

    hideContentMutation.mutate({
      contentId: selectedItem.flag.targetId,
      contentType: selectedItem.flag.targetType as 'prompt' | 'comment',
      reason: hideReason.trim(),
      flagId: selectedItem.flag.id,
    });
  };

  const confirmUnhide = () => {
    if (!selectedItem) return;

    unhideContentMutation.mutate({
      contentId: selectedItem.flag.targetId,
      contentType: selectedItem.flag.targetType as 'prompt' | 'comment',
      notes: unhideNotes.trim() || undefined,
    });
  };

  // Flatten all pages into single array
  const allItems = data?.pages.flatMap((page) => page.items) || [];
  const totalCount = data?.pages[0]?.count || 0;

  if (isLoading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <Loader2 className="h-8 w-8 animate-spin text-primary" />
      </div>
    );
  }

  if (error) {
    return (
      <div>
        <div className="bg-destructive/10 border border-destructive/50 rounded-lg p-6">
          <div className="flex items-center gap-2 text-destructive mb-2">
            <AlertCircle className="h-5 w-5" />
            <h2 className="text-lg font-semibold">Error Loading Moderation Queue</h2>
          </div>
          <p className="text-muted-foreground">
            {(error as any)?.response?.data?.detail ||
              'Failed to load moderation queue. Please try again.'}
          </p>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-8">
      {/* Header Section */}
      <div className="pb-6 border-b border-border/50">
        <h1 className="text-3xl font-bold">Moderation Queue</h1>
        <p className="text-muted-foreground mt-2">Review and moderate flagged content</p>
      </div>

      {/* Stats Bar */}
      <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div>
            <p className="text-sm font-medium text-muted-foreground">Total Flagged Items</p>
            <div className="text-3xl font-bold mt-1">{totalCount}</div>
          </div>
          <div className="hidden md:block w-px h-12 bg-border/50" />
          <div>
            <p className="text-sm font-medium text-muted-foreground">Currently Showing</p>
            <div className="text-3xl font-bold mt-1">{allItems.length}</div>
          </div>
          <div className="hidden md:block w-px h-12 bg-border/50" />
          <div>
            <p className="text-sm font-medium text-muted-foreground">Status</p>
            <div className="text-lg font-semibold mt-1 capitalize">{statusFilter}</div>
          </div>
        </div>
      </div>

      {/* Filters Section */}
      <div className="bg-muted/20 border border-border/50 rounded-lg p-6 space-y-4">
        <h2 className="text-lg font-semibold">Filters</h2>
        <p className="text-sm text-muted-foreground">
          Filter flagged content by status, reason, and type
        </p>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          {/* Status Filter */}
          <div className="space-y-2">
            <Label htmlFor="status-filter">Status</Label>
            <Select value={statusFilter} onValueChange={(value: any) => setStatusFilter(value)}>
              <SelectTrigger id="status-filter">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {STATUS_OPTIONS.map((option) => (
                  <SelectItem key={option.value} value={option.value}>
                    {option.label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          {/* Reason Filter */}
          <div className="space-y-2">
            <Label htmlFor="reason-filter">Reason</Label>
            <Select value={reasonFilter} onValueChange={setReasonFilter}>
              <SelectTrigger id="reason-filter">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {FLAG_REASONS.map((option) => (
                  <SelectItem key={option.value} value={option.value}>
                    {option.label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          {/* Content Type Filter */}
          <div className="space-y-2">
            <Label htmlFor="type-filter">Content Type</Label>
            <Select
              value={contentTypeFilter || 'all'}
              onValueChange={(value) =>
                setContentTypeFilter(value === 'all' ? undefined : (value as 'prompt' | 'comment'))
              }
            >
              <SelectTrigger id="type-filter">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">All Types</SelectItem>
                <SelectItem value="prompt">Prompts</SelectItem>
                <SelectItem value="comment">Comments</SelectItem>
              </SelectContent>
            </Select>
          </div>
        </div>
      </div>

      {/* Flags Table Section */}
      <div className="border border-border/50 rounded-lg overflow-hidden">
        <div className="bg-muted/10 px-6 py-4 border-b border-border/50">
          <h2 className="text-lg font-semibold">Flagged Content</h2>
          <p className="text-sm text-muted-foreground mt-1">{allItems.length} item(s) loaded</p>
        </div>
        <div className="p-6">
          {allItems.length === 0 ? (
            <div className="text-center py-12 text-muted-foreground">
              No flagged content found matching the current filters.
            </div>
          ) : (
            <>
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Content</TableHead>
                    <TableHead>Type</TableHead>
                    <TableHead>Reason</TableHead>
                    <TableHead>Flags</TableHead>
                    <TableHead>Status</TableHead>
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {allItems.map((item) => (
                    <TableRow key={item.flag.id}>
                      <TableCell>
                        <div className="space-y-1">
                          <div className="font-medium text-sm">
                            {item.contentPreview?.substring(0, 80) || 'No preview available'}
                            {item.contentPreview && item.contentPreview.length > 80 && '...'}
                          </div>
                          <div className="text-xs text-muted-foreground">
                            By: {item.contentAuthor}
                          </div>
                          {item.isContentHidden && (
                            <Badge variant="destructive" className="text-xs">
                              Hidden
                            </Badge>
                          )}
                          {item.flag.details && (
                            <div className="text-xs text-muted-foreground mt-1">
                              <strong>Details:</strong> {item.flag.details}
                            </div>
                          )}
                        </div>
                      </TableCell>
                      <TableCell>
                        <Badge variant="outline" className="capitalize">
                          {item.flag.targetType}
                        </Badge>
                      </TableCell>
                      <TableCell>
                        <Badge variant="secondary">{item.flag.reason}</Badge>
                      </TableCell>
                      <TableCell>
                        <div className="font-semibold">{item.aggregateFlagCount}</div>
                      </TableCell>
                      <TableCell>
                        <Badge
                          variant={
                            item.flag.status === 'pending'
                              ? 'default'
                              : item.flag.status === 'resolved'
                                ? 'outline'
                                : 'secondary'
                          }
                        >
                          {item.flag.status}
                        </Badge>
                      </TableCell>
                      <TableCell className="text-right">
                        <div className="flex gap-2 justify-end">
                          {item.flag.status === 'pending' && (
                            <>
                              <Button
                                variant="outline"
                                size="sm"
                                onClick={() => handleReviewClick(item)}
                              >
                                Review
                              </Button>
                              {!item.isContentHidden && (
                                <Button
                                  variant="destructive"
                                  size="sm"
                                  onClick={() => handleHideClick(item)}
                                >
                                  <EyeOff className="h-4 w-4" />
                                </Button>
                              )}
                            </>
                          )}
                          {item.isContentHidden && (
                            <Button
                              variant="default"
                              size="sm"
                              onClick={() => handleUnhideClick(item)}
                            >
                              <Eye className="h-4 w-4" />
                            </Button>
                          )}
                        </div>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>

              {/* Load More Button */}
              {hasNextPage && (
                <div className="mt-4 text-center">
                  <Button
                    variant="outline"
                    onClick={() => fetchNextPage()}
                    disabled={isFetchingNextPage}
                  >
                    {isFetchingNextPage ? (
                      <>
                        <Loader2 className="h-4 w-4 mr-2 animate-spin" />
                        Loading...
                      </>
                    ) : (
                      'Load More'
                    )}
                  </Button>
                </div>
              )}
            </>
          )}
        </div>
      </div>

      {/* Review Flag Dialog */}
      <Dialog open={reviewDialogOpen} onOpenChange={setReviewDialogOpen}>
        <DialogContent className="max-w-2xl">
          <DialogHeader>
            <DialogTitle>Review Flag</DialogTitle>
            <DialogDescription>
              Choose how to resolve this flag. Add optional notes to document your decision.
            </DialogDescription>
          </DialogHeader>

          {selectedItem && (
            <div className="space-y-4 py-4">
              {/* Content Preview */}
              <div className="bg-muted p-4 rounded-md">
                <p className="text-sm font-medium mb-2">Flagged Content:</p>
                <p className="text-sm whitespace-pre-wrap">{selectedItem.contentFull}</p>
                <div className="mt-2 text-xs text-muted-foreground">
                  <span className="font-medium">Author:</span> {selectedItem.contentAuthor}
                </div>
              </div>

              {/* Flag Info */}
              <div className="text-sm space-y-1">
                <div>
                  <span className="font-medium">Reason:</span> {selectedItem.flag.reason}
                </div>
                {selectedItem.flag.details && (
                  <div>
                    <span className="font-medium">Details:</span> {selectedItem.flag.details}
                  </div>
                )}
                <div>
                  <span className="font-medium">Total Flags:</span>{' '}
                  {selectedItem.aggregateFlagCount}
                </div>
              </div>

              {/* Resolution Notes */}
              <div className="space-y-2">
                <Label htmlFor="resolution-notes">Resolution Notes (Optional)</Label>
                <Textarea
                  id="resolution-notes"
                  placeholder="Add notes about your decision..."
                  value={resolutionNotes}
                  onChange={(e) => setResolutionNotes(e.target.value)}
                  rows={3}
                />
              </div>
            </div>
          )}

          <DialogFooter className="gap-2">
            <Button
              variant="outline"
              onClick={() => {
                setReviewDialogOpen(false);
                setResolutionNotes('');
              }}
            >
              Cancel
            </Button>
            <Button
              variant="destructive"
              onClick={() => confirmReview('dismissed')}
              disabled={reviewFlagMutation.isPending}
            >
              <X className="h-4 w-4 mr-2" />
              Dismiss
            </Button>
            <Button
              variant="default"
              onClick={() => confirmReview('content_deleted')}
              disabled={reviewFlagMutation.isPending}
            >
              {reviewFlagMutation.isPending ? (
                <Loader2 className="h-4 w-4 mr-2 animate-spin" />
              ) : (
                <Check className="h-4 w-4 mr-2" />
              )}
              Resolve + Hide
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Hide Content Dialog */}
      <Dialog open={hideDialogOpen} onOpenChange={setHideDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Hide Content</DialogTitle>
            <DialogDescription>
              Provide a reason for hiding this content. It will be hidden from public view.
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">
            <div className="space-y-2">
              <Label htmlFor="hide-reason">Reason *</Label>
              <Textarea
                id="hide-reason"
                placeholder="Explain why this content should be hidden..."
                value={hideReason}
                onChange={(e) => setHideReason(e.target.value)}
                rows={4}
              />
              <p className="text-sm text-muted-foreground">{hideReason.length} / 500 characters</p>
            </div>
          </div>
          <DialogFooter>
            <Button
              variant="outline"
              onClick={() => {
                setHideDialogOpen(false);
                setHideReason('');
              }}
            >
              Cancel
            </Button>
            <Button
              variant="destructive"
              onClick={confirmHide}
              disabled={hideContentMutation.isPending || !hideReason.trim()}
            >
              {hideContentMutation.isPending && <Loader2 className="h-4 w-4 mr-2 animate-spin" />}
              Hide Content
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Unhide Content Dialog */}
      <Dialog open={unhideDialogOpen} onOpenChange={setUnhideDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Restore Content</DialogTitle>
            <DialogDescription>
              Restore this content and make it visible to all users. Optionally add notes.
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">
            <div className="space-y-2">
              <Label htmlFor="unhide-notes">Notes (Optional)</Label>
              <Textarea
                id="unhide-notes"
                placeholder="Add notes about why this content is being restored..."
                value={unhideNotes}
                onChange={(e) => setUnhideNotes(e.target.value)}
                rows={3}
              />
            </div>
            {selectedItem?.moderationReason && (
              <div className="bg-muted p-3 rounded-md text-sm">
                <p className="font-medium">Previous hide reason:</p>
                <p className="mt-1">{selectedItem.moderationReason}</p>
              </div>
            )}
          </div>
          <DialogFooter>
            <Button
              variant="outline"
              onClick={() => {
                setUnhideDialogOpen(false);
                setUnhideNotes('');
              }}
            >
              Cancel
            </Button>
            <Button onClick={confirmUnhide} disabled={unhideContentMutation.isPending}>
              {unhideContentMutation.isPending && <Loader2 className="h-4 w-4 mr-2 animate-spin" />}
              Restore Content
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}

export default ModerationQueue;
