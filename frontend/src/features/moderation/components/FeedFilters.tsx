/**
 * FeedFilters Component
 * Filter controls for moderation feed
 */

import type { UnifiedModerationFeedQuery } from '@core/api/moderation-v2';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Search, X } from '@shared/icons';

export interface FeedFiltersProps {
  /** Current filter values */
  filters: UnifiedModerationFeedQuery;
  /** Callback when filters change */
  onFiltersChange: (filters: UnifiedModerationFeedQuery) => void;
  /** Whether filters are being applied */
  isLoading?: boolean;
}

/**
 * FeedFilters - Filter controls for moderation feed
 */
export function FeedFilters({ filters, onFiltersChange, isLoading = false }: FeedFiltersProps) {
  const updateFilter = (key: keyof UnifiedModerationFeedQuery, value: any) => {
    onFiltersChange({
      ...filters,
      [key]: value,
      page: 1, // Reset to page 1 when filters change
    });
  };

  const handleClearFilters = () => {
    onFiltersChange({
      type: 'all',
      status: 'pending',
      contentType: 'all',
      sortBy: 'priority',
      page: 1,
      pageSize: 20,
    });
  };

  const hasActiveFilters =
    filters.type !== 'all' ||
    filters.status !== 'pending' ||
    filters.contentType !== 'all' ||
    filters.startDate ||
    filters.endDate;

  return (
    <Card>
      <CardHeader>
        <div className="flex items-center justify-between">
          <div>
            <CardTitle className="flex items-center gap-2">
              <Search className="h-5 w-5" />
              Filters
            </CardTitle>
            <CardDescription>Filter and sort moderation items</CardDescription>
          </div>
          {hasActiveFilters && (
            <Button variant="ghost" size="sm" onClick={handleClearFilters} disabled={isLoading}>
              <X className="h-4 w-4 mr-1" />
              Clear Filters
            </Button>
          )}
        </div>
      </CardHeader>
      <CardContent>
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          {/* Type Filter */}
          <div className="space-y-2">
            <Label htmlFor="type-filter">Item Type</Label>
            <Select
              value={filters.type || 'all'}
              onValueChange={(v) => updateFilter('type', v)}
              disabled={isLoading}
            >
              <SelectTrigger id="type-filter">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">All Types</SelectItem>
                <SelectItem value="flag">Flags</SelectItem>
                <SelectItem value="hidden_content">Hidden Content</SelectItem>
                <SelectItem value="action">Recent Actions</SelectItem>
              </SelectContent>
            </Select>
          </div>

          {/* Status Filter */}
          <div className="space-y-2">
            <Label htmlFor="status-filter">Status</Label>
            <Select
              value={filters.status || 'pending'}
              onValueChange={(v) => updateFilter('status', v)}
              disabled={isLoading}
            >
              <SelectTrigger id="status-filter">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">All Statuses</SelectItem>
                <SelectItem value="pending">Pending</SelectItem>
                <SelectItem value="resolved">Resolved</SelectItem>
                <SelectItem value="dismissed">Dismissed</SelectItem>
              </SelectContent>
            </Select>
          </div>

          {/* Content Type Filter */}
          <div className="space-y-2">
            <Label htmlFor="content-type-filter">Content Type</Label>
            <Select
              value={filters.contentType || 'all'}
              onValueChange={(v) => updateFilter('contentType', v)}
              disabled={isLoading}
            >
              <SelectTrigger id="content-type-filter">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">All Content</SelectItem>
                <SelectItem value="prompt">Prompts</SelectItem>
                <SelectItem value="comment">Comments</SelectItem>
              </SelectContent>
            </Select>
          </div>

          {/* Sort Order */}
          <div className="space-y-2">
            <Label htmlFor="sort-filter">Sort By</Label>
            <Select
              value={filters.sortBy || 'priority'}
              onValueChange={(v) => updateFilter('sortBy', v)}
              disabled={isLoading}
            >
              <SelectTrigger id="sort-filter">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="priority">Priority (High to Low)</SelectItem>
                <SelectItem value="date">Date (Newest First)</SelectItem>
              </SelectContent>
            </Select>
          </div>
        </div>

        {/* Date Range Filters */}
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mt-4">
          <div className="space-y-2">
            <Label htmlFor="start-date">Start Date</Label>
            <Input
              id="start-date"
              type="date"
              value={filters.startDate || ''}
              onChange={(e) => updateFilter('startDate', e.target.value || undefined)}
              disabled={isLoading}
            />
          </div>
          <div className="space-y-2">
            <Label htmlFor="end-date">End Date</Label>
            <Input
              id="end-date"
              type="date"
              value={filters.endDate || ''}
              onChange={(e) => updateFilter('endDate', e.target.value || undefined)}
              disabled={isLoading}
            />
          </div>
        </div>
      </CardContent>
    </Card>
  );
}
