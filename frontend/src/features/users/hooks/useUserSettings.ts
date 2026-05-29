import * as userSettingsApi from '@core/api/user-settings';
import { useToast } from '@shared/hooks/use-toast';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

/**
 * Custom hooks for user settings
 * FEATURE_026: User settings and preferences
 */

// Query keys
export const userSettingsKeys = {
  all: ['user-settings'] as const,
  settings: () => [...userSettingsKeys.all, 'current'] as const,
};

/**
 * Hook to fetch the current user's settings
 */
export function useUserSettings() {
  return useQuery({
    queryKey: userSettingsKeys.settings(),
    queryFn: userSettingsApi.getUserSettings,
    staleTime: 5 * 60 * 1000, // 5 minutes
  });
}

/**
 * Hook to update user settings with optimistic updates
 */
export function useUpdateUserSettings() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: userSettingsApi.updateUserSettings,
    onMutate: async (newSettings) => {
      // Cancel outgoing queries
      await queryClient.cancelQueries({ queryKey: userSettingsKeys.settings() });

      // Snapshot previous value
      const previousSettings = queryClient.getQueryData<userSettingsApi.UserSettingsResponse>(
        userSettingsKeys.settings()
      );

      // Optimistically update
      if (previousSettings) {
        queryClient.setQueryData<userSettingsApi.UserSettingsResponse>(
          userSettingsKeys.settings(),
          {
            ...previousSettings,
            ...newSettings,
            privacy: newSettings.privacy
              ? { ...previousSettings.privacy, ...newSettings.privacy }
              : previousSettings.privacy,
            notifications: newSettings.notifications
              ? { ...previousSettings.notifications, ...newSettings.notifications }
              : previousSettings.notifications,
            display: newSettings.display
              ? { ...previousSettings.display, ...newSettings.display }
              : previousSettings.display,
          }
        );
      }

      return { previousSettings };
    },
    onError: (error: any, newSettings, context) => {
      // Rollback on error
      if (context?.previousSettings) {
        queryClient.setQueryData(userSettingsKeys.settings(), context.previousSettings);
      }

      toast({
        title: 'Error',
        description: error.response?.data?.error || 'Failed to update settings',
        variant: 'destructive',
      });
    },
    onSuccess: () => {
      toast({
        title: 'Settings saved',
        description: 'Your settings have been updated successfully.',
      });
    },
    onSettled: () => {
      // Refetch to ensure consistency
      queryClient.invalidateQueries({ queryKey: userSettingsKeys.settings() });
    },
  });
}
