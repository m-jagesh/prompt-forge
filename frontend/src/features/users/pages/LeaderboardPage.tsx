import { useAuth } from '@core/contexts/AuthContext';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Card } from '@shared/ui/card';
import { Skeleton } from '@shared/ui/skeleton';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@shared/ui/tabs';
import { Award, Circle, Crown, Medal, Sprout, Star, Trophy, Zap } from '@shared/icons';
import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useLeaderboard, useMyRank, useTierStatistics } from '../hooks/useLeaderboard';

/**
 * Leaderboard Page - Shows top users ranked by reputation score.
 * FEATURE_026: Reputation tiers and leaderboard.
 */
export function LeaderboardPage() {
  const { user } = useAuth();
  const [page, setPage] = useState(1);
  const [selectedTier, setSelectedTier] = useState<string | undefined>(undefined);
  const pageSize = 50;

  const { data: leaderboard, isLoading: isLoadingLeaderboard } = useLeaderboard(
    page,
    pageSize,
    selectedTier
  );
  const { data: tierStats, isLoading: isLoadingTiers } = useTierStatistics();
  const { data: myRank } = useMyRank();

  const getTierIcon = (iconName: string) => {
    const icons: Record<string, React.ElementType> = {
      Sprout,
      Star,
      Zap,
      Award,
      Crown,
      Trophy,
      Circle,
    };
    return icons[iconName] || Circle;
  };

  const handleTierFilter = (tier: string) => {
    setSelectedTier(tier === 'all' ? undefined : tier);
    setPage(1);
  };

  return (
    <div className="container mx-auto px-4 py-8 max-w-6xl">
      {/* Header */}
      <div className="mb-8">
        <div className="flex items-center gap-3 mb-2">
          <Trophy className="h-8 w-8 text-yellow-500" />
          <h1 className="text-3xl font-bold">Leaderboard</h1>
        </div>
        <p className="text-muted-foreground">Top contributors ranked by reputation score</p>
      </div>

      {/* My Rank Card */}
      {user && myRank && (
        <Card className="p-4 mb-6 bg-primary/5 border-primary/20">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm text-muted-foreground">Your Rank</p>
              <p className="text-2xl font-bold">#{myRank.rank}</p>
            </div>
            <Medal className="h-8 w-8 text-primary" />
          </div>
        </Card>
      )}

      {/* Tier Statistics */}
      {tierStats && (
        <Card className="p-6 mb-6">
          <h2 className="text-xl font-semibold mb-4">Reputation Tiers</h2>
          <Tabs defaultValue="all" onValueChange={handleTierFilter}>
            <TabsList className="grid w-full grid-cols-7">
              <TabsTrigger value="all">All</TabsTrigger>
              {tierStats.tiers.map((tier) => {
                const Icon = getTierIcon(tier.iconName);
                return (
                  <TabsTrigger key={tier.name} value={tier.name}>
                    <Icon className={`h-4 w-4 mr-1 ${tier.colorClass}`} />
                    {tier.name}
                  </TabsTrigger>
                );
              })}
            </TabsList>

            <TabsContent value="all" className="mt-4">
              <div className="grid grid-cols-2 md:grid-cols-3 gap-4">
                {tierStats.tiers.map((tier) => {
                  const Icon = getTierIcon(tier.iconName);
                  return (
                    <div key={tier.name} className="flex items-center gap-3 p-3 rounded-lg border">
                      <Icon className={`h-6 w-6 ${tier.colorClass}`} />
                      <div>
                        <p className="font-medium">{tier.name}</p>
                        <p className="text-sm text-muted-foreground">{tier.userCount} users</p>
                        <p className="text-xs text-muted-foreground">{tier.minScore}+ pts</p>
                      </div>
                    </div>
                  );
                })}
              </div>
            </TabsContent>

            {tierStats.tiers.map((tier) => (
              <TabsContent key={tier.name} value={tier.name} className="mt-4">
                <div className="flex items-center gap-3 p-4 rounded-lg border bg-muted/30">
                  <div className={`p-3 rounded-full ${tier.colorClass} bg-current/10`}>
                    {React.createElement(getTierIcon(tier.iconName), {
                      className: `h-8 w-8 ${tier.colorClass}`,
                    })}
                  </div>
                  <div>
                    <h3 className="text-lg font-semibold">{tier.name}</h3>
                    <p className="text-sm text-muted-foreground">
                      {tier.minScore}
                      {tier.maxScore ? ` - ${tier.maxScore}` : '+'} reputation points
                    </p>
                    <p className="text-sm text-muted-foreground mt-1">
                      {tier.userCount} users in this tier
                    </p>
                  </div>
                </div>
              </TabsContent>
            ))}
          </Tabs>
        </Card>
      )}

      {/* Leaderboard Table */}
      <Card className="p-6">
        <h2 className="text-xl font-semibold mb-4">
          {selectedTier ? `${selectedTier} Leaderboard` : 'Global Leaderboard'}
        </h2>

        {isLoadingLeaderboard ? (
          <div className="space-y-3">
            {Array.from({ length: 10 }).map((_, i) => (
              <Skeleton key={i} className="h-16 w-full" />
            ))}
          </div>
        ) : leaderboard && leaderboard.leaders.length > 0 ? (
          <>
            <div className="space-y-2">
              {leaderboard.leaders.map((leader) => {
                const Icon = getTierIcon(leader.tierIcon);
                const isCurrentUser = user?.userId === leader.userId;

                return (
                  <div
                    key={leader.userId}
                    className={`flex items-center gap-4 p-4 rounded-lg border transition-colors hover:bg-muted/50 ${
                      isCurrentUser ? 'bg-primary/5 border-primary/30' : ''
                    }`}
                  >
                    {/* Rank */}
                    <div className="flex-shrink-0 w-12 text-center">
                      {leader.rank <= 3 ? (
                        <Trophy
                          className={`h-6 w-6 mx-auto ${
                            leader.rank === 1
                              ? 'text-yellow-500'
                              : leader.rank === 2
                                ? 'text-gray-400'
                                : 'text-amber-600'
                          }`}
                        />
                      ) : (
                        <span className="text-lg font-semibold text-muted-foreground">
                          #{leader.rank}
                        </span>
                      )}
                    </div>

                    {/* Avatar */}
                    <div className="flex-shrink-0">
                      <div className="h-12 w-12 rounded-full bg-gradient-to-br from-primary/20 to-primary/5 flex items-center justify-center text-xl font-semibold">
                        {leader.displayName?.[0] || leader.username[0]}
                      </div>
                    </div>

                    {/* User Info */}
                    <div className="flex-1 min-w-0">
                      <Link
                        to={`/users/${leader.username}`}
                        className="font-semibold hover:underline"
                      >
                        {leader.displayName || leader.username}
                      </Link>
                      <div className="flex items-center gap-2 mt-1">
                        <Badge variant="secondary" className="text-xs">
                          <Icon className="h-3 w-3 mr-1" />
                          {leader.reputationTier}
                        </Badge>
                        {leader.badgeCount > 0 && (
                          <span className="text-xs text-muted-foreground">
                            {leader.badgeCount} badges
                          </span>
                        )}
                      </div>
                    </div>

                    {/* Stats */}
                    <div className="hidden md:flex items-center gap-6 text-sm">
                      <div className="text-center">
                        <div className="font-semibold">{leader.promptsCreated}</div>
                        <div className="text-xs text-muted-foreground">Prompts</div>
                      </div>
                      <div className="text-center">
                        <div className="font-semibold">{leader.commentsPosted}</div>
                        <div className="text-xs text-muted-foreground">Comments</div>
                      </div>
                      <div className="text-center">
                        <div className="font-semibold">{leader.totalUpvotes}</div>
                        <div className="text-xs text-muted-foreground">Upvotes</div>
                      </div>
                    </div>

                    {/* Reputation Score */}
                    <div className="flex-shrink-0 text-right">
                      <div className="text-2xl font-bold text-primary">
                        {leader.reputationScore.toLocaleString()}
                      </div>
                      <div className="text-xs text-muted-foreground">reputation</div>
                    </div>
                  </div>
                );
              })}
            </div>

            {/* Pagination */}
            <div className="flex items-center justify-between mt-6">
              <Button
                variant="outline"
                onClick={() => setPage((p) => Math.max(1, p - 1))}
                disabled={page === 1}
              >
                Previous
              </Button>

              <span className="text-sm text-muted-foreground">
                Page {page}{' '}
                {leaderboard.totalCount > 0 && `of ${Math.ceil(leaderboard.totalCount / pageSize)}`}
              </span>

              <Button
                variant="outline"
                onClick={() => setPage((p) => p + 1)}
                disabled={!leaderboard.hasMore}
              >
                Next
              </Button>
            </div>
          </>
        ) : (
          <div className="text-center py-12 text-muted-foreground">
            <Trophy className="h-12 w-12 mx-auto mb-4 opacity-50" />
            <p>No users found for this tier</p>
          </div>
        )}
      </Card>
    </div>
  );
}
