/**
 * React hooks for notification preferences functionality
 * Handles fetching and updating user notification settings
 */
import {
  getNotificationPreferences,
  updateNotificationPreferences,
  type NotificationPreferencesResponse,
} from '@core/api/notifications';
import { useToast } from '@shared/hooks/use-toast';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

/**
 * Hook to fetch the current user's notification preferences
 * Auto-creates default preferences on first access
 *
 * @returns Query result with preferences data
 */
export function useNotificationPreferences() {
  return useQuery({
    queryKey: ['notification-preferences'],
    queryFn: getNotificationPreferences,
    // Keep preferences data fresh for 10 minutes
    staleTime: 10 * 60 * 1000,
    // Refetch when user focuses window (they may have changed settings elsewhere)
    refetchOnWindowFocus: true,
    retry: 2,
  });
}

/**
 * Hook to update notification preferences
 * Automatically invalidates preferences query on success
 * Handles optimistic concurrency conflicts (409)
 *
 * @returns Mutation object with mutate function and status
 */
export function useUpdateNotificationPreferences() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: updateNotificationPreferences,
    onSuccess: (updatedPreferences: NotificationPreferencesResponse) => {
      // Optimistically update the cached preferences
      queryClient.setQueryData(['notification-preferences'], updatedPreferences);

      // Show success toast
      toast({
        title: 'Preferences Updated',
        description: 'Your notification preferences have been saved.',
      });
    },
    onError: (error: any) => {
      const status = error?.response?.status;
      const message = error?.response?.data?.message || error?.message;

      if (status === 409) {
        // Concurrency conflict - preferences were modified elsewhere
        toast({
          title: 'Update Conflict',
          description:
            'Your preferences were modified in another tab. Please refresh and try again.',
          variant: 'destructive',
        });

        // Refetch to get latest version
        queryClient.invalidateQueries({ queryKey: ['notification-preferences'] });
      } else if (status === 401) {
        toast({
          title: 'Authentication Required',
          description: 'Please log in to update your preferences.',
          variant: 'destructive',
        });
      } else {
        toast({
          title: 'Update Failed',
          description: message || 'Failed to update notification preferences.',
          variant: 'destructive',
        });
      }
    },
  });
}
