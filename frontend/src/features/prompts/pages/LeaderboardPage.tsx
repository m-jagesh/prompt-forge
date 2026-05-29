import * as insightsApi from '@/core/api/insights';
import { Badge } from '@shared/ui/badge';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { useQuery } from '@tanstack/react-query';
import { Award, Crown, Loader2, Medal, Trophy } from '@shared/icons';

export default function LeaderboardPage() {
  // Fetch public leaderboard (no auth required)
  const { data: leaderboard, isLoading } = useQuery({
    queryKey: ['public-leaderboard'],
    queryFn: insightsApi.getLeaderboard,
    refetchInterval: 5 * 60 * 1000, // Refresh every 5 minutes
  });

  // Get tier config
  const getTierConfig = (tier: string) => {
    switch (tier) {
      case 'Platinum':
        return {
          color: 'bg-purple-500/10 text-purple-500 border-purple-500/20',
          icon: Crown,
        };
      case 'Gold':
        return {
          color: 'bg-yellow-500/10 text-yellow-500 border-yellow-500/20',
          icon: Trophy,
        };
      case 'Silver':
        return {
          color: 'bg-gray-400/10 text-gray-600 border-gray-400/20',
          icon: Medal,
        };
      case 'Bronze':
        return {
          color: 'bg-orange-500/10 text-orange-600 border-orange-500/20',
          icon: Award,
        };
      default:
        return {
          color: 'bg-gray-500/10 text-gray-500 border-gray-500/20',
          icon: Award,
        };
    }
  };

  // Get rank medal for top 3
  const getRankMedal = (rank: number) => {
    switch (rank) {
      case 1:
        return <Crown className="h-5 w-5 text-yellow-500" />;
      case 2:
        return <Medal className="h-5 w-5 text-gray-400" />;
      case 3:
        return <Trophy className="h-5 w-5 text-orange-500" />;
      default:
        return null;
    }
  };

  // Get rank style for top 3
  const getRankStyle = (rank: number): string => {
    switch (rank) {
      case 1:
        return 'bg-yellow-500/10 border-yellow-500/20';
      case 2:
        return 'bg-gray-400/10 border-gray-400/20';
      case 3:
        return 'bg-orange-500/10 border-orange-500/20';
      default:
        return '';
    }
  };

  return (
    <div className="container mx-auto py-8 px-4 max-w-7xl">
      {/* Hero Section */}
      <div className="text-center mb-12">
        <div className="flex items-center justify-center mb-4">
          <Trophy className="h-12 w-12 text-primary mr-4" />
          <h1 className="text-4xl md:text-5xl font-bold">Community Leaderboard</h1>
        </div>
        <p className="text-lg text-muted-foreground max-w-2xl mx-auto">
          Celebrating our top contributors who make this community amazing through their valuable
          prompts, feedback, and engagement
        </p>
      </div>

      {/* Stats Overview */}
      {leaderboard && (
        <div className="grid gap-4 md:grid-cols-3 mb-8">
          <Card>
            <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
              <CardTitle className="text-sm font-medium">Total Power Users</CardTitle>
              <Trophy className="h-4 w-4 text-muted-foreground" />
            </CardHeader>
            <CardContent>
              <div className="text-2xl font-bold">{leaderboard.totalPowerUsers}</div>
              <p className="text-xs text-muted-foreground">Recognized contributors</p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
              <CardTitle className="text-sm font-medium">Top Contributor</CardTitle>
              <Crown className="h-4 w-4 text-yellow-500" />
            </CardHeader>
            <CardContent>
              <div className="text-2xl font-bold">{leaderboard.entries[0]?.userName || 'N/A'}</div>
              <p className="text-xs text-muted-foreground">
                {leaderboard.entries[0]?.contributionScore || 0} points
              </p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
              <CardTitle className="text-sm font-medium">Last Updated</CardTitle>
              <Award className="h-4 w-4 text-muted-foreground" />
            </CardHeader>
            <CardContent>
              <div className="text-2xl font-bold">
                {new Date(leaderboard.generatedAt).toLocaleDateString('en-US', {
                  month: 'short',
                  day: 'numeric',
                })}
              </div>
              <p className="text-xs text-muted-foreground">
                {new Date(leaderboard.generatedAt).toLocaleTimeString('en-US', {
                  hour: '2-digit',
                  minute: '2-digit',
                })}
              </p>
            </CardContent>
          </Card>
        </div>
      )}

      {/* Leaderboard Table */}
      <Card>
        <CardHeader>
          <CardTitle>Top 100 Contributors</CardTitle>
          <CardDescription>
            Ranked by contribution score based on prompts created, votes received, and community
            engagement
          </CardDescription>
        </CardHeader>
        <CardContent>
          {isLoading ? (
            <div className="flex items-center justify-center py-12">
              <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
          ) : leaderboard && leaderboard.entries.length > 0 ? (
            <div className="rounded-md border">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead className="w-[80px]">Rank</TableHead>
                    <TableHead>Contributor</TableHead>
                    <TableHead>Tier</TableHead>
                    <TableHead className="text-right">Score</TableHead>
                    <TableHead className="text-right">Prompts</TableHead>
                    <TableHead className="text-right">Votes</TableHead>
                    <TableHead>Badges</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {leaderboard.entries.map((entry) => {
                    const tierConfig = getTierConfig(entry.tier);
                    const TierIcon = tierConfig.icon;
                    const rankMedal = getRankMedal(entry.rank);
                    const rankStyle = getRankStyle(entry.rank);

                    return (
                      <TableRow key={entry.rank} className={rankStyle}>
                        <TableCell>
                          <div className="flex items-center gap-2">
                            {rankMedal}
                            <span className="font-bold text-lg">#{entry.rank}</span>
                          </div>
                        </TableCell>
                        <TableCell>
                          <div className="font-medium text-base">{entry.userName}</div>
                        </TableCell>
                        <TableCell>
                          <Badge variant="outline" className={tierConfig.color}>
                            <TierIcon className="mr-1 h-3 w-3" />
                            {entry.tier}
                          </Badge>
                        </TableCell>
                        <TableCell className="text-right">
                          <span className="font-bold text-lg">{entry.contributionScore}</span>
                        </TableCell>
                        <TableCell className="text-right">{entry.promptsCreated}</TableCell>
                        <TableCell className="text-right">{entry.votesReceived}</TableCell>
                        <TableCell>
                          <div className="flex flex-wrap gap-1">
                            {entry.badges.slice(0, 3).map((badge, idx) => (
                              <Badge key={idx} variant="secondary" className="text-xs">
                                {badge}
                              </Badge>
                            ))}
                            {entry.badges.length > 3 && (
                              <Badge variant="secondary" className="text-xs">
                                +{entry.badges.length - 3}
                              </Badge>
                            )}
                            {entry.badges.length === 0 && (
                              <span className="text-xs text-muted-foreground">None</span>
                            )}
                          </div>
                        </TableCell>
                      </TableRow>
                    );
                  })}
                </TableBody>
              </Table>
            </div>
          ) : (
            <div className="text-center py-12 text-muted-foreground">
              <Trophy className="h-16 w-16 mx-auto mb-4 opacity-20" />
              <p className="text-lg mb-2">No leaderboard data available</p>
              <p className="text-sm">Check back soon to see our top contributors!</p>
            </div>
          )}
        </CardContent>
      </Card>

      {/* Explanation Section */}
      <Card className="mt-8">
        <CardHeader>
          <CardTitle>How Rankings Work</CardTitle>
        </CardHeader>
        <CardContent className="space-y-4">
          <div>
            <h3 className="font-semibold mb-2">Contribution Score</h3>
            <p className="text-sm text-muted-foreground">
              Your contribution score is calculated based on your activity:
            </p>
            <ul className="text-sm text-muted-foreground mt-2 space-y-1 ml-4">
              <li>• Creating high-quality prompts</li>
              <li>• Receiving upvotes on your prompts</li>
              <li>• Engaging through helpful comments</li>
              <li>• Consistent community participation</li>
            </ul>
          </div>

          <div className="grid gap-4 md:grid-cols-4">
            <div className="border rounded-lg p-3 bg-purple-500/5 border-purple-500/20">
              <div className="flex items-center gap-2 mb-2">
                <Crown className="h-4 w-4 text-purple-500" />
                <h4 className="font-semibold text-sm text-purple-500">Platinum</h4>
              </div>
              <p className="text-xs text-muted-foreground">
                Elite contributors with 100+ prompts, 500+ votes, and exceptional engagement
              </p>
            </div>

            <div className="border rounded-lg p-3 bg-yellow-500/5 border-yellow-500/20">
              <div className="flex items-center gap-2 mb-2">
                <Trophy className="h-4 w-4 text-yellow-500" />
                <h4 className="font-semibold text-sm text-yellow-500">Gold</h4>
              </div>
              <p className="text-xs text-muted-foreground">
                Outstanding contributors with 50+ prompts, 250+ votes, and strong participation
              </p>
            </div>

            <div className="border rounded-lg p-3 bg-gray-400/5 border-gray-400/20">
              <div className="flex items-center gap-2 mb-2">
                <Medal className="h-4 w-4 text-gray-600" />
                <h4 className="font-semibold text-sm text-gray-600">Silver</h4>
              </div>
              <p className="text-xs text-muted-foreground">
                Active contributors with 20+ prompts, 100+ votes, and regular engagement
              </p>
            </div>

            <div className="border rounded-lg p-3 bg-orange-500/5 border-orange-500/20">
              <div className="flex items-center gap-2 mb-2">
                <Award className="h-4 w-4 text-orange-600" />
                <h4 className="font-semibold text-sm text-orange-600">Bronze</h4>
              </div>
              <p className="text-xs text-muted-foreground">
                Emerging contributors with 10+ prompts, 50+ votes, and growing presence
              </p>
            </div>
          </div>

          <div className="bg-muted/50 rounded-lg p-4 mt-4">
            <p className="text-sm text-muted-foreground">
              <strong>Note:</strong> This leaderboard is updated regularly and showcases our top 100
              contributors. Keep creating, engaging, and helping others to climb the ranks!
            </p>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
