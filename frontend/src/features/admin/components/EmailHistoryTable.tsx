/**
 * EmailHistoryTable Component
 * Displays email history with filtering and pagination
 */
import type { EmailHistoryFilters, EmailHistoryResponse } from '@core/api/admin-emails';
import { ChevronLeft, ChevronRight, Mail, Search } from '@shared/icons';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { format } from 'date-fns';
import { useState } from 'react';

export interface EmailHistoryTableProps {
  /** List of email history records to display */
  emails: EmailHistoryResponse[];
  /** Total count of records (for pagination) */
  totalCount: number;
  /** Current filters */
  filters: EmailHistoryFilters;
  /** Callback when filters change */
  onFiltersChange: (filters: EmailHistoryFilters) => void;
  /** Whether data is loading */
  isLoading?: boolean;
}

/**
 * EmailHistoryTable - Displays email queue history with filtering
 */
export function EmailHistoryTable({
  emails,
  totalCount,
  filters,
  onFiltersChange,
  isLoading = false,
}: EmailHistoryTableProps) {
  const [localFilters, setLocalFilters] = useState<EmailHistoryFilters>(filters);

  // Format date helper
  const formatDate = (dateStr?: string | null) => {
    if (!dateStr) return 'N/A';
    try {
      return format(new Date(dateStr), 'MMM dd, yyyy HH:mm');
    } catch {
      return 'Invalid date';
    }
  };

  // Get status badge variant
  const getStatusBadgeVariant = (status: string) => {
    switch (status.toLowerCase()) {
      case 'sent':
        return 'default';
      case 'failed':
        return 'destructive';
      case 'pending':
        return 'secondary';
      case 'sending':
        return 'outline';
      default:
        return 'secondary';
    }
  };

  // Get priority badge variant
  const getPriorityBadgeVariant = (priority: string) => {
    switch (priority.toLowerCase()) {
      case 'critical':
        return 'destructive';
      case 'high':
        return 'default';
      case 'normal':
        return 'secondary';
      case 'low':
        return 'outline';
      default:
        return 'secondary';
    }
  };

  const handleApplyFilters = () => {
    onFiltersChange({ ...localFilters, skip: 0 });
  };

  const handleClearFilters = () => {
    const cleared: EmailHistoryFilters = { skip: 0, take: filters.take };
    setLocalFilters(cleared);
    onFiltersChange(cleared);
  };

  const handlePageChange = (direction: 'prev' | 'next') => {
    const currentSkip = filters.skip ?? 0;
    const currentTake = filters.take ?? 50;

    const newSkip =
      direction === 'next' ? currentSkip + currentTake : Math.max(0, currentSkip - currentTake);

    onFiltersChange({ ...filters, skip: newSkip });
  };

  const currentPage = Math.floor((filters.skip ?? 0) / (filters.take ?? 50)) + 1;
  const totalPages = Math.ceil(totalCount / (filters.take ?? 50));
  const hasNextPage = (filters.skip ?? 0) + (filters.take ?? 50) < totalCount;
  const hasPrevPage = (filters.skip ?? 0) > 0;

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-12 border border-border rounded-lg">
        <div className="text-muted-foreground">Loading email history...</div>
      </div>
    );
  }

  return (
    <div className="space-y-4">
      {/* Filters */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-4 p-4 border border-border rounded-lg bg-muted/30">
        <div className="space-y-2">
          <Label htmlFor="status-filter">Status</Label>
          <Select
            value={localFilters.status ?? 'all'}
            onValueChange={(value) =>
              setLocalFilters({ ...localFilters, status: value === 'all' ? undefined : value })
            }
          >
            <SelectTrigger id="status-filter">
              <SelectValue placeholder="All statuses" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="all">All Statuses</SelectItem>
              <SelectItem value="Sent">Sent</SelectItem>
              <SelectItem value="Failed">Failed</SelectItem>
              <SelectItem value="Pending">Pending</SelectItem>
              <SelectItem value="Sending">Sending</SelectItem>
            </SelectContent>
          </Select>
        </div>

        <div className="space-y-2">
          <Label htmlFor="type-filter">Email Type</Label>
          <Select
            value={localFilters.emailType ?? 'all'}
            onValueChange={(value) =>
              setLocalFilters({ ...localFilters, emailType: value === 'all' ? undefined : value })
            }
          >
            <SelectTrigger id="type-filter">
              <SelectValue placeholder="All types" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="all">All Types</SelectItem>
              <SelectItem value="Welcome">Welcome</SelectItem>
              <SelectItem value="CommentNotification">Comment Notification</SelectItem>
              <SelectItem value="VoteMilestone">Vote Milestone</SelectItem>
              <SelectItem value="ContentModerated">Content Moderated</SelectItem>
              <SelectItem value="PasswordReset">Password Reset</SelectItem>
              <SelectItem value="WeeklyDigest">Weekly Digest</SelectItem>
            </SelectContent>
          </Select>
        </div>

        <div className="space-y-2">
          <Label htmlFor="user-filter">User ID</Label>
          <Input
            id="user-filter"
            placeholder="Filter by user"
            value={localFilters.userId ?? ''}
            onChange={(e) =>
              setLocalFilters({ ...localFilters, userId: e.target.value || undefined })
            }
          />
        </div>

        <div className="flex items-end gap-2">
          <Button onClick={handleApplyFilters} className="flex-1">
            <Search className="h-4 w-4 mr-2" />
            Apply
          </Button>
          <Button onClick={handleClearFilters} variant="outline">
            Clear
          </Button>
        </div>
      </div>

      {/* Table */}
      {emails.length === 0 ? (
        <div className="flex flex-col items-center justify-center py-12 border border-border rounded-lg">
          <Mail className="h-12 w-12 text-muted-foreground/20 mb-4" />
          <p className="text-muted-foreground">No emails found</p>
        </div>
      ) : (
        <div className="border border-border rounded-lg overflow-hidden">
          <Table>
            <TableHeader>
              <TableRow className="bg-muted/50">
                <TableHead className="font-semibold">ID</TableHead>
                <TableHead className="font-semibold">Recipient</TableHead>
                <TableHead className="font-semibold">Subject</TableHead>
                <TableHead className="font-semibold">Type</TableHead>
                <TableHead className="font-semibold">Status</TableHead>
                <TableHead className="font-semibold">Priority</TableHead>
                <TableHead className="font-semibold">Attempts</TableHead>
                <TableHead className="font-semibold">Queued</TableHead>
                <TableHead className="font-semibold">Sent</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {emails.map((email) => (
                <TableRow key={email.id} className="hover:bg-muted/30">
                  {/* ID */}
                  <TableCell className="font-mono text-sm">{email.id}</TableCell>

                  {/* Recipient */}
                  <TableCell>
                    <div className="max-w-[200px] truncate" title={email.recipientEmail}>
                      {email.recipientEmail}
                    </div>
                  </TableCell>

                  {/* Subject */}
                  <TableCell>
                    <div className="max-w-[250px] truncate" title={email.subject}>
                      {email.subject}
                    </div>
                  </TableCell>

                  {/* Type */}
                  <TableCell>
                    <Badge variant="outline" className="font-mono text-xs">
                      {email.emailType}
                    </Badge>
                  </TableCell>

                  {/* Status */}
                  <TableCell>
                    <Badge variant={getStatusBadgeVariant(email.status)}>{email.status}</Badge>
                  </TableCell>

                  {/* Priority */}
                  <TableCell>
                    <Badge variant={getPriorityBadgeVariant(email.priority)}>
                      {email.priority}
                    </Badge>
                  </TableCell>

                  {/* Attempts */}
                  <TableCell className="text-center">{email.attempts}</TableCell>

                  {/* Queued */}
                  <TableCell className="text-sm text-muted-foreground">
                    {formatDate(email.queuedAt)}
                  </TableCell>

                  {/* Sent */}
                  <TableCell className="text-sm text-muted-foreground">
                    {formatDate(email.sentAt)}
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      )}

      {/* Pagination */}
      {emails.length > 0 && (
        <div className="flex items-center justify-between">
          <div className="text-sm text-muted-foreground">
            Showing {(filters.skip ?? 0) + 1} to{' '}
            {Math.min((filters.skip ?? 0) + emails.length, totalCount)} of {totalCount} emails
          </div>
          <div className="flex items-center gap-2">
            <Button
              variant="outline"
              size="sm"
              onClick={() => handlePageChange('prev')}
              disabled={!hasPrevPage}
            >
              <ChevronLeft className="h-4 w-4 mr-1" />
              Previous
            </Button>
            <div className="text-sm text-muted-foreground px-3">
              Page {currentPage} of {totalPages}
            </div>
            <Button
              variant="outline"
              size="sm"
              onClick={() => handlePageChange('next')}
              disabled={!hasNextPage}
            >
              Next
              <ChevronRight className="h-4 w-4 ml-1" />
            </Button>
          </div>
        </div>
      )}
    </div>
  );
}
