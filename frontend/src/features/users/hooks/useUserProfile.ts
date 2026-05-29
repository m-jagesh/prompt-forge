import * as usersApi from '@core/api/users';
import { useToast } from '@shared/hooks/use-toast';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

/**
 * Custom hooks for user profiles
 * FEATURE_026: Public user profiles
 */

// Query keys
export const userProfileKeys = {
  all: ['user-profiles'] as const,
  profile: (username: string) => [...userProfileKeys.all, 'profile', username] as const,
  followers: (userId: string, page: number) =>
    [...userProfileKeys.all, 'followers', userId, page] as const,
  following: (userId: string, page: number) =>
    [...userProfileKeys.all, 'following', userId, page] as const,
  followStatus: (userId: string) => [...userProfileKeys.all, 'follow-status', userId] as const,
};

/**
 * Hook to fetch a user's public profile
 */
export function usePublicProfile(username: string, enabled: boolean = true) {
  return useQuery({
    queryKey: userProfileKeys.profile(username),
    queryFn: () => usersApi.getPublicProfile(username),
    staleTime: 2 * 60 * 1000, // 2 minutes
    retry: 1,
    enabled: enabled && !!username, // Only run query if enabled and username exists
  });
}

/**
 * Hook to fetch a user's followers (paginated)
 */
export function useFollowers(userId: string, page: number = 1, pageSize: number = 20) {
  return useQuery({
    queryKey: userProfileKeys.followers(userId, page),
    queryFn: () => usersApi.getFollowers(userId, page, pageSize),
    staleTime: 1 * 60 * 1000, // 1 minute
    enabled: !!userId,
  });
}

/**
 * Hook to fetch users that a user is following (paginated)
 */
export function useFollowing(userId: string, page: number = 1, pageSize: number = 20) {
  return useQuery({
    queryKey: userProfileKeys.following(userId, page),
    queryFn: () => usersApi.getFollowing(userId, page, pageSize),
    staleTime: 1 * 60 * 1000, // 1 minute
    enabled: !!userId,
  });
}

/**
 * Hook to check follow status
 */
export function useFollowStatus(userId: string) {
  return useQuery({
    queryKey: userProfileKeys.followStatus(userId),
    queryFn: () => usersApi.getFollowStatus(userId),
    staleTime: 30 * 1000, // 30 seconds
    enabled: !!userId,
  });
}

/**
 * Hook to update the current user's profile
 */
export function useUpdateProfile() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: usersApi.updateProfile,
    onSuccess: () => {
      // Invalidate all profile queries to refetch
      queryClient.invalidateQueries({ queryKey: userProfileKeys.all });
      toast({
        title: 'Profile updated',
        description: 'Your profile has been updated successfully.',
      });
    },
    onError: (error: any) => {
      toast({
        title: 'Error',
        description: error.response?.data?.error || 'Failed to update profile',
        variant: 'destructive',
      });
    },
  });
}

/**
 * Hook to follow a user with optimistic updates
 */
export function useFollowUser() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: usersApi.followUser,
    onMutate: async (userId) => {
      // Cancel outgoing queries
      await queryClient.cancelQueries({ queryKey: userProfileKeys.followStatus(userId) });

      // Snapshot previous value
      const previousStatus = queryClient.getQueryData<usersApi.FollowStatusResponse>(
        userProfileKeys.followStatus(userId)
      );

      // Optimistically update
      queryClient.setQueryData<usersApi.FollowStatusResponse>(
        userProfileKeys.followStatus(userId),
        { isFollowing: true }
      );

      return { previousStatus, userId };
    },
    onError: (error: any, userId, context) => {
      // Rollback on error
      if (context?.previousStatus) {
        queryClient.setQueryData(userProfileKeys.followStatus(userId), context.previousStatus);
      }

      const errorMessage = error.response?.data?.error || 'Failed to follow user';
      toast({
        title: 'Error',
        description: errorMessage,
        variant: 'destructive',
      });
    },
    onSettled: (data, error, userId) => {
      // Refetch to ensure consistency
      queryClient.invalidateQueries({ queryKey: userProfileKeys.followStatus(userId) });
      queryClient.invalidateQueries({ queryKey: userProfileKeys.all });
    },
  });
}

/**
 * Hook to unfollow a user with optimistic updates
 */
export function useUnfollowUser() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: usersApi.unfollowUser,
    onMutate: async (userId) => {
      await queryClient.cancelQueries({ queryKey: userProfileKeys.followStatus(userId) });

      const previousStatus = queryClient.getQueryData<usersApi.FollowStatusResponse>(
        userProfileKeys.followStatus(userId)
      );

      queryClient.setQueryData<usersApi.FollowStatusResponse>(
        userProfileKeys.followStatus(userId),
        { isFollowing: false }
      );

      return { previousStatus, userId };
    },
    onError: (error: any, userId, context) => {
      if (context?.previousStatus) {
        queryClient.setQueryData(userProfileKeys.followStatus(userId), context.previousStatus);
      }

      toast({
        title: 'Error',
        description: error.response?.data?.error || 'Failed to unfollow user',
        variant: 'destructive',
      });
    },
    onSettled: (data, error, userId) => {
      queryClient.invalidateQueries({ queryKey: userProfileKeys.followStatus(userId) });
      queryClient.invalidateQueries({ queryKey: userProfileKeys.all });
    },
  });
}

/**
 * Hook to upload user avatar
 * FEATURE_026: Avatar upload
 */
export function useUploadAvatar() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: (file: File) => usersApi.uploadAvatar(file),
    onSuccess: (data) => {
      toast({
        title: 'Success',
        description: 'Avatar uploaded successfully',
      });
      // Invalidate all profile queries to refetch with new avatar
      queryClient.invalidateQueries({ queryKey: userProfileKeys.all });
    },
    onError: (error: any) => {
      toast({
        title: 'Error',
        description: error.response?.data?.message || 'Failed to upload avatar',
        variant: 'destructive',
      });
    },
  });
}

/**
 * Hook to delete user avatar
 * FEATURE_026: Avatar delete
 */
export function useDeleteAvatar() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  return useMutation({
    mutationFn: () => usersApi.deleteAvatar(),
    onSuccess: () => {
      toast({
        title: 'Success',
        description: 'Avatar deleted successfully',
      });
      // Invalidate all profile queries to refetch without avatar
      queryClient.invalidateQueries({ queryKey: userProfileKeys.all });
    },
    onError: (error: any) => {
      toast({
        title: 'Error',
        description: error.response?.data?.message || 'Failed to delete avatar',
        variant: 'destructive',
      });
    },
  });
}
