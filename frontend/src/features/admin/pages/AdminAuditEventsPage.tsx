import {
  AuditEventResponse,
  AuditEventsFilters,
  exportAuditEvents,
  getAuditEvents,
} from '@shared/lib/api/audit';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { Download } from '@shared/icons';
import { useEffect, useState } from 'react';

const EVENT_TYPES = [
  'user.registered',
  'user.verified',
  'user.login',
  'user.logout',
  'user.password_changed',
  'token.refresh',
  'prompt.claimed',
  'prompt.created',
  'prompt.updated',
  'prompt.deleted',
  'bookmark.added',
  'bookmark.removed',
  'admin.audit_viewed',
  'audit.retention.started',
  'audit.retention.completed',
  'audit.retention.failed',
];

export default function AdminAuditEventsPage() {
  const [events, setEvents] = useState<AuditEventResponse[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [hasMore, setHasMore] = useState(false);
  const [nextCursor, setNextCursor] = useState<number | undefined>(undefined);

  // Filters
  const [eventType, setEventType] = useState<string>('');
  const [userId, setUserId] = useState<string>('');
  const [sessionId, setSessionId] = useState<string>('');
  const [startDate, setStartDate] = useState<string>('');
  const [endDate, setEndDate] = useState<string>('');
  const [pageSize, setPageSize] = useState<number>(50);
  const [exporting, setExporting] = useState(false);

  const loadEvents = async (cursor?: number, append: boolean = false) => {
    setLoading(true);
    setError(null);

    try {
      const filters: AuditEventsFilters = {
        cursor,
        pageSize,
      };
      if (eventType) filters.eventType = eventType;
      if (userId) filters.userId = userId;
      if (sessionId) filters.sessionId = sessionId;
      if (startDate) filters.startDate = new Date(startDate).toISOString();
      if (endDate) filters.endDate = new Date(endDate).toISOString();

      const response = await getAuditEvents(filters);

      if (append) {
        setEvents((prev) => [...prev, ...response.events]);
      } else {
        setEvents(response.events);
      }

      setHasMore(response.pagination.hasMore);
      setNextCursor(response.pagination.nextCursor);
    } catch (err: any) {
      setError(err.message || 'Failed to load audit events');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadEvents();
  }, []);

  const handleSearch = () => {
    loadEvents();
  };

  const handleReset = () => {
    setEventType('');
    setUserId('');
    setSessionId('');
    setStartDate('');
    setEndDate('');
    setPageSize(50);
    loadEvents();
  };

  const handleLoadMore = () => {
    if (nextCursor) {
      loadEvents(nextCursor, true);
    }
  };

  const handleExport = async () => {
    setExporting(true);
    setError(null);

    try {
      const filters: Omit<AuditEventsFilters, 'cursor' | 'pageSize'> = {};
      if (eventType) filters.eventType = eventType;
      if (userId) filters.userId = userId;
      if (sessionId) filters.sessionId = sessionId;
      if (startDate) filters.startDate = new Date(startDate).toISOString();
      if (endDate) filters.endDate = new Date(endDate).toISOString();

      await exportAuditEvents(filters);
    } catch (err: any) {
      setError(err.message || 'Failed to export audit events');
    } finally {
      setExporting(false);
    }
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleString();
  };

  const formatMetadata = (metadataJson?: string) => {
    if (!metadataJson) return '-';
    try {
      const metadata = JSON.parse(metadataJson);
      return JSON.stringify(metadata, null, 2);
    } catch {
      return metadataJson;
    }
  };

  return (
    <div className="space-y-8">
      {/* Header Section */}
      <div className="pb-6 border-b border-border/50">
        <h1 className="text-3xl font-bold">Audit Events</h1>
        <p className="text-muted-foreground">View and filter system audit events</p>
      </div>

      {/* Filters Section */}
      <div className="bg-muted/20 border border-border/50 rounded-lg p-6">
        <h2 className="text-lg font-semibold mb-4">Filters</h2>
        <div className="space-y-6">
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
            <div>
              <Label htmlFor="eventType">Event Type</Label>
              <Select
                value={eventType || 'all'}
                onValueChange={(val) => setEventType(val === 'all' ? '' : val)}
              >
                <SelectTrigger id="eventType">
                  <SelectValue placeholder="All events" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">All events</SelectItem>
                  {EVENT_TYPES.map((type) => (
                    <SelectItem key={type} value={type}>
                      {type}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>

            <div>
              <Label htmlFor="userId">User ID</Label>
              <Input
                id="userId"
                type="text"
                placeholder="User ID"
                value={userId}
                onChange={(e) => setUserId(e.target.value)}
              />
            </div>

            <div>
              <Label htmlFor="sessionId">Session ID (Correlation)</Label>
              <Input
                id="sessionId"
                type="text"
                placeholder="Session ID"
                value={sessionId}
                onChange={(e) => setSessionId(e.target.value)}
              />
            </div>

            <div>
              <Label htmlFor="pageSize">Page Size</Label>
              <Select value={pageSize.toString()} onValueChange={(val) => setPageSize(Number(val))}>
                <SelectTrigger id="pageSize">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="25">25</SelectItem>
                  <SelectItem value="50">50</SelectItem>
                  <SelectItem value="100">100</SelectItem>
                  <SelectItem value="200">200</SelectItem>
                </SelectContent>
              </Select>
            </div>

            <div>
              <Label htmlFor="startDate">Start Date</Label>
              <Input
                id="startDate"
                type="datetime-local"
                value={startDate}
                onChange={(e) => setStartDate(e.target.value)}
              />
            </div>

            <div>
              <Label htmlFor="endDate">End Date</Label>
              <Input
                id="endDate"
                type="datetime-local"
                value={endDate}
                onChange={(e) => setEndDate(e.target.value)}
              />
            </div>
          </div>

          <div className="flex flex-wrap gap-2 items-center pt-4 border-t border-border/50">
            <Button onClick={handleSearch} disabled={loading}>
              {loading ? 'Searching...' : 'Search'}
            </Button>
            <Button onClick={handleReset} variant="outline" disabled={loading}>
              Reset
            </Button>
            <Button
              onClick={handleExport}
              variant="outline"
              disabled={exporting || loading}
              className="ml-auto"
            >
              <Download className="mr-2 h-4 w-4" />
              {exporting ? 'Exporting...' : 'Export CSV'}
            </Button>
          </div>
        </div>
      </div>

      {/* Error */}
      {error && (
        <Alert variant="destructive">
          <AlertDescription>{error}</AlertDescription>
        </Alert>
      )}

      {/* Results Section */}
      <div className="border-t border-border/50 pt-6">
        {events.length === 0 && !loading && (
          <div className="text-center py-8 text-muted-foreground bg-muted/20 border border-border/50 rounded-lg">
            No audit events found
          </div>
        )}

        {events.length > 0 && (
          <div className="space-y-4">
            <div className="bg-muted/20 border border-border/50 rounded-lg overflow-hidden">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>ID</TableHead>
                    <TableHead>Occurred At</TableHead>
                    <TableHead>Event Type</TableHead>
                    <TableHead>User</TableHead>
                    <TableHead>IP Address</TableHead>
                    <TableHead>Prompt</TableHead>
                    <TableHead>Metadata</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {events.map((event) => (
                    <TableRow key={event.id} className="hover:bg-muted/30 transition-colors">
                      <TableCell className="font-mono text-xs">{event.id}</TableCell>
                      <TableCell className="whitespace-nowrap">
                        {formatDate(event.occurredAt)}
                      </TableCell>
                      <TableCell>
                        <span className="inline-flex items-center px-2 py-1 rounded-full text-xs font-medium bg-blue-100 text-blue-800">
                          {event.eventType}
                        </span>
                      </TableCell>
                      <TableCell>
                        {event.userEmail ? (
                          <div>
                            <div className="font-medium">{event.userEmail}</div>
                            <div className="text-xs text-muted-foreground">{event.userId}</div>
                          </div>
                        ) : (
                          <span className="text-muted-foreground">-</span>
                        )}
                      </TableCell>
                      <TableCell className="font-mono text-xs">{event.ipAddress || '-'}</TableCell>
                      <TableCell>
                        {event.promptTitle ? (
                          <div>
                            <div className="font-medium">{event.promptTitle}</div>
                            <div className="text-xs text-muted-foreground">{event.promptId}</div>
                          </div>
                        ) : (
                          <span className="text-muted-foreground">-</span>
                        )}
                      </TableCell>
                      <TableCell>
                        <details className="cursor-pointer">
                          <summary className="text-sm text-blue-600 hover:text-blue-800">
                            View
                          </summary>
                          <pre className="mt-2 text-xs bg-gray-50 p-2 rounded max-w-md overflow-x-auto">
                            {formatMetadata(event.metadataJson)}
                          </pre>
                        </details>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </div>

            {/* Load More */}
            {hasMore && (
              <div className="text-center">
                <Button onClick={handleLoadMore} disabled={loading} variant="outline">
                  {loading ? 'Loading...' : 'Load More'}
                </Button>
              </div>
            )}

            {/* Results Count */}
            <div className="text-sm text-muted-foreground text-center">
              Showing {events.length} events
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
