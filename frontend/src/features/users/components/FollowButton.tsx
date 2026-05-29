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
import { Button } from '@shared/ui/button';
import { Loader2, UserMinus, UserPlus } from '@shared/icons';
import { useState } from 'react';
import { useFollowUser, useUnfollowUser } from '../hooks/useUserProfile';

interface FollowButtonProps {
  userId: string;
  username: string;
  isFollowing: boolean;
  followerCount?: number;
  variant?: 'default' | 'outline' | 'ghost';
  size?: 'default' | 'sm' | 'lg' | 'icon';
  showCount?: boolean;
  requireConfirmation?: boolean;
}

/**
 * Follow/Unfollow button with optimistic updates
 * FEATURE_026: Public user profiles - Follow button component
 */
export function FollowButton({
  userId,
  username,
  isFollowing,
  followerCount,
  variant = 'default',
  size = 'default',
  showCount = false,
  requireConfirmation = true,
}: FollowButtonProps) {
  const followMutation = useFollowUser();
  const unfollowMutation = useUnfollowUser();
  const [showUnfollowDialog, setShowUnfollowDialog] = useState(false);

  const isLoading = followMutation.isPending || unfollowMutation.isPending;

  const handleFollow = () => {
    followMutation.mutate(userId);
  };

  const handleUnfollow = () => {
    if (requireConfirmation && isFollowing) {
      setShowUnfollowDialog(true);
    } else {
      unfollowMutation.mutate(userId);
    }
  };

  const confirmUnfollow = () => {
    unfollowMutation.mutate(userId);
    setShowUnfollowDialog(false);
  };

  const handleClick = () => {
    if (isFollowing) {
      handleUnfollow();
    } else {
      handleFollow();
    }
  };

  return (
    <>
      <Button
        variant={isFollowing ? 'outline' : variant}
        size={size}
        onClick={handleClick}
        disabled={isLoading}
        className="gap-2"
      >
        {isLoading ? (
          <Loader2 className="h-4 w-4 animate-spin" />
        ) : isFollowing ? (
          <UserMinus className="h-4 w-4" />
        ) : (
          <UserPlus className="h-4 w-4" />
        )}
        {isFollowing ? 'Following' : 'Follow'}
        {showCount && followerCount !== undefined && (
          <span className="text-muted-foreground">({followerCount})</span>
        )}
      </Button>

      <AlertDialog open={showUnfollowDialog} onOpenChange={setShowUnfollowDialog}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>Unfollow {username}?</AlertDialogTitle>
            <AlertDialogDescription>
              Are you sure you want to unfollow @{username}? You will no longer see their activity
              in your feed.
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Cancel</AlertDialogCancel>
            <AlertDialogAction onClick={confirmUnfollow}>Unfollow</AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </>
  );
}
