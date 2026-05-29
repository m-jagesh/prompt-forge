import { useAuth } from '@core/contexts/AuthContext';
import { CalendarDays, FileText, MessageSquare, ThumbsUp, TrendingUp, Users } from '@shared/icons';
import { Alert, AlertDescription, AlertTitle } from '@shared/ui/alert';
import { Badge } from '@shared/ui/badge';
import { Card, CardContent, CardHeader } from '@shared/ui/card';
import { Skeleton } from '@shared/ui/skeleton';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@shared/ui/tabs';
import { formatDistanceToNow } from 'date-fns';
import { Link, useParams } from 'react-router-dom';
import { Avatar } from '../components/Avatar';
import { FollowButton } from '../components/FollowButton';
import { UserBadges } from '../components/UserBadges';
import { useFollowStatus, usePublicProfile } from '../hooks/useUserProfile';

/**
 * Public user profile page
 * FEATURE_026: Public user profiles - Profile display page
 */
export function PublicUserProfilePage() {
  const { username } = useParams<{ username: string }>();
  const { user } = useAuth();
  const { data: profile, isLoading, error } = usePublicProfile(username!);
  const { data: followStatus } = useFollowStatus(profile?.userId);

  const isOwnProfile = user?.id === profile?.userId;

  if (isLoading) {
    return <ProfileSkeleton />;
  }

  if (error || !profile) {
    return (
      <div className="container max-w-4xl py-8">
        <Alert variant="destructive">
          <AlertTitle>Profile Not Found</AlertTitle>
          <AlertDescription>
            The user profile you're looking for doesn't exist or is set to private.
          </AlertDescription>
        </Alert>
      </div>
    );
  }

  return (
    <div className="container max-w-5xl py-8">
      {/* Profile Header */}
      <Card className="mb-6">
        <CardHeader className="pb-4">
          <div className="flex items-start justify-between gap-4">
            <div className="flex gap-4">
              {/* User Avatar */}
              <Avatar
                src={profile.avatarUrl}
                alt={`${profile.displayName}'s avatar`}
                fallbackText={profile.displayName}
                size="xl"
              />

              {/* User Info */}
              <div className="space-y-2">
                <div>
                  <h1 className="text-2xl font-bold">{profile.displayName}</h1>
                  <p className="text-muted-foreground">@{profile.username}</p>
                </div>
                {profile.bio && (
                  <p className="text-sm max-w-2xl text-muted-foreground">{profile.bio}</p>
                )}
                <div className="flex items-center gap-4 text-sm text-muted-foreground">
                  <div className="flex items-center gap-1">
                    <CalendarDays className="h-4 w-4" />
                    Joined {formatDistanceToNow(new Date(profile.joinedAt), { addSuffix: true })}
                  </div>
                </div>
              </div>
            </div>

            {/* Follow Button */}
            {!isOwnProfile && followStatus && (
              <FollowButton
                userId={profile.userId}
                username={profile.username}
                isFollowing={followStatus.isFollowing}
                followerCount={profile.stats.followerCount}
                showCount
              />
            )}
          </div>
        </CardHeader>
      </Card>

      {/* Stats Grid */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
        <StatCard
          icon={<TrendingUp className="h-5 w-5" />}
          label="Reputation"
          value={profile.reputationScore}
          color="text-yellow-600"
        />
        <StatCard
          icon={<FileText className="h-5 w-5" />}
          label="Prompts"
          value={profile.stats.promptCount}
          color="text-blue-600"
        />
        <StatCard
          icon={<MessageSquare className="h-5 w-5" />}
          label="Comments"
          value={profile.stats.commentCount}
          color="text-green-600"
        />
        <StatCard
          icon={<ThumbsUp className="h-5 w-5" />}
          label="Upvotes"
          value={profile.stats.upvotesReceived}
          color="text-purple-600"
        />
      </div>

      {/* Social Stats */}
      <div className="grid grid-cols-2 gap-4 mb-6">
        <Link to={`/users/${profile.userId}/followers`}>
          <Card className="hover:bg-accent/50 cursor-pointer transition-colors">
            <CardContent className="pt-6">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-2xl font-bold">{profile.stats.followerCount}</p>
                  <p className="text-sm text-muted-foreground">Followers</p>
                </div>
                <Users className="h-8 w-8 text-muted-foreground" />
              </div>
            </CardContent>
          </Card>
        </Link>
        <Link to={`/users/${profile.userId}/following`}>
          <Card className="hover:bg-accent/50 cursor-pointer transition-colors">
            <CardContent className="pt-6">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-2xl font-bold">{profile.stats.followingCount}</p>
                  <p className="text-sm text-muted-foreground">Following</p>
                </div>
                <Users className="h-8 w-8 text-muted-foreground" />
              </div>
            </CardContent>
          </Card>
        </Link>
      </div>

      {/* Badges */}
      {profile.badges.length > 0 && <UserBadges badges={profile.badges} maxDisplay={10} />}

      {/* Content Tabs */}
      <Tabs defaultValue="prompts" className="space-y-4">
        <TabsList className="grid w-full grid-cols-2">
          <TabsTrigger value="prompts">Prompts ({profile.recentPrompts.length})</TabsTrigger>
          <TabsTrigger value="comments">Comments ({profile.recentComments.length})</TabsTrigger>
        </TabsList>

        <TabsContent value="prompts" className="space-y-4">
          {profile.recentPrompts.length === 0 ? (
            <EmptyState message="No prompts yet" />
          ) : (
            profile.recentPrompts.map((prompt) => (
              <Card key={prompt.id} className="hover:bg-accent/50 transition-colors">
                <CardContent className="pt-6">
                  <h3 className="font-semibold mb-2">{prompt.title}</h3>
                  <div className="flex items-center gap-4 text-sm text-muted-foreground">
                    <Badge variant="outline">{prompt.category}</Badge>
                    <div className="flex items-center gap-1">
                      <ThumbsUp className="h-3.5 w-3.5" />
                      {prompt.upvotes}
                    </div>
                    <div className="flex items-center gap-1">
                      <MessageSquare className="h-3.5 w-3.5" />
                      {prompt.commentCount}
                    </div>
                    <span>
                      {formatDistanceToNow(new Date(prompt.createdAt), { addSuffix: true })}
                    </span>
                  </div>
                </CardContent>
              </Card>
            ))
          )}
        </TabsContent>

        <TabsContent value="comments" className="space-y-4">
          {profile.recentComments.length === 0 ? (
            <EmptyState message="No comments yet" />
          ) : (
            profile.recentComments.map((comment) => (
              <Card key={comment.id} className="hover:bg-accent/50 transition-colors">
                <CardContent className="pt-6">
                  <p className="mb-2 text-sm">{comment.content}</p>
                  <div className="flex items-center gap-4 text-sm text-muted-foreground">
                    <span className="font-medium">on: {comment.promptTitle}</span>
                    <div className="flex items-center gap-1">
                      <ThumbsUp className="h-3.5 w-3.5" />
                      {comment.upvotes}
                    </div>
                    <span>
                      {formatDistanceToNow(new Date(comment.createdAt), { addSuffix: true })}
                    </span>
                  </div>
                </CardContent>
              </Card>
            ))
          )}
        </TabsContent>
      </Tabs>
    </div>
  );
}

function StatCard({
  icon,
  label,
  value,
  color,
}: {
  icon: React.ReactNode;
  label: string;
  value: number;
  color: string;
}) {
  return (
    <Card>
      <CardContent className="pt-6">
        <div className="flex items-center justify-between">
          <div>
            <p className="text-2xl font-bold">{value.toLocaleString()}</p>
            <p className="text-sm text-muted-foreground">{label}</p>
          </div>
          <div className={color}>{icon}</div>
        </div>
      </CardContent>
    </Card>
  );
}

function EmptyState({ message }: { message: string }) {
  return (
    <Card>
      <CardContent className="pt-6">
        <p className="text-center text-muted-foreground">{message}</p>
      </CardContent>
    </Card>
  );
}

function ProfileSkeleton() {
  return (
    <div className="container max-w-5xl py-8 space-y-6">
      <Card>
        <CardHeader>
          <div className="flex items-start gap-4">
            <Skeleton className="h-20 w-20 rounded-full" />
            <div className="space-y-2 flex-1">
              <Skeleton className="h-8 w-48" />
              <Skeleton className="h-4 w-32" />
              <Skeleton className="h-4 w-full max-w-md" />
            </div>
          </div>
        </CardHeader>
      </Card>
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
        {[1, 2, 3, 4].map((i) => (
          <Card key={i}>
            <CardContent className="pt-6">
              <Skeleton className="h-12 w-full" />
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}
