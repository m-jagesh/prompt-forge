/**
 * Delete Prompt Confirmation Dialog
 * Feature 1.4: Prompt Edit/Delete - User Story 3
 */
import { promptsApi } from '@core/api';
import { toast } from '@shared/hooks/use-toast';
import { AlertTriangle, Loader2 } from '@shared/icons';
import { Alert, AlertDescription } from '@shared/ui/alert';
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from '@shared/ui/alert-dialog';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';

interface DeletePromptDialogProps {
  promptId: string;
  promptTitle: string;
  commentCount?: number;
  ratingCount?: number;
  open: boolean;
  onOpenChange: (open: boolean) => void;
}

export function DeletePromptDialog({
  promptId,
  promptTitle,
  commentCount = 0,
  ratingCount = 0,
  open,
  onOpenChange,
}: DeletePromptDialogProps) {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [isDeleting, setIsDeleting] = useState(false);

  // Delete mutation
  const deleteMutation = useMutation({
    mutationFn: async () => {
      // Validate promptId before attempting deletion (empty string check prevents API errors)
      if (!promptId || typeof promptId !== 'string' || promptId.trim() === '') {
        const error = new Error('Invalid prompt ID: ID must be a non-empty string');
        console.error('DeletePrompt: Validation failed:', { promptId, type: typeof promptId });
        throw error;
      }
      setIsDeleting(true);
      await promptsApi.delete(promptId);
    },
    onSuccess: async () => {
      let hasNavigated = false;

      try {
        toast({
          title: '✓ Prompt deleted',
          description: 'Your prompt has been permanently removed.',
        });

        // Step 1: Optimistically remove deleted prompt from infinite scroll cache
        // This ensures immediate UI update before refetch completes
        queryClient.setQueriesData(
          { queryKey: ['prompts', 'infinite'], exact: false },
          (oldData: any) => {
            // Guard: Return unchanged if cache structure is invalid
            if (!oldData?.pages || !Array.isArray(oldData.pages)) {
              console.warn('DeletePrompt: Invalid cache structure, skipping optimistic update');
              return oldData;
            }
            return {
              ...oldData,
              pages: oldData.pages.map((page: any) => {
                // Guard: Skip pages without items array
                if (!page?.items || !Array.isArray(page.items)) {
                  return page;
                }
                return {
                  ...page,
                  // Use strict equality and normalize to string for GUID comparison
                  items: page.items.filter((item: any) => String(item?.id) !== String(promptId)),
                };
              }),
            };
          }
        );

        // Step 2: Remove the specific prompt detail from cache (uses 'prompt' not 'prompts')
        // This prevents 404 errors if user has detail page cached
        queryClient.removeQueries({ queryKey: ['prompt', promptId] });

        // Step 3: Invalidate all prompt-related queries and wait for active refetches
        // Remove refetchType constraint to ensure all queries refetch, not just active ones
        // This fixes the race condition where navigation happens before cache updates
        // Use partial key matching to invalidate all variants (e.g., ['my-prompts', userId, sortMode])
        await Promise.allSettled([
          queryClient.invalidateQueries({ queryKey: ['prompts'] }),
          queryClient.invalidateQueries({ queryKey: ['my-prompts'] }),
        ]).then((results) => {
          results.forEach((result, index) => {
            if (result.status === 'rejected') {
              const cacheName = index === 0 ? 'prompts' : 'my-prompts';
              console.error(
                `DeletePrompt: Failed to invalidate ${cacheName} cache:`,
                result.reason
              );
            }
          });
        });

        // Log successful deletion for monitoring
        console.info('Prompt deleted successfully:', promptId);
      } catch (cacheError) {
        // Cache invalidation failed but deletion succeeded
        // Log error but continue with navigation since backend state is correct
        console.error('Cache invalidation failed after delete:', cacheError);
      } finally {
        // Reset loading state before navigation to prevent state leak if navigation fails
        setIsDeleting(false);

        // Navigate to home page only once
        // This prevents user from staying on deleted prompt's detail page
        if (!hasNavigated) {
          hasNavigated = true;
          try {
            navigate('/');
          } catch (navError) {
            console.error('DeletePrompt: Navigation failed:', navError);
            // Fallback: Force page reload to home if navigate() fails
            window.location.href = '/';
          }
        }
      }
    },
    onError: (error: any) => {
      setIsDeleting(false);
      const status = error?.response?.status;
      const detail = error?.response?.data?.detail || error?.message || 'Unknown error';

      // Log error for monitoring
      console.error('Prompt deletion failed:', { promptId, status, detail });

      if (status === 401) {
        toast({
          title: 'Session expired',
          description: 'Your session has expired. Please submit a new prompt to continue.',
          variant: 'destructive',
        });
      } else if (status === 403) {
        toast({
          title: 'Not authorized',
          description: 'You are not the owner of this prompt.',
          variant: 'destructive',
        });
      } else if (status === 404 || status === 409) {
        toast({
          title: 'Prompt not found',
          description: 'This prompt may have already been deleted.',
          variant: 'destructive',
        });
        // Redirect to home since prompt doesn't exist
        // Note: This is safe because onSuccess finally block won't execute on error
        navigate('/');
      } else {
        toast({
          title: 'Failed to delete prompt',
          description: detail,
          variant: 'destructive',
        });
      }
    },
  });

  const handleConfirmDelete = () => {
    deleteMutation.mutate();
  };

  // Ensure counts are valid, non-negative numbers for display
  // Handles edge cases: NaN, Infinity, null, undefined, negative numbers
  const safeCommentCount = Number.isFinite(commentCount) && commentCount >= 0 ? commentCount : 0;
  const safeRatingCount = Number.isFinite(ratingCount) && ratingCount >= 0 ? ratingCount : 0;
  const totalRelatedData = safeCommentCount + safeRatingCount;

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle className="flex items-center gap-2">
            <AlertTriangle className="w-5 h-5 text-destructive" />
            Delete Prompt?
          </AlertDialogTitle>
          <AlertDialogDescription className="space-y-4">
            <p>
              Are you sure you want to delete <strong>"{promptTitle}"</strong>?
            </p>

            {totalRelatedData > 0 && (
              <Alert className="border-yellow-500 bg-yellow-50 dark:bg-yellow-900/10">
                <AlertTriangle className="h-4 w-4 text-yellow-600 dark:text-yellow-500" />
                <AlertDescription className="text-yellow-800 dark:text-yellow-200">
                  <strong>This will also delete:</strong>
                  <ul className="list-disc list-inside mt-2 space-y-1">
                    {safeCommentCount > 0 && (
                      <li>
                        {safeCommentCount} {safeCommentCount === 1 ? 'comment' : 'comments'}
                      </li>
                    )}
                    {safeRatingCount > 0 && (
                      <li>
                        {safeRatingCount} {safeRatingCount === 1 ? 'rating' : 'ratings'}
                      </li>
                    )}
                  </ul>
                </AlertDescription>
              </Alert>
            )}

            <Alert className="border-destructive bg-destructive/10">
              <AlertTriangle className="h-4 w-4 text-destructive" />
              <AlertDescription className="text-destructive">
                <strong>This action cannot be undone.</strong> All data associated with this prompt
                will be permanently removed from our servers.
              </AlertDescription>
            </Alert>
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={isDeleting}>Cancel</AlertDialogCancel>
          <AlertDialogAction
            onClick={handleConfirmDelete}
            disabled={isDeleting}
            className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
          >
            {isDeleting ? (
              <>
                <Loader2 className="w-4 h-4 mr-2 animate-spin" />
                Deleting...
              </>
            ) : (
              'Delete Permanently'
            )}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
