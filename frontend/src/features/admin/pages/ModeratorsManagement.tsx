/**
 * Moderators Management Page
 * Admin page for viewing moderator analytics and performance metrics
 */

import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Input } from '@shared/ui/input';
import { AlertCircle, Search, Settings } from '@shared/icons';
import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { ModeratorEmptyState } from '../components/ModeratorEmptyState';
import { ModeratorStatsCards } from '../components/ModeratorStatsCards';
import { ModeratorTable } from '../components/ModeratorTable';
import { useModerators } from '../hooks/useModerators';
import { useModeratorStats } from '../hooks/useModeratorStats';

/**
 * ModeratorsManagement - Main page for moderator analytics dashboard
 *
 * Features:
 * - Aggregate statistics cards (total, flags reviewed, avg response time, top performer)
 * - Moderator list table with activity metrics
 * - Search functionality to filter moderators by name or email
 * - Link to User Management for role assignment
 * - Empty state when no moderators exist
 */
export function ModeratorsManagement() {
  const navigate = useNavigate();

  // Search state with debounce
  const [searchInput, setSearchInput] = useState('');
  const [debouncedSearch, setDebouncedSearch] = useState('');

  // Debounce search input (500ms delay)
  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedSearch(searchInput);
    }, 500);

    return () => clearTimeout(timer);
  }, [searchInput]);

  // Fetch moderator stats
  const { data: stats, isLoading: statsLoading, error: statsError } = useModeratorStats();

  // Fetch moderators list with search filter
  const {
    data: moderatorsData,
    isLoading: moderatorsLoading,
    error: moderatorsError,
  } = useModerators(debouncedSearch || undefined);

  // Navigate to User Management
  const handleManageRoles = () => {
    navigate('/admin/users?role=Moderator');
  };

  // Show empty state if no moderators exist (and not loading)
  if (!statsLoading && stats?.totalModerators === 0) {
    return (
      <div>
        <ModeratorEmptyState />
      </div>
    );
  }

  return (
    <div className="space-y-8">
      {/* Page Header */}
      <div className="pb-6 border-b border-border/50">
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div>
            <h1 className="text-3xl font-bold tracking-tight">Moderator Analytics</h1>
            <p className="text-muted-foreground mt-2">Monitor moderator performance and activity</p>
          </div>
          <Button variant="secondary" onClick={handleManageRoles}>
            <Settings className="h-4 w-4 mr-2" />
            Manage Roles
          </Button>
        </div>
      </div>

      {/* Error Alerts */}
      {statsError && (
        <Alert variant="destructive">
          <AlertCircle className="h-4 w-4" />
          <AlertDescription>
            Failed to load moderator statistics. Please try again later.
          </AlertDescription>
        </Alert>
      )}

      {moderatorsError && (
        <Alert variant="destructive">
          <AlertCircle className="h-4 w-4" />
          <AlertDescription>
            Failed to load moderator list. Please try again later.
          </AlertDescription>
        </Alert>
      )}

      {/* Stats Bar */}
      <ModeratorStatsCards stats={stats} isLoading={statsLoading} />

      {/* Moderator List Section */}
      <div className="space-y-6">
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div>
            <h2 className="text-xl font-semibold">Moderators</h2>
            <p className="text-sm text-muted-foreground">Activity metrics from the last 30 days</p>
          </div>
          {/* Search Input */}
          <div className="relative max-w-md w-full">
            <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 h-4 w-4 text-muted-foreground" />
            <Input
              placeholder="Search moderators by name or email..."
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              className="pl-9"
            />
          </div>
        </div>

        <ModeratorTable
          moderators={moderatorsData?.moderators || []}
          isLoading={moderatorsLoading}
        />

        {/* Total Count */}
        {moderatorsData && moderatorsData.totalCount > 0 && (
          <div className="text-sm text-muted-foreground text-center">
            Showing {moderatorsData.moderators.length} of {moderatorsData.totalCount} moderators
          </div>
        )}
      </div>
    </div>
  );
}
