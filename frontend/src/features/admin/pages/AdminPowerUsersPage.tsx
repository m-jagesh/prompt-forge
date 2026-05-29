import * as insightsApi from '@/core/api/insights';
import { useToast } from '@shared/hooks/use-toast';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@shared/ui/dialog';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  Award,
  Crown,
  Loader2,
  Medal,
  RefreshCw,
  Shield,
  Star,
  Trophy,
  Users,
} from '@shared/icons';
import { useState } from 'react';
import { Cell, Legend, Pie, PieChart, ResponsiveContainer, Tooltip } from 'recharts';

type TierFilter = 'All' | 'Bronze' | 'Silver' | 'Gold' | 'Platinum';

export default function AdminPowerUsersPage() {
  const [tierFilter, setTierFilter] = useState<TierFilter>('All');
  const [showRecognitionDialog, setShowRecognitionDialog] = useState(false);
  const [selectedUserId, setSelectedUserId] = useState<string>('');
  const [badgeName, setBadgeName] = useState<string>('');
  const { toast } = useToast();
  const queryClient = useQueryClient();

  // Fetch power users
  const { data: powerUsers, isLoading: usersLoading } = useQuery({
    queryKey: ['power-users', tierFilter],
    queryFn: () => insightsApi.getPowerUsers(tierFilter === 'All' ? undefined : tierFilter),
  });

  // Fetch tier distribution
  const { data: distribution, isLoading: distributionLoading } = useQuery({
    queryKey: ['power-user-distribution'],
    queryFn: insightsApi.getPowerUsersByTier,
  });

  // Identify power users mutation
  const identifyMutation = useMutation({
    mutationFn: insightsApi.identifyPowerUsers,
    onSuccess: (data) => {
      toast({
        title: 'Success',
        description: `Identified ${data.powerUsersIdentified} power users`,
      });
      queryClient.invalidateQueries({ queryKey: ['power-users'] });
      queryClient.invalidateQueries({ queryKey: ['power-user-distribution'] });
    },
    onError: (error: Error) => {
      toast({
        title: 'Error',
        description: error.message,
        variant: 'destructive',
      });
    },
  });

  // Add recognition mutation
  const recognitionMutation = useMutation({
    mutationFn: ({ userId, badgeName }: { userId: string; badgeName: string }) =>
      insightsApi.addPowerUserRecognition(userId, { badgeName }),
    onSuccess: () => {
      toast({
        title: 'Success',
        description: 'Badge added successfully',
      });
      queryClient.invalidateQueries({ queryKey: ['power-users'] });
      setShowRecognitionDialog(false);
      setBadgeName('');
      setSelectedUserId('');
    },
    onError: (error: Error) => {
      toast({
        title: 'Error',
        description: error.message,
        variant: 'destructive',
      });
    },
  });

  // Get tier color and icon
  const getTierConfig = (tier: string) => {
    switch (tier) {
      case 'Platinum':
        return {
          color: 'bg-purple-500/10 text-purple-500 border-purple-500/20',
          icon: Crown,
          bgColor: '#a855f7',
        };
      case 'Gold':
        return {
          color: 'bg-yellow-500/10 text-yellow-500 border-yellow-500/20',
          icon: Trophy,
          bgColor: '#eab308',
        };
      case 'Silver':
        return {
          color: 'bg-gray-400/10 text-gray-600 border-gray-400/20',
          icon: Medal,
          bgColor: '#9ca3af',
        };
      case 'Bronze':
        return {
          color: 'bg-orange-500/10 text-orange-600 border-orange-500/20',
          icon: Award,
          bgColor: '#f97316',
        };
      default:
        return {
          color: 'bg-gray-500/10 text-gray-500 border-gray-500/20',
          icon: Shield,
          bgColor: '#6b7280',
        };
    }
  };

  // Prepare chart data
  const chartData = distribution
    ? Object.entries(distribution.distribution).map(([tier, count]) => ({
        name: tier,
        value: count,
        percentage: ((count / distribution.totalPowerUsers) * 100).toFixed(1),
      }))
    : [];

  // Chart colors
  const COLORS = {
    Platinum: '#a855f7',
    Gold: '#eab308',
    Silver: '#9ca3af',
    Bronze: '#f97316',
  };

  const handleAddRecognition = (userId: string) => {
    setSelectedUserId(userId);
    setShowRecognitionDialog(true);
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="pb-4 border-b border-border/50">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold tracking-tight">Power Users Management</h1>
            <p className="text-muted-foreground mt-2">Track and recognize top contributors</p>
          </div>
          <Button
            onClick={() => identifyMutation.mutate(undefined)}
            disabled={identifyMutation.isPending}
            size="sm"
          >
            {identifyMutation.isPending ? (
              <>
                <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                Identifying...
              </>
            ) : (
              <>
                <RefreshCw className="mr-2 h-4 w-4" />
                Identify Power Users
              </>
            )}
          </Button>
        </div>
      </div>

      {/* Overview Stats - Horizontal Bar */}
      <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
        {distributionLoading ? (
          <div className="flex items-center justify-center py-8">
            <Loader2 className="h-6 w-6 animate-spin text-primary" />
          </div>
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-6">
            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-blue-500/10 text-blue-600 dark:text-blue-400 flex items-center justify-center flex-shrink-0">
                <Users className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold">{distribution?.totalPowerUsers ?? 0}</div>
                <div className="text-sm font-medium text-foreground mt-0.5">Total Power Users</div>
                <div className="text-xs text-muted-foreground mt-1">Across all tiers</div>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-purple-500/10 text-purple-600 dark:text-purple-400 flex items-center justify-center flex-shrink-0">
                <Crown className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold text-purple-600 dark:text-purple-400">
                  {distribution?.distribution.Platinum ?? 0}
                </div>
                <div className="text-sm font-medium text-foreground mt-0.5">Platinum Tier</div>
                <div className="text-xs text-muted-foreground mt-1">
                  {distribution
                    ? (
                        (distribution.distribution.Platinum / distribution.totalPowerUsers) *
                        100
                      ).toFixed(1)
                    : 0}
                  % of total
                </div>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-yellow-500/10 text-yellow-600 dark:text-yellow-400 flex items-center justify-center flex-shrink-0">
                <Trophy className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold text-yellow-600 dark:text-yellow-400">
                  {distribution?.distribution.Gold ?? 0}
                </div>
                <div className="text-sm font-medium text-foreground mt-0.5">Gold Tier</div>
                <div className="text-xs text-muted-foreground mt-1">
                  {distribution
                    ? (
                        (distribution.distribution.Gold / distribution.totalPowerUsers) *
                        100
                      ).toFixed(1)
                    : 0}
                  % of total
                </div>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-gray-500/10 text-gray-600 dark:text-gray-400 flex items-center justify-center flex-shrink-0">
                <Medal className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold">
                  {(distribution?.distribution.Silver ?? 0) +
                    (distribution?.distribution.Bronze ?? 0)}
                </div>
                <div className="text-sm font-medium text-foreground mt-0.5">Silver & Bronze</div>
                <div className="text-xs text-muted-foreground mt-1">Entry tiers</div>
              </div>
            </div>
          </div>
        )}
      </div>

      {/* Distribution Chart Section */}
      <div className="space-y-4">
        <div>
          <h2 className="text-lg font-semibold">Tier Distribution</h2>
          <p className="text-sm text-muted-foreground mt-1">Breakdown of power users by tier</p>
        </div>

        <div className="border border-border/50 rounded-lg p-6 bg-muted/10">
          {distributionLoading ? (
            <div className="flex items-center justify-center h-[300px]">
              <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
          ) : chartData.length > 0 ? (
            <ResponsiveContainer width="100%" height={300}>
              <PieChart>
                <Pie
                  data={chartData}
                  cx="50%"
                  cy="50%"
                  labelLine={false}
                  label={({ name, percentage }) => `${name}: ${percentage}%`}
                  outerRadius={80}
                  fill="#8884d8"
                  dataKey="value"
                >
                  {chartData.map((entry) => (
                    <Cell
                      key={`cell-${entry.name}`}
                      fill={COLORS[entry.name as keyof typeof COLORS] || '#6b7280'}
                    />
                  ))}
                </Pie>
                <Tooltip
                  formatter={(value: number, name: string, props: any) => [
                    `${value} users (${props.payload.percentage}%)`,
                    name,
                  ]}
                />
                <Legend />
              </PieChart>
            </ResponsiveContainer>
          ) : (
            <div className="flex items-center justify-center h-[300px] text-muted-foreground">
              No data available
            </div>
          )}
        </div>
      </div>

      {/* Power Users Table Section */}
      <div className="space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <h2 className="text-lg font-semibold">All Power Users</h2>
            <p className="text-sm text-muted-foreground mt-1">
              Complete list of recognized contributors
            </p>
          </div>
          <Select value={tierFilter} onValueChange={(value) => setTierFilter(value as TierFilter)}>
            <SelectTrigger className="w-[160px]">
              <SelectValue placeholder="Filter by tier" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="All">All Tiers</SelectItem>
              <SelectItem value="Platinum">Platinum</SelectItem>
              <SelectItem value="Gold">Gold</SelectItem>
              <SelectItem value="Silver">Silver</SelectItem>
              <SelectItem value="Bronze">Bronze</SelectItem>
            </SelectContent>
          </Select>
        </div>

        <div className="border border-border/50 rounded-lg overflow-hidden bg-muted/10">
          {usersLoading ? (
            <div className="flex items-center justify-center py-12">
              <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
          ) : powerUsers && powerUsers.length > 0 ? (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>User</TableHead>
                  <TableHead>Tier</TableHead>
                  <TableHead className="text-right">Score</TableHead>
                  <TableHead className="text-right">Prompts</TableHead>
                  <TableHead className="text-right">Votes</TableHead>
                  <TableHead className="text-right">Comments</TableHead>
                  <TableHead>Badges</TableHead>
                  <TableHead>Achievements</TableHead>
                  <TableHead>Recognized</TableHead>
                  <TableHead className="text-right">Actions</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {powerUsers.map((user) => {
                  const tierConfig = getTierConfig(user.tier);
                  const TierIcon = tierConfig.icon;

                  return (
                    <TableRow key={user.userId}>
                      <TableCell>
                        <div>
                          <div className="font-medium">{user.userName || 'Anonymous'}</div>
                          {user.userEmail && (
                            <div className="text-xs text-muted-foreground">{user.userEmail}</div>
                          )}
                        </div>
                      </TableCell>
                      <TableCell>
                        <Badge variant="outline" className={tierConfig.color}>
                          <TierIcon className="mr-1 h-3 w-3" />
                          {user.tier}
                        </Badge>
                      </TableCell>
                      <TableCell className="text-right font-bold">
                        {user.contributionScore}
                      </TableCell>
                      <TableCell className="text-right">{user.promptsCreated}</TableCell>
                      <TableCell className="text-right">{user.votesReceived}</TableCell>
                      <TableCell className="text-right">{user.commentsMade}</TableCell>
                      <TableCell>
                        <div className="flex flex-wrap gap-1">
                          {user.badges.slice(0, 3).map((badge, idx) => (
                            <Badge key={idx} variant="secondary" className="text-xs">
                              {badge}
                            </Badge>
                          ))}
                          {user.badges.length > 3 && (
                            <Badge variant="secondary" className="text-xs">
                              +{user.badges.length - 3}
                            </Badge>
                          )}
                        </div>
                      </TableCell>
                      <TableCell>
                        <div className="flex flex-wrap gap-1">
                          {user.achievements.slice(0, 2).map((achievement, idx) => (
                            <Badge
                              key={idx}
                              variant="outline"
                              className="text-xs bg-green-500/10 text-green-600 border-green-500/20"
                            >
                              <Star className="mr-1 h-3 w-3" />
                              {achievement}
                            </Badge>
                          ))}
                          {user.achievements.length > 2 && (
                            <Badge variant="outline" className="text-xs">
                              +{user.achievements.length - 2}
                            </Badge>
                          )}
                        </div>
                      </TableCell>
                      <TableCell>{new Date(user.recognizedAt).toLocaleDateString()}</TableCell>
                      <TableCell className="text-right">
                        <Button
                          variant="ghost"
                          size="sm"
                          onClick={() => handleAddRecognition(user.userId)}
                        >
                          <Award className="h-4 w-4" />
                        </Button>
                      </TableCell>
                    </TableRow>
                  );
                })}
              </TableBody>
            </Table>
          ) : (
            <div className="text-center py-12 text-muted-foreground">
              No power users found. Click "Identify Power Users" to classify contributors.
            </div>
          )}
        </div>
      </div>

      {/* Tier Criteria Reference Section */}
      <div className="space-y-4">
        <div>
          <h2 className="text-lg font-semibold">Tier Criteria</h2>
          <p className="text-sm text-muted-foreground mt-1">
            Requirements for each power user tier
          </p>
        </div>

        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-4">
          <div className="border rounded-lg p-4 bg-purple-500/5 border-purple-500/20">
            <div className="flex items-center gap-2 mb-3">
              <Crown className="h-5 w-5 text-purple-500" />
              <h3 className="font-semibold text-purple-500">Platinum</h3>
            </div>
            <ul className="text-sm space-y-1 text-muted-foreground">
              <li>• 100+ prompts created</li>
              <li>• 500+ votes received</li>
              <li>• 200+ comments made</li>
            </ul>
          </div>

          <div className="border rounded-lg p-4 bg-yellow-500/5 border-yellow-500/20">
            <div className="flex items-center gap-2 mb-3">
              <Trophy className="h-5 w-5 text-yellow-500" />
              <h3 className="font-semibold text-yellow-500">Gold</h3>
            </div>
            <ul className="text-sm space-y-1 text-muted-foreground">
              <li>• 50+ prompts created</li>
              <li>• 250+ votes received</li>
              <li>• 100+ comments made</li>
            </ul>
          </div>

          <div className="border rounded-lg p-4 bg-gray-400/5 border-gray-400/20">
            <div className="flex items-center gap-2 mb-3">
              <Medal className="h-5 w-5 text-gray-600" />
              <h3 className="font-semibold text-gray-600">Silver</h3>
            </div>
            <ul className="text-sm space-y-1 text-muted-foreground">
              <li>• 20+ prompts created</li>
              <li>• 100+ votes received</li>
              <li>• 50+ comments made</li>
            </ul>
          </div>

          <div className="border rounded-lg p-4 bg-orange-500/5 border-orange-500/20">
            <div className="flex items-center gap-2 mb-3">
              <Award className="h-5 w-5 text-orange-600" />
              <h3 className="font-semibold text-orange-600">Bronze</h3>
            </div>
            <ul className="text-sm space-y-1 text-muted-foreground">
              <li>• 10+ prompts created</li>
              <li>• 50+ votes received</li>
              <li>• 25+ comments made</li>
            </ul>
          </div>
        </div>
      </div>

      {/* Add Recognition Dialog */}
      <Dialog open={showRecognitionDialog} onOpenChange={setShowRecognitionDialog}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Add Recognition Badge</DialogTitle>
            <DialogDescription>
              Award a custom badge to recognize this power user's contributions
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4">
            <div>
              <Label htmlFor="badge-name">Badge Name</Label>
              <Input
                id="badge-name"
                placeholder="e.g., Community Champion, Top Contributor"
                value={badgeName}
                onChange={(e) => setBadgeName(e.target.value)}
              />
            </div>
            <div className="text-sm text-muted-foreground">
              <p className="font-medium mb-2">Suggested badges:</p>
              <div className="flex flex-wrap gap-2">
                {[
                  'Top Contributor',
                  'Community Champion',
                  'Early Adopter',
                  'Prompt Master',
                  'Helpful Helper',
                  'Quality Creator',
                ].map((suggestion) => (
                  <Badge
                    key={suggestion}
                    variant="outline"
                    className="cursor-pointer hover:bg-primary/10"
                    onClick={() => setBadgeName(suggestion)}
                  >
                    {suggestion}
                  </Badge>
                ))}
              </div>
            </div>
          </div>
          <DialogFooter>
            <Button
              variant="outline"
              onClick={() => {
                setShowRecognitionDialog(false);
                setBadgeName('');
                setSelectedUserId('');
              }}
            >
              Cancel
            </Button>
            <Button
              onClick={() => recognitionMutation.mutate({ userId: selectedUserId, badgeName })}
              disabled={!badgeName || recognitionMutation.isPending}
            >
              {recognitionMutation.isPending ? (
                <>
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                  Adding...
                </>
              ) : (
                'Add Badge'
              )}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
