import { getUnreadCount } from '@core/api/activityFeed';
import { useAuth } from '@core/contexts/AuthContext';
import { useQuery } from '@tanstack/react-query';

/**
 * Hook to fetch unread activity count
 * FEATURE_026: Activity feed unread count
 * Only fetches when user is authenticated
 */
export function useUnreadActivityCount() {
  const { isAuthenticated } = useAuth();

  return useQuery({
    queryKey: ['activity-unread-count'],
    queryFn: getUnreadCount,
    enabled: isAuthenticated, // Only fetch when user is authenticated
    refetchInterval: 60000, // Refetch every minute
    staleTime: 30000, // Consider stale after 30 seconds
  });
}
