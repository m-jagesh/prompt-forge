/**
 * Moderation Hooks
 * React Query hooks for moderation feed and flag management
 */

import {
  moderationApiV2,
  type BulkModerationCommand,
  type SubmitFlagRequest,
  type UnifiedModerationFeedQuery,
} from '@core/api/moderation-v2';
import { useToast } from '@shared/hooks/use-toast';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

// ============================================================================
// Query Hooks
// ============================================================================

/**
 * Hook to fetch unified moderation feed
 *
 * @param query - Filter and pagination parameters
 * @param options - React Query options
 * @returns Query result with feed data
 *
 * @example
 * ```tsx
 * function ModerationFeed() {
 *   const { data: feed, isLoading, error } = useModerationFeed({
 *     type: 'flag',
 *     status: 'pending',
 *     sortBy: 'priority',
 *     page: 1,
 *     pageSize: 20,
 *   });
 *
 *   if (isLoading) return <Skeleton />;
 *   if (error) return <Alert>Error loading feed</Alert>;
 *
 *   return (
 *     <div>
 *       <h2>Pending Flags: {feed.summary.pendingFlags}</h2>
 *       {feed.items.map(item => <FeedItem key={item.id} item={item} />)}
 *     </div>
 *   );
 * }
 * ```
 */
export function useModerationFeed(
  query: UnifiedModerationFeedQuery = {},
  options?: {
    enabled?: boolean;
    refetchInterval?: number;
  }
) {
  return useQuery({
    queryKey: ['moderation', 'feed', query],
    queryFn: () => moderationApiV2.getUnifiedFeed(query),
    staleTime: 30_000, // 30 seconds
    enabled: options?.enabled,
    refetchInterval: options?.refetchInterval,
  });
}

/**
 * Hook to fetch flag details
 *
 * @param flagId - ID of the flag to fetch
 * @param options - React Query options
 * @returns Query result with flag details
 *
 * @example
 * ```tsx
 * function FlagDetailsDialog({ flagId }: { flagId: string }) {
 *   const { data: flag, isLoading } = useFlagDetails(flagId, {
 *     enabled: !!flagId,
 *   });
 *
 *   return (
 *     <Dialog>
 *       {isLoading ? <Skeleton /> : (
 *         <div>
 *           <h3>Flag Details</h3>
 *           <p>Status: {flag.status}</p>
 *           <p>Reason: {flag.reason}</p>
 *           <p>Description: {flag.description}</p>
 *         </div>
 *       )}
 *     </Dialog>
 *   );
 * }
 * ```
 */
export function useFlagDetails(
  flagId: string,
  options?: {
    enabled?: boolean;
  }
) {
  return useQuery({
    queryKey: ['moderation', 'flags', flagId],
    queryFn: () => moderationApiV2.getFlagDetails(flagId),
    enabled: options?.enabled ?? !!flagId,
  });
}

// ============================================================================
// Mutation Hooks
// ============================================================================

/**
 * Hook to perform bulk moderation actions
 * Includes automatic cache invalidation and toast notifications
 *
 * @returns Mutation object with mutate function
 *
 * @example
 * ```tsx
 * function BulkActionsBar({ selectedFlagIds }: { selectedFlagIds: string[] }) {
 *   const bulkModerateMutation = useBulkModerate();
 *
 *   const handleResolve = () => {
 *     bulkModerateMutation.mutate({
 *       flagIds: selectedFlagIds,
 *       action: 'resolve',
 *       reason: 'Bulk resolved - no violations found',
 *     });
 *   };
 *
 *   return (
 *     <Button
 *       onClick={handleResolve}
 *       disabled={bulkModerateMutation.isPending}
 *     >
 *       {bulkModerateMutation.isPending ? 'Resolving...' : 'Resolve All'}
 *     </Button>
 *   );
 * }
 * ```
 */
export function useBulkModerate() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: (command: BulkModerationCommand) => moderationApiV2.bulkModerate(command),
    onSuccess: (result) => {
      // Invalidate feed queries
      queryClient.invalidateQueries({ queryKey: ['moderation', 'feed'] });
      queryClient.invalidateQueries({ queryKey: ['moderation', 'flags'] });

      // Show success toast
      if (result.failedCount === 0) {
        toast({
          title: 'Bulk moderation successful',
          description: `Successfully processed ${result.successCount} item(s)`,
        });
      } else {
        toast({
          title: 'Bulk moderation completed with errors',
          description: `Success: ${result.successCount}, Failed: ${result.failedCount}`,
          variant: 'destructive',
        });
      }
    },
    onError: (error: any) => {
      toast({
        title: 'Bulk moderation failed',
        description: error.response?.data?.message || 'An error occurred',
        variant: 'destructive',
      });
    },
  });
}

/**
 * Hook to submit a new flag
 *
 * @returns Mutation object with mutate function
 *
 * @example
 * ```tsx
 * function FlagButton({ contentType, contentId }: FlagButtonProps) {
 *   const submitFlagMutation = useSubmitFlag();
 *
 *   const handleSubmit = (reason: string, description: string) => {
 *     submitFlagMutation.mutate({
 *       contentType,
 *       contentId,
 *       reason,
 *       description,
 *     });
 *   };
 *
 *   return <FlagDialog onSubmit={handleSubmit} />;
 * }
 * ```
 */
export function useSubmitFlag() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: (request: SubmitFlagRequest) => moderationApiV2.submitFlag(request),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['moderation', 'feed'] });
      toast({
        title: 'Flag submitted',
        description: 'Thank you for helping keep our community safe',
      });
    },
    onError: (error: any) => {
      const errorMessage =
        error.response?.data?.detail || error.response?.data?.message || 'An error occurred';
      toast({
        title: 'Failed to submit flag',
        description: errorMessage,
        variant: 'destructive',
      });
    },
  });
}

/**
 * Hook to resolve a flag
 *
 * @returns Mutation object with mutate function
 *
 * @example
 * ```tsx
 * function FlagActions({ flagId }: { flagId: string }) {
 *   const resolveMutation = useResolveFlag();
 *
 *   return (
 *     <Button
 *       onClick={() => resolveMutation.mutate({ flagId, notes: 'Reviewed' })}
 *       disabled={resolveMutation.isPending}
 *     >
 *       Resolve
 *     </Button>
 *   );
 * }
 * ```
 */
export function useResolveFlag() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: ({ flagId, notes }: { flagId: string; notes?: string }) =>
      moderationApiV2.resolveFlag(flagId, notes),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['moderation', 'feed'] });
      queryClient.invalidateQueries({ queryKey: ['moderation', 'flags'] });
      toast({
        title: 'Flag resolved',
        description: 'The flag has been marked as resolved',
      });
    },
    onError: (error: any) => {
      toast({
        title: 'Failed to resolve flag',
        description: error.response?.data?.message || 'An error occurred',
        variant: 'destructive',
      });
    },
  });
}

/**
 * Hook to dismiss a flag
 *
 * @returns Mutation object with mutate function
 *
 * @example
 * ```tsx
 * function FlagActions({ flagId }: { flagId: string }) {
 *   const dismissMutation = useDismissFlag();
 *
 *   return (
 *     <Button
 *       variant="outline"
 *       onClick={() => dismissMutation.mutate({ flagId, notes: 'False report' })}
 *       disabled={dismissMutation.isPending}
 *     >
 *       Dismiss
 *     </Button>
 *   );
 * }
 * ```
 */
export function useDismissFlag() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: ({ flagId, notes }: { flagId: string; notes?: string }) =>
      moderationApiV2.dismissFlag(flagId, notes),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['moderation', 'feed'] });
      queryClient.invalidateQueries({ queryKey: ['moderation', 'flags'] });
      toast({
        title: 'Flag dismissed',
        description: 'The flag has been marked as dismissed',
      });
    },
    onError: (error: any) => {
      toast({
        title: 'Failed to dismiss flag',
        description: error.response?.data?.message || 'An error occurred',
        variant: 'destructive',
      });
    },
  });
}

/**
 * Hook to hide content
 *
 * @returns Mutation object with mutate function
 *
 * @example
 * ```tsx
 * function FlagActions({ flagId }: { flagId: string }) {
 *   const hideContentMutation = useHideContent();
 *
 *   return (
 *     <Button
 *       variant="destructive"
 *       onClick={() => hideContentMutation.mutate({
 *         flagId,
 *         reason: 'Contains offensive content'
 *       })}
 *       disabled={hideContentMutation.isPending}
 *     >
 *       Hide Content
 *     </Button>
 *   );
 * }
 * ```
 */
export function useHideContent() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: ({ flagId, reason }: { flagId: string; reason: string }) =>
      moderationApiV2.hideContent(flagId, reason),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['moderation', 'feed'] });
      queryClient.invalidateQueries({ queryKey: ['moderation', 'flags'] });
      toast({
        title: 'Content hidden',
        description: 'The content has been hidden from public view',
      });
    },
    onError: (error: any) => {
      toast({
        title: 'Failed to hide content',
        description: error.response?.data?.message || 'An error occurred',
        variant: 'destructive',
      });
    },
  });
}
