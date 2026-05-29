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
import { Label } from '@shared/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  AlertCircle,
  Calendar,
  GitCompare,
  Loader2,
  Plus,
  RefreshCw,
  TrendingDown,
  TrendingUp,
  Users,
} from '@shared/icons';
import { useState } from 'react';

export default function AdminCohortsPage() {
  const [showGenerateDialog, setShowGenerateDialog] = useState(false);
  const [showCompareDialog, setShowCompareDialog] = useState(false);
  const [generateYear, setGenerateYear] = useState<number>(new Date().getFullYear());
  const [generateMonth, setGenerateMonth] = useState<number>(new Date().getMonth() + 1);
  const [cohortId1, setCohortId1] = useState<string>('');
  const [cohortId2, setCohortId2] = useState<string>('');
  const { toast } = useToast();
  const queryClient = useQueryClient();

  // Fetch all cohorts
  const { data: cohorts, isLoading: cohortsLoading } = useQuery({
    queryKey: ['cohorts'],
    queryFn: insightsApi.getCohorts,
  });

  // Fetch retention matrix
  const { data: retentionMatrix, isLoading: matrixLoading } = useQuery({
    queryKey: ['retention-matrix'],
    queryFn: insightsApi.getRetentionMatrix,
  });

  // Generate cohort mutation
  const generateMutation = useMutation({
    mutationFn: insightsApi.generateCohort,
    onSuccess: (data) => {
      toast({
        title: 'Success',
        description: `Generated cohort ${data.cohortIdentifier}`,
      });
      queryClient.invalidateQueries({ queryKey: ['cohorts'] });
      queryClient.invalidateQueries({ queryKey: ['retention-matrix'] });
      setShowGenerateDialog(false);
    },
    onError: (error: Error) => {
      toast({
        title: 'Error',
        description: error.message,
        variant: 'destructive',
      });
    },
  });

  // Generate all cohorts mutation
  const generateAllMutation = useMutation({
    mutationFn: insightsApi.generateAllCohorts,
    onSuccess: (data) => {
      toast({
        title: 'Success',
        description: `Generated ${data.cohortsGenerated} cohorts`,
      });
      queryClient.invalidateQueries({ queryKey: ['cohorts'] });
      queryClient.invalidateQueries({ queryKey: ['retention-matrix'] });
    },
    onError: (error: Error) => {
      toast({
        title: 'Error',
        description: error.message,
        variant: 'destructive',
      });
    },
  });

  // Compare cohorts query
  const { data: comparison, isLoading: comparisonLoading } = useQuery({
    queryKey: ['cohort-comparison', cohortId1, cohortId2],
    queryFn: () => insightsApi.compareCohorts(cohortId1, cohortId2),
    enabled: !!cohortId1 && !!cohortId2 && cohortId1 !== cohortId2,
  });

  // Get retention color based on percentage
  const getRetentionColor = (value: number | undefined | null): string => {
    if (value === undefined || value === null) return 'bg-gray-100 text-gray-500';
    if (value >= 80) return 'bg-green-500 text-white font-semibold';
    if (value >= 60) return 'bg-green-400 text-white';
    if (value >= 40) return 'bg-yellow-400 text-gray-900';
    if (value >= 20) return 'bg-orange-400 text-white';
    return 'bg-red-400 text-white';
  };

  // Get difference color
  const getDifferenceColor = (value: number | undefined | null): string => {
    if (value === undefined || value === null) return 'text-gray-500';
    if (value > 0) return 'text-green-600';
    if (value < 0) return 'text-red-600';
    return 'text-gray-600';
  };

  // Get difference icon
  const getDifferenceIcon = (value: number | undefined | null) => {
    if (value === undefined || value === null) return null;
    if (value > 0) return <TrendingUp className="h-4 w-4 inline mr-1" />;
    if (value < 0) return <TrendingDown className="h-4 w-4 inline mr-1" />;
    return null;
  };

  // Format percentage
  const formatPercent = (value: number | undefined | null): string => {
    if (value === undefined || value === null) return 'N/A';
    return `${value.toFixed(1)}%`;
  };

  // Get months for dropdown
  const months = [
    { value: 1, label: 'January' },
    { value: 2, label: 'February' },
    { value: 3, label: 'March' },
    { value: 4, label: 'April' },
    { value: 5, label: 'May' },
    { value: 6, label: 'June' },
    { value: 7, label: 'July' },
    { value: 8, label: 'August' },
    { value: 9, label: 'September' },
    { value: 10, label: 'October' },
    { value: 11, label: 'November' },
    { value: 12, label: 'December' },
  ];

  // Get years for dropdown (last 5 years)
  const currentYear = new Date().getFullYear();
  const years = Array.from({ length: 5 }, (_, i) => currentYear - i);

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="pb-4 border-b border-border/50">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold tracking-tight">Cohort Analysis</h1>
            <p className="text-muted-foreground mt-2">Track user retention by signup cohort</p>
          </div>
          <div className="flex gap-2">
            <Button onClick={() => setShowGenerateDialog(true)} variant="outline" size="sm">
              <Plus className="mr-2 h-4 w-4" />
              Generate Cohort
            </Button>
            <Button
              onClick={() => generateAllMutation.mutate()}
              disabled={generateAllMutation.isPending}
              size="sm"
            >
              {generateAllMutation.isPending ? (
                <>
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                  Generating...
                </>
              ) : (
                <>
                  <RefreshCw className="mr-2 h-4 w-4" />
                  Generate All
                </>
              )}
            </Button>
          </div>
        </div>
      </div>

      {/* Overview Stats - Horizontal Bar */}
      {cohorts && cohorts.length > 0 && (
        <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-6">
            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-blue-500/10 text-blue-600 dark:text-blue-400 flex items-center justify-center flex-shrink-0">
                <Calendar className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold">{cohorts.length}</div>
                <div className="text-sm font-medium text-foreground mt-0.5">Total Cohorts</div>
                <div className="text-xs text-muted-foreground mt-1">Tracked cohorts</div>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-purple-500/10 text-purple-600 dark:text-purple-400 flex items-center justify-center flex-shrink-0">
                <Users className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold">
                  {cohorts.reduce((sum, c) => sum + c.totalUsers, 0)}
                </div>
                <div className="text-sm font-medium text-foreground mt-0.5">Total Users</div>
                <div className="text-xs text-muted-foreground mt-1">Across all cohorts</div>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div className="h-10 w-10 rounded-lg bg-green-500/10 text-green-600 dark:text-green-400 flex items-center justify-center flex-shrink-0">
                <Calendar className="h-5 w-5" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="text-2xl font-bold">{cohorts[0]?.cohortIdentifier || 'N/A'}</div>
                <div className="text-sm font-medium text-foreground mt-0.5">Latest Cohort</div>
                <div className="text-xs text-muted-foreground mt-1">
                  {cohorts[0]?.totalUsers || 0} users
                </div>
              </div>
            </div>
          </div>
        </div>
      )}

      {/* Retention Heatmap Section */}
      <div className="space-y-4">
        <div>
          <h2 className="text-lg font-semibold">Retention Heatmap (Last 12 Months)</h2>
          <p className="text-sm text-muted-foreground mt-1">
            Color-coded retention percentages across cohorts
          </p>
        </div>

        <div className="border border-border/50 rounded-lg overflow-hidden bg-muted/10">
          {matrixLoading ? (
            <div className="flex items-center justify-center py-12">
              <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
          ) : retentionMatrix && retentionMatrix.cohorts.length > 0 ? (
            <div className="overflow-x-auto">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead className="w-[120px]">Cohort</TableHead>
                    <TableHead className="text-right w-[80px]">Users</TableHead>
                    <TableHead className="text-center w-[100px]">Day 1</TableHead>
                    <TableHead className="text-center w-[100px]">Week 1</TableHead>
                    <TableHead className="text-center w-[100px]">Month 1</TableHead>
                    <TableHead className="text-center w-[100px]">Month 3</TableHead>
                    <TableHead className="text-center w-[100px]">Month 6</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {retentionMatrix.cohorts.map((cohort) => (
                    <TableRow key={cohort.cohortIdentifier}>
                      <TableCell className="font-medium">{cohort.cohortIdentifier}</TableCell>
                      <TableCell className="text-right">{cohort.totalUsers}</TableCell>
                      <TableCell className="text-center">
                        <Badge
                          variant="outline"
                          className={`${getRetentionColor(cohort.day1)} border-0`}
                        >
                          {formatPercent(cohort.day1)}
                        </Badge>
                      </TableCell>
                      <TableCell className="text-center">
                        <Badge
                          variant="outline"
                          className={`${getRetentionColor(cohort.week1)} border-0`}
                        >
                          {formatPercent(cohort.week1)}
                        </Badge>
                      </TableCell>
                      <TableCell className="text-center">
                        <Badge
                          variant="outline"
                          className={`${getRetentionColor(cohort.month1)} border-0`}
                        >
                          {formatPercent(cohort.month1)}
                        </Badge>
                      </TableCell>
                      <TableCell className="text-center">
                        <Badge
                          variant="outline"
                          className={`${getRetentionColor(cohort.month3)} border-0`}
                        >
                          {formatPercent(cohort.month3)}
                        </Badge>
                      </TableCell>
                      <TableCell className="text-center">
                        <Badge
                          variant="outline"
                          className={`${getRetentionColor(cohort.month6)} border-0`}
                        >
                          {formatPercent(cohort.month6)}
                        </Badge>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </div>
          ) : (
            <div className="text-center py-12 text-muted-foreground">
              <Calendar className="h-12 w-12 mx-auto mb-4 opacity-50" />
              <p className="text-lg mb-2">No retention data available</p>
              <p className="text-sm">
                Click "Generate All" to create cohorts for all historical data
              </p>
            </div>
          )}
        </div>
      </div>

      {/* Cohort Comparison Tool Section */}
      <div className="space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <h2 className="text-lg font-semibold">Cohort Comparison</h2>
            <p className="text-sm text-muted-foreground mt-1">
              Compare retention between two cohorts
            </p>
          </div>
          <Button onClick={() => setShowCompareDialog(true)} variant="outline" size="sm">
            <GitCompare className="mr-2 h-4 w-4" />
            Select Cohorts
          </Button>
        </div>

        <div className="border border-border/50 rounded-lg p-6 bg-muted/10">
          {cohortId1 && cohortId2 && cohortId1 !== cohortId2 ? (
            comparisonLoading ? (
              <div className="flex items-center justify-center py-8">
                <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
              </div>
            ) : comparison ? (
              <div className="space-y-6">
                {/* Comparison Summary */}
                <div className="grid gap-4 md:grid-cols-2">
                  <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
                    <div className="text-sm font-medium text-muted-foreground mb-2">Cohort 1</div>
                    <div className="text-2xl font-bold mb-1">
                      {comparison.cohort1.cohortIdentifier}
                    </div>
                    <p className="text-sm text-muted-foreground">
                      {comparison.cohort1.totalUsers} users
                    </p>
                  </div>

                  <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
                    <div className="text-sm font-medium text-muted-foreground mb-2">Cohort 2</div>
                    <div className="text-2xl font-bold mb-1">
                      {comparison.cohort2.cohortIdentifier}
                    </div>
                    <p className="text-sm text-muted-foreground">
                      {comparison.cohort2.totalUsers} users
                    </p>
                  </div>
                </div>

                {/* Detailed Comparison Table */}
                <div className="border border-border/50 rounded-lg overflow-hidden">
                  <Table>
                    <TableHeader>
                      <TableRow>
                        <TableHead>Period</TableHead>
                        <TableHead className="text-right">
                          {comparison.cohort1.cohortIdentifier}
                        </TableHead>
                        <TableHead className="text-right">
                          {comparison.cohort2.cohortIdentifier}
                        </TableHead>
                        <TableHead className="text-right">Difference</TableHead>
                      </TableRow>
                    </TableHeader>
                    <TableBody>
                      <TableRow>
                        <TableCell className="font-medium">Day 1</TableCell>
                        <TableCell className="text-right">
                          {formatPercent(comparison.cohort1.day1)}
                        </TableCell>
                        <TableCell className="text-right">
                          {formatPercent(comparison.cohort2.day1)}
                        </TableCell>
                        <TableCell
                          className={`text-right font-semibold ${getDifferenceColor(
                            comparison.difference.day1Diff
                          )}`}
                        >
                          {getDifferenceIcon(comparison.difference.day1Diff)}
                          {formatPercent(comparison.difference.day1Diff)}
                        </TableCell>
                      </TableRow>
                      <TableRow>
                        <TableCell className="font-medium">Week 1</TableCell>
                        <TableCell className="text-right">
                          {formatPercent(comparison.cohort1.week1)}
                        </TableCell>
                        <TableCell className="text-right">
                          {formatPercent(comparison.cohort2.week1)}
                        </TableCell>
                        <TableCell
                          className={`text-right font-semibold ${getDifferenceColor(
                            comparison.difference.week1Diff
                          )}`}
                        >
                          {getDifferenceIcon(comparison.difference.week1Diff)}
                          {formatPercent(comparison.difference.week1Diff)}
                        </TableCell>
                      </TableRow>
                      <TableRow>
                        <TableCell className="font-medium">Month 1</TableCell>
                        <TableCell className="text-right">
                          {formatPercent(comparison.cohort1.month1)}
                        </TableCell>
                        <TableCell className="text-right">
                          {formatPercent(comparison.cohort2.month1)}
                        </TableCell>
                        <TableCell
                          className={`text-right font-semibold ${getDifferenceColor(
                            comparison.difference.month1Diff
                          )}`}
                        >
                          {getDifferenceIcon(comparison.difference.month1Diff)}
                          {formatPercent(comparison.difference.month1Diff)}
                        </TableCell>
                      </TableRow>
                      <TableRow>
                        <TableCell className="font-medium">Month 3</TableCell>
                        <TableCell className="text-right">
                          {formatPercent(comparison.cohort1.month3)}
                        </TableCell>
                        <TableCell className="text-right">
                          {formatPercent(comparison.cohort2.month3)}
                        </TableCell>
                        <TableCell
                          className={`text-right font-semibold ${getDifferenceColor(
                            comparison.difference.month3Diff
                          )}`}
                        >
                          {getDifferenceIcon(comparison.difference.month3Diff)}
                          {formatPercent(comparison.difference.month3Diff)}
                        </TableCell>
                      </TableRow>
                      <TableRow>
                        <TableCell className="font-medium">Month 6</TableCell>
                        <TableCell className="text-right">
                          {formatPercent(comparison.cohort1.month6)}
                        </TableCell>
                        <TableCell className="text-right">
                          {formatPercent(comparison.cohort2.month6)}
                        </TableCell>
                        <TableCell
                          className={`text-right font-semibold ${getDifferenceColor(
                            comparison.difference.month6Diff
                          )}`}
                        >
                          {getDifferenceIcon(comparison.difference.month6Diff)}
                          {formatPercent(comparison.difference.month6Diff)}
                        </TableCell>
                      </TableRow>
                    </TableBody>
                  </Table>
                </div>
              </div>
            ) : (
              <div className="text-center py-8 text-muted-foreground">
                <AlertCircle className="h-8 w-8 mx-auto mb-2" />
                <p>Failed to load comparison data</p>
              </div>
            )
          ) : (
            <div className="text-center py-12 text-muted-foreground">
              <GitCompare className="h-12 w-12 mx-auto mb-4 opacity-50" />
              <p className="text-lg mb-2">No cohorts selected</p>
              <p className="text-sm">
                Click "Select Cohorts" to compare retention between two cohorts
              </p>
            </div>
          )}
        </div>
      </div>

      {/* All Cohorts List Section */}
      <div className="space-y-4">
        <div>
          <h2 className="text-lg font-semibold">All Cohorts</h2>
          <p className="text-sm text-muted-foreground mt-1">
            Complete list of tracked user cohorts
          </p>
        </div>

        <div className="border border-border/50 rounded-lg overflow-hidden bg-muted/10">
          {cohortsLoading ? (
            <div className="flex items-center justify-center py-12">
              <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
          ) : cohorts && cohorts.length > 0 ? (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Cohort</TableHead>
                  <TableHead>Start Date</TableHead>
                  <TableHead className="text-right">Users</TableHead>
                  <TableHead className="text-right">Day 1</TableHead>
                  <TableHead className="text-right">Week 1</TableHead>
                  <TableHead className="text-right">Month 1</TableHead>
                  <TableHead className="text-right">Month 3</TableHead>
                  <TableHead className="text-right">Month 6</TableHead>
                  <TableHead>Last Updated</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {cohorts.map((cohort) => (
                  <TableRow key={cohort.cohortIdentifier}>
                    <TableCell className="font-medium">{cohort.cohortIdentifier}</TableCell>
                    <TableCell>{new Date(cohort.cohortStartDate).toLocaleDateString()}</TableCell>
                    <TableCell className="text-right">{cohort.totalUsers}</TableCell>
                    <TableCell className="text-right">
                      {formatPercent(cohort.retentionDay1)}
                    </TableCell>
                    <TableCell className="text-right">
                      {formatPercent(cohort.retentionWeek1)}
                    </TableCell>
                    <TableCell className="text-right">
                      {formatPercent(cohort.retentionMonth1)}
                    </TableCell>
                    <TableCell className="text-right">
                      {formatPercent(cohort.retentionMonth3)}
                    </TableCell>
                    <TableCell className="text-right">
                      {formatPercent(cohort.retentionMonth6)}
                    </TableCell>
                    <TableCell>{new Date(cohort.updatedAt).toLocaleDateString()}</TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          ) : (
            <div className="text-center py-12 text-muted-foreground">
              No cohorts found. Click "Generate All" to create cohorts for existing users.
            </div>
          )}
        </div>
      </div>

      {/* Generate Cohort Dialog */}
      <Dialog open={showGenerateDialog} onOpenChange={setShowGenerateDialog}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Generate Cohort</DialogTitle>
            <DialogDescription>Create a cohort for a specific month and year</DialogDescription>
          </DialogHeader>
          <div className="space-y-4">
            <div>
              <Label htmlFor="year">Year</Label>
              <Select
                value={generateYear.toString()}
                onValueChange={(value) => setGenerateYear(Number(value))}
              >
                <SelectTrigger id="year">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  {years.map((year) => (
                    <SelectItem key={year} value={year.toString()}>
                      {year}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
            <div>
              <Label htmlFor="month">Month</Label>
              <Select
                value={generateMonth.toString()}
                onValueChange={(value) => setGenerateMonth(Number(value))}
              >
                <SelectTrigger id="month">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  {months.map((month) => (
                    <SelectItem key={month.value} value={month.value.toString()}>
                      {month.label}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setShowGenerateDialog(false)}>
              Cancel
            </Button>
            <Button
              onClick={() =>
                generateMutation.mutate({
                  year: generateYear,
                  month: generateMonth,
                })
              }
              disabled={generateMutation.isPending}
            >
              {generateMutation.isPending ? (
                <>
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                  Generating...
                </>
              ) : (
                'Generate'
              )}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Compare Cohorts Dialog */}
      <Dialog open={showCompareDialog} onOpenChange={setShowCompareDialog}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Compare Cohorts</DialogTitle>
            <DialogDescription>
              Select two cohorts to compare their retention metrics
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4">
            <div>
              <Label htmlFor="cohort1">First Cohort</Label>
              <Select value={cohortId1} onValueChange={setCohortId1}>
                <SelectTrigger id="cohort1">
                  <SelectValue placeholder="Select first cohort" />
                </SelectTrigger>
                <SelectContent>
                  {cohorts?.map((cohort) => (
                    <SelectItem
                      key={cohort.cohortIdentifier}
                      value={cohort.cohortIdentifier}
                      disabled={cohort.cohortIdentifier === cohortId2}
                    >
                      {cohort.cohortIdentifier} ({cohort.totalUsers} users)
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
            <div>
              <Label htmlFor="cohort2">Second Cohort</Label>
              <Select value={cohortId2} onValueChange={setCohortId2}>
                <SelectTrigger id="cohort2">
                  <SelectValue placeholder="Select second cohort" />
                </SelectTrigger>
                <SelectContent>
                  {cohorts?.map((cohort) => (
                    <SelectItem
                      key={cohort.cohortIdentifier}
                      value={cohort.cohortIdentifier}
                      disabled={cohort.cohortIdentifier === cohortId1}
                    >
                      {cohort.cohortIdentifier} ({cohort.totalUsers} users)
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setShowCompareDialog(false)}>
              Close
            </Button>
            <Button
              onClick={() => setShowCompareDialog(false)}
              disabled={!cohortId1 || !cohortId2 || cohortId1 === cohortId2}
            >
              Compare
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
