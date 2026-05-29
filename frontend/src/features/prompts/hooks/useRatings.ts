/**
 * React hooks for star rating functionality
 * Handles fetching current user rating and submitting new ratings
 */
import { ratingsApi } from '@core/api/ratings';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

/**
 * Hook to fetch the current user's rating for a prompt
 * Returns null if the user hasn't rated yet (404 response)
 *
 * @param promptId - The prompt ID to get rating for
 * @param isAuthenticated - Whether user is authenticated (required for ratings)
 * @returns Query result with rating data or null
 */
export function useCurrentRating(promptId: string | undefined, isAuthenticated = false) {
  return useQuery({
    queryKey: ['current-rating', promptId],
    queryFn: async () => {
      if (!promptId) return null;
      return ratingsApi.getCurrentRating(promptId);
    },
    enabled: !!promptId && isAuthenticated,
    // Keep rating data fresh for 5 minutes to prevent excessive refetching
    staleTime: 5 * 60 * 1000, // 5 minutes
    // Keep in cache for 10 minutes even if unmounted
    gcTime: 10 * 60 * 1000, // 10 minutes (renamed from cacheTime in React Query v5)
    // CRITICAL: Override global defaults to prevent refetching
    refetchOnWindowFocus: false,
    refetchOnMount: false,
    refetchOnReconnect: false,
    // Disable interval refetching
    refetchInterval: false,
    refetchIntervalInBackground: false,
    // Network mode: only fetch when online, don't refetch on reconnect
    networkMode: 'online',
    // CRITICAL: Don't retry at all - 404 is a valid response (user hasn't rated yet)
    // This prevents multiple API calls from retry attempts
    retry: false,
  });
}

/**
 * Hook to submit or update a rating for a prompt
 * Automatically invalidates relevant queries on success
 *
 * Note: Backend doesn't support removing ratings.
 * Users can change their rating by submitting a new value.
 *
 * @param promptId - The prompt ID to rate
 * @returns Mutation object with mutate function and status
 */
export function useSubmitRating(promptId: string | undefined) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (ratingValue: number) => {
      if (!promptId) {
        throw new Error('Prompt ID is required');
      }
      return ratingsApi.rate(promptId, ratingValue);
    },
    // T098: Retry logic for network failures
    retry: 1,
    retryDelay: 1000,
    // Capture snapshot before mutation for potential rollback
    onMutate: async (ratingValue: number) => {
      if (!promptId) return undefined;

      try {
        // Cancel outgoing refetches to prevent race conditions
        await queryClient.cancelQueries({ queryKey: ['prompt', promptId] });

        // Snapshot current data for rollback on error
        const previousPromptData = queryClient.getQueryData(['prompt', promptId]);

        return { previousPromptData };
      } catch (mutateError) {
        // If onMutate fails, log and allow mutation to proceed without snapshot
        console.warn('onMutate failed, proceeding without rollback capability:', mutateError);
        return undefined;
      }
    },
    onSuccess: (data: any) => {
      if (!promptId) return;

      // Backend returns PromptDetailResponse, not RatingResponse
      // Extract rating data from the response
      const averageRating = data?.averageRating ?? data?.promptStats?.averageRating;
      const ratingCount = data?.ratingCount ?? data?.promptStats?.ratingCount;

      // Update the prompt detail with confirmed rating statistics from server
      // This ensures UI shows the authoritative backend values
      queryClient.setQueryData(['prompt', promptId], (oldData: any) => {
        if (!oldData) return oldData;
        return {
          ...oldData,
          averageRating: averageRating ?? oldData.averageRating,
          ratingCount: ratingCount ?? oldData.ratingCount,
        };
      });

      // Invalidate current rating query to reflect new value
      queryClient.invalidateQueries({ queryKey: ['current-rating', promptId] });

      // Invalidate prompt list queries to update ratings on cards
      // Use the correct query key pattern that matches useInfinitePrompts
      try {
        queryClient.invalidateQueries({ queryKey: ['prompts'] });
      } catch (cacheError) {
        // Cache invalidation failed - log but don't fail the mutation
        // Update already applied with confirmed server data, so UI is correct
        console.error('Failed to invalidate prompts cache after rating:', cacheError);
      }
    },
    onError: (error: any, ratingValue: number, context: any) => {
      // Rollback to previous state if mutation fails
      if (context?.previousPromptData && promptId) {
        queryClient.setQueryData(['prompt', promptId], context.previousPromptData);
      }

      // Log error for monitoring and debugging (sanitize to avoid exposing sensitive data)
      const status = error?.response?.status;
      const errorMessage = error?.response?.data?.detail || error?.message || 'Unknown error';
      console.error('Rating submission failed:', {
        promptId,
        ratingValue,
        status,
        message: errorMessage,
      });

      // Handle 403 Forbidden (self-rating attempt)
      if (error?.response?.status === 403) {
        // Toast notification handled by global error handler
        // Just log for debugging
        console.debug('Self-rating attempt blocked:', error?.response?.data?.detail);
      }
    },
  });
}
