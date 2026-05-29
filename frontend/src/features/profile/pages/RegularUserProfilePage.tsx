import { useAuth } from '@core/contexts/AuthContext';
import { UserBadges } from '@features/users/components/UserBadges';
import { usePublicProfile } from '@features/users/hooks/useUserProfile';
import { Header } from '@shared/components/Header';
import { Bookmark, Eye, FileText, Star, User } from '@shared/icons';
import {
  getProfileRecentComments,
  getProfileStats,
  ProfileRecentCommentsResponse,
  ProfileStats,
} from '@shared/lib/api/profile';
import { parseUtcDate } from '@shared/lib/utils';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Skeleton } from '@shared/ui/skeleton';
import { useEffect, useState } from 'react';
import { Link, Navigate } from 'react-router-dom';

export function RegularUserProfilePage() {
  const { accessToken, user, isAuthenticated, isLoading: authLoading } = useAuth();
  const [stats, setStats] = useState<ProfileStats | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [commentsPage, setCommentsPage] = useState(1);
  const [commentSort, setCommentSort] = useState<'newest' | 'oldest'>('newest');
  const [commentsData, setCommentsData] = useState<ProfileRecentCommentsResponse | null>(null);
  const [commentsLoading, setCommentsLoading] = useState(false);
  const [commentsError, setCommentsError] = useState<string | null>(null);

  // Fetch user badges (CS-41240) - only enable query after stats loads with username
  const {
    data: profileData,
    error: badgesError,
    refetch: refetchBadges,
    isError,
    isLoading: badgesLoading,
  } = usePublicProfile(
    stats?.username || '',
    !!stats?.username // Only enable query when we have a valid username
  );

  useEffect(() => {
    // Log badge loading status for debugging
    if (stats?.username) {
      console.log('[RegularUserProfilePage] Loading badges for username:', stats.username);
      // Only log error if query is active (username exists) and failed
      if (badgesError && isError) {
        console.error('[RegularUserProfilePage] Badge error:', badgesError);
      }
      if (profileData) {
        console.log('[RegularUserProfilePage] Badges loaded:', profileData.badges?.length || 0);
      }
    }
  }, [stats?.username, badgesError, profileData, isError]);

  useEffect(() => {
    async function loadStats() {
      if (!accessToken) {
        setIsLoading(false);
        return;
      }

      try {
        setIsLoading(true);
        setError(null);
        const data = await getProfileStats(accessToken);
        setStats(data);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load profile statistics');
      } finally {
        setIsLoading(false);
      }
    }

    loadStats();
  }, [accessToken]);

  useEffect(() => {
    const abortController = new AbortController();

    async function loadRecentComments() {
      if (!accessToken) return;
      try {
        setCommentsLoading(true);
        setCommentsError(null);
        const data = await getProfileRecentComments(accessToken, commentsPage, 5);
        setCommentsData(data);
      } catch (err) {
        if (err instanceof Error && err.name === 'AbortError') return;
        setCommentsError(err instanceof Error ? err.message : 'Failed to load recent comments');
      } finally {
        setCommentsLoading(false);
      }
    }

    loadRecentComments();
    return () => abortController.abort();
  }, [accessToken, commentsPage]);

  const handleSortChange = (value: 'newest' | 'oldest') => {
    setCommentSort(value);
    setCommentsPage(1); // Reset to first page when sort changes
  };

  if (authLoading) {
    return (
      <div className="min-h-screen bg-background">
        <Header />
        <div className="flex items-center justify-center py-20">
          <div className="text-muted-foreground">Loading...</div>
        </div>
      </div>
    );
  }

  if (!isAuthenticated) {
    return <Navigate to="/auth/login" replace />;
  }

  if (isLoading) {
    return (
      <div className="min-h-screen bg-background">
        <Header />
        <div className="container mx-auto px-4 py-12">
          <div className="max-w-4xl mx-auto space-y-8">
            <Skeleton className="h-12 w-64" />
            <div className="space-y-4">
              <Skeleton className="h-20 w-full" />
              <Skeleton className="h-32 w-full" />
              <Skeleton className="h-24 w-full" />
            </div>
          </div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="min-h-screen bg-background">
        <Header />
        <div className="container mx-auto px-4 py-12">
          <Alert variant="destructive">
            <AlertDescription>{error}</AlertDescription>
          </Alert>
        </div>
      </div>
    );
  }

  if (!stats) {
    return null;
  }

  const formatDate = (dateString: string | null) => {
    if (!dateString) return 'Never';
    return parseUtcDate(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  };

  return (
    <div className="min-h-screen bg-background">
      {/* Header */}
      <Header />

      {/* Hero Section */}
      <section className="py-8 px-4 bg-gradient-to-b from-primary/5 to-transparent border-b border-border/30 animate-in fade-in duration-300">
        <div className="container mx-auto max-w-5xl">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-3">
              <User className="h-8 w-8 text-primary" />
              <div>
                <div className="flex items-center gap-2 flex-wrap">
                  <h1 className="text-3xl md:text-4xl font-bold bg-gradient-to-r from-primary via-purple-500 to-pink-500 bg-clip-text text-transparent">
                    My Profile
                  </h1>
                </div>
                <div className="flex items-center gap-2 text-xs text-muted-foreground mt-1 flex-wrap">
                  {stats.lastLoginAt && <span>Last login: {formatDate(stats.lastLoginAt)}</span>}
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* User Statistics */}
      <section className="py-8 px-4 animate-in fade-in slide-in-from-bottom-4 duration-500">
        <div className="container mx-auto max-w-5xl">
          {/* Activity Statistics */}
          <div className="mb-8">
            <h2 className="text-xl font-semibold mb-4 text-foreground">Activity Statistics</h2>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
              {/* Prompts Created */}
              <Link
                to="/my-prompts"
                className="flex flex-col items-center text-center space-y-1 p-4 rounded-lg hover:bg-muted/50 transition-colors group"
              >
                <FileText className="h-5 w-5 text-primary mb-1 group-hover:scale-110 transition-transform" />
                <div className="text-2xl font-bold text-foreground">{stats.promptsCreated}</div>
                <div className="text-xs text-muted-foreground">Prompts</div>
              </Link>

              {/* Bookmarks */}
              <Link
                to="/bookmarks"
                className="flex flex-col items-center text-center space-y-1 p-4 rounded-lg hover:bg-muted/50 transition-colors group"
              >
                <Bookmark className="h-5 w-5 text-primary mb-1 group-hover:scale-110 transition-transform" />
                <div className="text-2xl font-bold text-foreground">{stats.bookmarkCount}</div>
                <div className="text-xs text-muted-foreground">Bookmarks</div>
              </Link>

              {/* Views */}
              <div className="flex flex-col items-center text-center space-y-1 p-4 rounded-lg">
                <Eye className="h-5 w-5 text-primary mb-1" />
                <div className="text-2xl font-bold text-foreground">
                  {stats.totalViews.toLocaleString()}
                </div>
                <div className="text-xs text-muted-foreground">Views</div>
              </div>
            </div>
          </div>

          {/* Average Rating */}
          {stats.averageRating !== null && stats.averageRating !== undefined && (
            <div className="mb-8 border-t border-border/30 pt-8">
              <h2 className="text-xl font-semibold mb-4 text-foreground">Average Rating</h2>
              <div className="flex items-center gap-4 py-4">
                <Star className="h-6 w-6 text-yellow-500 fill-yellow-500 flex-shrink-0" />
                <div>
                  <div className="flex items-baseline gap-2">
                    <span className="text-3xl font-bold text-foreground">
                      {stats.averageRating?.toFixed(1) ?? 'N/A'}
                    </span>
                    <span className="text-muted-foreground">/ 5.0</span>
                  </div>
                  <p className="text-sm text-muted-foreground">Across all your prompts</p>
                </div>
              </div>
            </div>
          )}

          {/* Badges Section - CS-41240 */}
          <div className="mb-8 border-t border-border/30 pt-8">
            <UserBadges
              badges={profileData?.badges || []}
              showAll={true}
              isOwnProfile={true}
              isLoading={badgesLoading}
              error={isError ? badgesError : null}
              onRetry={refetchBadges}
            />
          </div>

          {/* Recent Comments Section - CS-41244 + CS-41245 */}
          <section
            className="mb-8 border-t border-border/30 pt-8"
            aria-label="Recent comments"
            data-testid="profile-comments-section"
          >
            <div className="flex items-center justify-between mb-4">
              <h2 className="text-xl font-semibold text-foreground">Recent Comments</h2>

              {/* Sort Dropdown - CS-41245 */}
              <Select
                value={commentSort}
                onValueChange={handleSortChange}
                disabled={commentsLoading}
                aria-label="Sort comments by"
              >
                <SelectTrigger className="w-[140px]" data-testid="profile-recent-comments-sort">
                  <SelectValue placeholder="Sort by" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="newest">Newest</SelectItem>
                  <SelectItem value="oldest">Oldest</SelectItem>
                </SelectContent>
              </Select>
            </div>

            {/* Loading State */}
            {commentsLoading && (
              <div className="py-4" role="status" aria-live="polite">
                <Skeleton className="h-20 w-full" />
                <Skeleton className="h-20 w-full mt-2" />
              </div>
            )}

            {/* Error State */}
            {commentsError && !commentsLoading && (
              <Alert variant="destructive" data-testid="profile-comments-error">
                <AlertDescription>
                  {commentsError}
                  <button
                    className="ml-3 underline"
                    onClick={() => setCommentsPage((p) => p)}
                    aria-label="Retry loading comments"
                    data-testid="profile-comments-retry"
                  >
                    Retry
                  </button>
                </AlertDescription>
              </Alert>
            )}

            {/* Comments List */}
            {!commentsLoading && !commentsError && commentsData && (
              <div className="space-y-4" data-testid="profile-comments-list">
                {commentsData.items.length === 0 ? (
                  <p className="text-sm text-muted-foreground">No recent comments yet.</p>
                ) : (
                  commentsData.items.map((item) => (
                    <article
                      key={item.id}
                      className="p-4 rounded-lg border border-border/30"
                      data-testid="profile-comment-item"
                    >
                      <div className="flex items-center gap-3 mb-2">
                        {/* Author avatar */}
                        <div className="h-8 w-8 rounded-full bg-muted flex items-center justify-center text-xs">
                          {(item.authorDisplayName || item.authorUsername)
                            .slice(0, 1)
                            .toUpperCase()}
                        </div>
                        <div className="flex items-center gap-2 text-sm">
                          <span className="font-semibold">
                            {item.authorDisplayName || item.authorUsername}
                          </span>
                          <span className="text-muted-foreground/70">•</span>
                          <time
                            dateTime={item.createdAt}
                            title={parseUtcDate(item.createdAt).toLocaleString()}
                            className="text-muted-foreground text-xs"
                          >
                            {parseUtcDate(item.createdAt).toLocaleDateString('en-US', {
                              year: 'numeric',
                              month: 'long',
                              day: 'numeric',
                            })}
                          </time>
                        </div>
                      </div>
                      <div className="text-sm mb-2 whitespace-pre-wrap break-words">
                        {item.content}
                      </div>
                      <div className="text-xs text-muted-foreground">
                        On prompt:{' '}
                        <Link to={`/prompt/${item.promptId}`} className="underline">
                          {item.promptTitle}
                        </Link>
                      </div>
                    </article>
                  ))
                )}
              </div>
            )}

            {/* Pagination Controls */}
            {!commentsLoading && !commentsError && commentsData && (
              <div className="flex justify-end items-center gap-2 mt-4">
                <button
                  className="px-3 py-1 rounded border border-border/30 disabled:opacity-50"
                  onClick={() => setCommentsPage((p) => Math.max(1, p - 1))}
                  disabled={!commentsData.hasPrev || commentsLoading}
                  aria-label="Previous comments page"
                  aria-disabled={!commentsData.hasPrev || commentsLoading}
                  data-testid="profile-comments-prev"
                >
                  Previous
                </button>
                <button
                  className="px-3 py-1 rounded border border-border/30 disabled:opacity-50"
                  onClick={() => setCommentsPage((p) => p + 1)}
                  disabled={!commentsData.hasNext || commentsLoading}
                  aria-label="Next comments page"
                  aria-disabled={!commentsData.hasNext || commentsLoading}
                  data-testid="profile-comments-next"
                >
                  Next
                </button>
              </div>
            )}
          </section>

          {/* Claim Prompts Section */}
          {/* Claim ownership feature temporarily disabled
          <div className="border-t border-border/30 pt-8">
            <h2 className="text-xl font-semibold mb-4 text-foreground">
              Claim Previous Contributions
            </h2>
            <div className="py-4">
              <p className="text-sm text-muted-foreground mb-4">
                Take ownership of prompts you submitted before creating an account
              </p>
            </div>
          </div>
          */}
        </div>
      </section>
    </div>
  );
}
