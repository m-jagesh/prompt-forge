import { useAuth } from '@core/contexts/AuthContext';
import { ChevronLeft, ChevronRight, TrendingUp, Users } from '@shared/icons';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Card, CardContent } from '@shared/ui/card';
import { Skeleton } from '@shared/ui/skeleton';
import { Link, useParams, useSearchParams } from 'react-router-dom';
import { Avatar } from '../components/Avatar';
import { FollowButton } from '../components/FollowButton';
import { useFollowing } from '../hooks/useUserProfile';

/**
 * Following list page - shows users that a specific user is following
 * FEATURE_026: Public user profiles - Following list
 */
export function FollowingPage() {
  const { userId } = useParams<{ userId: string }>();
  const [searchParams, setSearchParams] = useSearchParams();
  const { user } = useAuth();

  const page = parseInt(searchParams.get('page') || '1', 10);
  const pageSize = 20;

  const { data, isLoading, error } = useFollowing(userId!, page, pageSize);

  const handlePageChange = (newPage: number) => {
    setSearchParams({ page: newPage.toString() });
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  if (isLoading) {
    return <FollowingListSkeleton />;
  }

  if (error || !data) {
    return (
      <div className="container max-w-4xl py-8">
        <Alert variant="destructive">
          <AlertDescription>
            Failed to load following list. Please try again later.
          </AlertDescription>
        </Alert>
      </div>
    );
  }

  return (
    <div className="container max-w-4xl py-8">
      {/* Header */}
      <div className="mb-6">
        <h1 className="text-3xl font-bold mb-2 flex items-center gap-2">
          <Users className="h-8 w-8" />
          Following
        </h1>
        <p className="text-muted-foreground">
          Following {data.total} {data.total === 1 ? 'user' : 'users'}
        </p>
      </div>

      {/* User List */}
      {data.users.length === 0 ? (
        <Card>
          <CardContent className="pt-6">
            <div className="text-center py-12">
              <Users className="h-12 w-12 mx-auto mb-4 text-muted-foreground" />
              <p className="text-lg font-medium mb-2">Not following anyone yet</p>
              <p className="text-sm text-muted-foreground">
                When this user follows someone, they'll appear here
              </p>
            </div>
          </CardContent>
        </Card>
      ) : (
        <div className="space-y-4">
          {data.users.map((followedUser) => (
            <UserCard
              key={followedUser.userId}
              user={followedUser}
              isOwnProfile={user?.id === followedUser.userId}
            />
          ))}
        </div>
      )}

      {/* Pagination */}
      {data.total > pageSize && (
        <div className="mt-8 flex items-center justify-between">
          <Button
            variant="outline"
            onClick={() => handlePageChange(page - 1)}
            disabled={page === 1}
          >
            <ChevronLeft className="h-4 w-4 mr-2" />
            Previous
          </Button>

          <div className="text-sm text-muted-foreground">
            Page {page} of {Math.ceil(data.total / pageSize)}
          </div>

          <Button
            variant="outline"
            onClick={() => handlePageChange(page + 1)}
            disabled={!data.hasMore}
          >
            Next
            <ChevronRight className="h-4 w-4 ml-2" />
          </Button>
        </div>
      )}
    </div>
  );
}

interface UserCardProps {
  user: {
    userId: string;
    username: string;
    displayName: string | null;
    reputationScore: number;
    followerCount: number;
    isFollowing: boolean;
  };
  isOwnProfile: boolean;
}

function UserCard({ user, isOwnProfile }: UserCardProps) {
  return (
    <Card className="hover:bg-accent/50 transition-colors">
      <CardContent className="pt-6">
        <div className="flex items-center justify-between gap-4">
          {/* User Info */}
          <Link to={`/users/${user.username}`} className="flex items-center gap-4 flex-1 min-w-0">
            {/* Avatar */}
            <Avatar
              src={(user as any).avatarUrl}
              alt={`${user.displayName || user.username}'s avatar`}
              fallbackText={user.displayName || user.username}
              size="lg"
              className="flex-shrink-0"
            />

            {/* Details */}
            <div className="flex-1 min-w-0">
              <div className="font-semibold truncate">{user.displayName || user.username}</div>
              <div className="text-sm text-muted-foreground">@{user.username}</div>
              <div className="flex items-center gap-4 mt-1 text-xs text-muted-foreground">
                <div className="flex items-center gap-1">
                  <TrendingUp className="h-3 w-3" />
                  {user.reputationScore} reputation
                </div>
                <div className="flex items-center gap-1">
                  <Users className="h-3 w-3" />
                  {user.followerCount} followers
                </div>
              </div>
            </div>
          </Link>

          {/* Follow Button */}
          {!isOwnProfile && (
            <FollowButton
              userId={user.userId}
              username={user.username}
              isFollowing={user.isFollowing}
              size="sm"
            />
          )}
        </div>
      </CardContent>
    </Card>
  );
}

function FollowingListSkeleton() {
  return (
    <div className="container max-w-4xl py-8 space-y-6">
      <div>
        <Skeleton className="h-10 w-48 mb-2" />
        <Skeleton className="h-4 w-32" />
      </div>
      <div className="space-y-4">
        {[1, 2, 3, 4, 5].map((i) => (
          <Card key={i}>
            <CardContent className="pt-6">
              <div className="flex items-center gap-4">
                <Skeleton className="h-12 w-12 rounded-full" />
                <div className="flex-1 space-y-2">
                  <Skeleton className="h-5 w-32" />
                  <Skeleton className="h-4 w-24" />
                </div>
                <Skeleton className="h-9 w-24" />
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}
