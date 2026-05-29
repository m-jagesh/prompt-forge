import {
  emailSettingsApi,
  type EmailConfiguration,
  type UpdateEmailConfigurationRequest,
} from '@core/api/v2/admin/emailSettings';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { toast } from 'sonner';

/**
 * Query key for email configuration
 */
const EMAIL_CONFIG_KEY = ['admin', 'email-configuration'] as const;

/**
 * Hook to fetch email configuration
 */
export function useEmailConfiguration() {
  return useQuery({
    queryKey: EMAIL_CONFIG_KEY,
    queryFn: () => emailSettingsApi.getConfiguration(),
    staleTime: 5 * 60 * 1000, // 5 minutes - matches backend cache
    retry: 2,
  });
}

/**
 * Hook to update email configuration
 */
export function useUpdateEmailConfiguration() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (config: UpdateEmailConfigurationRequest) =>
      emailSettingsApi.updateConfiguration(config),
    onSuccess: (data) => {
      // Update the cache with new data
      queryClient.setQueryData<EmailConfiguration>(EMAIL_CONFIG_KEY, data);

      // Also invalidate to ensure fresh data
      queryClient.invalidateQueries({ queryKey: EMAIL_CONFIG_KEY });

      toast.success('Email settings updated successfully');
    },
    onError: (error: any) => {
      const message = error?.response?.data?.message || 'Failed to update email settings';
      toast.error(message);
    },
  });
}

/**
 * Hook to test email configuration
 */
export function useTestEmailConfiguration() {
  return useMutation({
    mutationFn: (testEmail: string) =>
      emailSettingsApi.testConfiguration({ testEmailAddress: testEmail }),
    onSuccess: (data) => {
      toast.success(data.message || 'Test email sent successfully');
    },
    onError: (error: any) => {
      const message = error?.response?.data?.message || 'Failed to send test email';
      toast.error(message);
    },
  });
}
