import { useAuth } from '@core/contexts/AuthContext';
import { CalendarDays, FileText, MessageSquare, Settings, TrendingUp, Users } from '@shared/icons';
import { Alert, AlertDescription, AlertTitle } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardHeader } from '@shared/ui/card';
import { Skeleton } from '@shared/ui/skeleton';
import { formatDistanceToNow } from 'date-fns';
import { Link } from 'react-router-dom';
import { Avatar } from '../components/Avatar';
import { UserBadges } from '../components/UserBadges';
import { usePublicProfile } from '../hooks/useUserProfile';

/**
 * My Profile Page - Display current user's own profile with badges
 * FEATURE: CS-41240 - Badge Display on My Profile Page
 *
 * Requirements:
 * - Display user profile information (avatar, name, bio, stats)
 * - Show earned badges with interactive badge grid
 * - Responsive layout (mobile, tablet, desktop)
 * - Empty state for 0 badges
 * - Error handling with retry
 */
export function MyProfilePage() {
  const { user } = useAuth();

  // KNOWN ISSUE (CS-41240): Using email as username parameter
  // This works because backend's PublicProfileController accepts email and looks up user
  // Alternative: Add /api/v2/profile/me endpoint OR extract username from /api/v2/profile/stats
  // For now, this is the interim solution until username is added to AuthContext
  const { data: profile, isLoading, error, refetch } = usePublicProfile(user?.email || '');

  if (isLoading) {
    return <ProfileSkeleton />;
  }

  if (error || !profile) {
    return (
      <div className="container max-w-4xl py-8">
        <Alert variant="destructive">
          <AlertTitle>Unable to Load Profile</AlertTitle>
          <AlertDescription className="space-y-2">
            <p>We couldn't load your profile. Please try again.</p>
            <Button variant="outline" size="sm" onClick={() => refetch()}>
              Retry
            </Button>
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

            {/* Settings Button */}
            <Link to="/settings">
              <Button variant="outline" size="sm">
                <Settings className="h-4 w-4 mr-2" />
                Settings
              </Button>
            </Link>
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
          icon={<Users className="h-5 w-5" />}
          label="Followers"
          value={profile.stats.followerCount}
          color="text-purple-600"
        />
      </div>

      {/* Badges Section - CS-41240 */}
      <div className="mb-6">
        <UserBadges
          badges={profile.badges || []}
          showAll={true}
          isOwnProfile={true}
          isLoading={false}
          error={error}
          onRetry={refetch}
        />
      </div>
    </div>
  );
}

/**
 * Stat card component for profile stats
 */
interface StatCardProps {
  icon: React.ReactNode;
  label: string;
  value: number;
  color: string;
}

function StatCard({ icon, label, value, color }: StatCardProps) {
  return (
    <Card>
      <CardContent className="pt-6">
        <div className="flex items-center gap-3">
          <div className={`${color}`}>{icon}</div>
          <div>
            <p className="text-2xl font-bold">{value.toLocaleString()}</p>
            <p className="text-sm text-muted-foreground">{label}</p>
          </div>
        </div>
      </CardContent>
    </Card>
  );
}

/**
 * Profile loading skeleton
 */
function ProfileSkeleton() {
  return (
    <div className="container max-w-5xl py-8">
      <Card className="mb-6">
        <CardHeader className="pb-4">
          <div className="flex items-start gap-4">
            <Skeleton className="h-24 w-24 rounded-full" />
            <div className="space-y-3 flex-1">
              <Skeleton className="h-8 w-48" />
              <Skeleton className="h-4 w-32" />
              <Skeleton className="h-4 w-96" />
              <Skeleton className="h-4 w-64" />
            </div>
          </div>
        </CardHeader>
      </Card>

      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
        {[...Array(4)].map((_, i) => (
          <Card key={i}>
            <CardContent className="pt-6">
              <Skeleton className="h-16 w-full" />
            </CardContent>
          </Card>
        ))}
      </div>

      <Card>
        <CardHeader>
          <Skeleton className="h-6 w-32" />
        </CardHeader>
        <CardContent>
          <div className="flex flex-wrap gap-2">
            {[...Array(6)].map((_, i) => (
              <Skeleton key={i} className="h-32 w-32 rounded-lg" />
            ))}
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
