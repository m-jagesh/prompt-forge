import * as securityApi from '@/core/api/security';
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
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@shared/ui/tabs';
import { Textarea } from '@shared/ui/textarea';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  Activity,
  AlertTriangle,
  Ban,
  Check,
  Eye,
  EyeOff,
  KeyRound,
  Plus,
  Trash2,
} from '@shared/icons';
import { useState } from 'react';

export default function AdminSecurityPage() {
  const [activeTab, setActiveTab] = useState('overview');
  const { toast } = useToast();
  const queryClient = useQueryClient();

  // Fetch security stats
  const { data: stats, isLoading: statsLoading } = useQuery({
    queryKey: ['security', 'stats'],
    queryFn: securityApi.getSecurityStats,
    refetchInterval: 30000, // Refresh every 30 seconds
  });

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold">Security Center</h1>
          <p className="text-muted-foreground">
            Manage IP blocking, security alerts, and monitor threats
          </p>
        </div>
      </div>

      {/* Overview Stats */}
      <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
        <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-4">
          <div className="flex items-center gap-3">
            <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
              <Ban className="h-5 w-5 text-muted-foreground" />
            </div>
            <div className="flex-1">
              <div className="text-2xl font-bold">
                {statsLoading ? '...' : (stats?.ActiveIpBlocks ?? 0)}
              </div>
              <div className="text-sm font-medium text-muted-foreground">Active IP Blocks</div>
              <div className="text-xs text-muted-foreground">
                {statsLoading ? '...' : (stats?.TotalIpBlocks ?? 0)} total blocks
              </div>
            </div>
          </div>

          <div className="flex items-center gap-3">
            <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
              <AlertTriangle className="h-5 w-5 text-muted-foreground" />
            </div>
            <div className="flex-1">
              <div className="text-2xl font-bold">
                {statsLoading ? '...' : (stats?.UnreviewedAlerts ?? 0)}
              </div>
              <div className="text-sm font-medium text-muted-foreground">Unreviewed Alerts</div>
              <div className="text-xs text-muted-foreground">
                {statsLoading ? '...' : (stats?.CriticalAlerts ?? 0)} critical
              </div>
            </div>
          </div>

          <div className="flex items-center gap-3">
            <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
              <KeyRound className="h-5 w-5 text-muted-foreground" />
            </div>
            <div className="flex-1">
              <div className="text-2xl font-bold">
                {statsLoading ? '...' : (stats?.FailedLogins24h ?? 0)}
              </div>
              <div className="text-sm font-medium text-muted-foreground">Failed Logins (24h)</div>
              <div className="text-xs text-muted-foreground">
                {statsLoading ? '...' : (stats?.FailedLogins7d ?? 0)} in 7 days
              </div>
            </div>
          </div>

          <div className="flex items-center gap-3">
            <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-background border">
              <Activity className="h-5 w-5 text-muted-foreground" />
            </div>
            <div className="flex-1">
              <div className="text-2xl font-bold">
                {statsLoading ? '...' : (stats?.BruteForceAlerts24h ?? 0)}
              </div>
              <div className="text-sm font-medium text-muted-foreground">Brute Force (24h)</div>
              <div className="text-xs text-muted-foreground">Detected attacks</div>
            </div>
          </div>
        </div>
      </div>

      {/* Main Content Tabs */}
      <Tabs value={activeTab} onValueChange={setActiveTab}>
        <TabsList className="grid w-full grid-cols-3">
          <TabsTrigger value="ip-blocks">IP Blocks</TabsTrigger>
          <TabsTrigger value="alerts">Security Alerts</TabsTrigger>
          <TabsTrigger value="failed-logins">Failed Logins</TabsTrigger>
        </TabsList>

        <TabsContent value="ip-blocks" className="space-y-4">
          <IpBlocksTab />
        </TabsContent>

        <TabsContent value="alerts" className="space-y-4">
          <SecurityAlertsTab />
        </TabsContent>

        <TabsContent value="failed-logins" className="space-y-4">
          <FailedLoginsTab />
        </TabsContent>
      </Tabs>
    </div>
  );
}

// ============= IP BLOCKS TAB =============

function IpBlocksTab() {
  const [showCreateDialog, setShowCreateDialog] = useState(false);
  const [activeOnly, setActiveOnly] = useState<boolean>(true);
  const { toast } = useToast();
  const queryClient = useQueryClient();

  const { data: ipBlocks, isLoading } = useQuery({
    queryKey: ['security', 'ip-blocks', activeOnly],
    queryFn: () => securityApi.getIpBlocks(activeOnly),
  });

  const deleteBlock = useMutation({
    mutationFn: securityApi.deleteIpBlock,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['security', 'ip-blocks'] });
      queryClient.invalidateQueries({ queryKey: ['security', 'stats'] });
      toast({ title: 'IP block removed successfully' });
    },
    onError: () => {
      toast({ title: 'Failed to remove IP block', variant: 'destructive' });
    },
  });

  const toggleBlock = useMutation({
    mutationFn: ({ id, isActive }: { id: number; isActive: boolean }) =>
      securityApi.updateIpBlock(id, { isActive }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['security', 'ip-blocks'] });
      queryClient.invalidateQueries({ queryKey: ['security', 'stats'] });
      toast({ title: 'IP block updated successfully' });
    },
    onError: () => {
      toast({ title: 'Failed to update IP block', variant: 'destructive' });
    },
  });

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-2xl font-semibold">IP Blocks</h2>
          <p className="text-sm text-muted-foreground">Manage blocked IP addresses and ranges</p>
        </div>
        <div className="flex items-center gap-2">
          <Select
            value={activeOnly ? 'active' : 'all'}
            onValueChange={(value) => setActiveOnly(value === 'active')}
          >
            <SelectTrigger className="w-[180px]">
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="active">Active Only</SelectItem>
              <SelectItem value="all">All Blocks</SelectItem>
            </SelectContent>
          </Select>
          <Button onClick={() => setIsBlockDialogOpen(true)} size="sm">
            <Plus className="h-4 w-4 mr-2" />
            Block IP
          </Button>
        </div>
      </div>

      <div className="border border-border/50 rounded-lg p-4 bg-muted/10">
        {isLoading ? (
          <p>Loading...</p>
        ) : !ipBlocks?.blocks.length ? (
          <p className="text-muted-foreground text-center py-8">No IP blocks found</p>
        ) : (
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>IP Address</TableHead>
                <TableHead>Reason</TableHead>
                <TableHead>Type</TableHead>
                <TableHead>Status</TableHead>
                <TableHead>Triggers</TableHead>
                <TableHead>Created</TableHead>
                <TableHead>Expires</TableHead>
                <TableHead className="text-right">Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {ipBlocks.blocks.map((block) => (
                <TableRow key={block.id}>
                  <TableCell className="font-mono">{block.ipAddress}</TableCell>
                  <TableCell className="max-w-xs truncate">{block.reason}</TableCell>
                  <TableCell>
                    <Badge variant={block.blockType === 'Automatic' ? 'default' : 'outline'}>
                      {block.blockType}
                    </Badge>
                  </TableCell>
                  <TableCell>
                    <Badge variant={block.isActive ? 'destructive' : 'secondary'}>
                      {block.isActive ? 'Active' : 'Inactive'}
                    </Badge>
                  </TableCell>
                  <TableCell>
                    {block.triggerCount > 0 ? (
                      <span className="text-sm">{block.triggerCount}x</span>
                    ) : (
                      <span className="text-muted-foreground text-sm">None</span>
                    )}
                  </TableCell>
                  <TableCell className="text-sm">
                    {new Date(block.createdAt).toLocaleDateString()}
                  </TableCell>
                  <TableCell className="text-sm">
                    {block.expiresAt ? (
                      new Date(block.expiresAt).toLocaleDateString()
                    ) : (
                      <span className="text-muted-foreground">Never</span>
                    )}
                  </TableCell>
                  <TableCell className="text-right">
                    <div className="flex items-center justify-end gap-2">
                      <Button
                        size="sm"
                        variant="ghost"
                        onClick={() =>
                          toggleBlock.mutate({ id: block.id, isActive: !block.isActive })
                        }
                      >
                        {block.isActive ? (
                          <EyeOff className="h-4 w-4" />
                        ) : (
                          <Eye className="h-4 w-4" />
                        )}
                      </Button>
                      <Button
                        size="sm"
                        variant="ghost"
                        onClick={() => deleteBlock.mutate(block.id)}
                      >
                        <Trash2 className="h-4 w-4" />
                      </Button>
                    </div>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        )}
      </div>

      <CreateIpBlockDialog open={showCreateDialog} onOpenChange={setShowCreateDialog} />
    </div>
  );
}

function CreateIpBlockDialog({
  open,
  onOpenChange,
}: {
  open: boolean;
  onOpenChange: (open: boolean) => void;
}) {
  const [ipAddress, setIpAddress] = useState('');
  const [reason, setReason] = useState('');
  const [expiresAt, setExpiresAt] = useState('');
  const { toast } = useToast();
  const queryClient = useQueryClient();

  const createBlock = useMutation({
    mutationFn: securityApi.createIpBlock,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['security', 'ip-blocks'] });
      queryClient.invalidateQueries({ queryKey: ['security', 'stats'] });
      toast({ title: 'IP blocked successfully' });
      onOpenChange(false);
      setIpAddress('');
      setReason('');
      setExpiresAt('');
    },
    onError: () => {
      toast({ title: 'Failed to block IP', variant: 'destructive' });
    },
  });

  const handleSubmit = () => {
    if (!ipAddress || !reason) {
      toast({ title: 'Please fill in all required fields', variant: 'destructive' });
      return;
    }

    createBlock.mutate({
      ipAddress,
      reason,
      expiresAt: expiresAt || undefined,
    });
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Block IP Address</DialogTitle>
          <DialogDescription>
            Block an IP address or CIDR range from accessing the platform
          </DialogDescription>
        </DialogHeader>

        <div className="space-y-4">
          <div>
            <Label htmlFor="ipAddress">IP Address or CIDR Range *</Label>
            <Input
              id="ipAddress"
              placeholder="192.168.1.100 or 192.168.1.0/24"
              value={ipAddress}
              onChange={(e) => setIpAddress(e.target.value)}
            />
          </div>

          <div>
            <Label htmlFor="reason">Reason *</Label>
            <Textarea
              id="reason"
              placeholder="Why is this IP being blocked?"
              value={reason}
              onChange={(e) => setReason(e.target.value)}
              rows={3}
            />
          </div>

          <div>
            <Label htmlFor="expiresAt">Expires At (Optional)</Label>
            <Input
              id="expiresAt"
              type="datetime-local"
              value={expiresAt}
              onChange={(e) => setExpiresAt(e.target.value)}
            />
          </div>
        </div>

        <DialogFooter>
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            Cancel
          </Button>
          <Button onClick={handleSubmit} disabled={createBlock.isPending}>
            Block IP
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}

// ============= SECURITY ALERTS TAB =============

function SecurityAlertsTab() {
  const [alertType, setAlertType] = useState<string>('');
  const [severity, setSeverity] = useState<string>('');
  const [isReviewed, setIsReviewed] = useState<string>('unreviewed');
  const [selectedAlert, setSelectedAlert] = useState<securityApi.SecurityAlert | null>(null);
  const [showReviewDialog, setShowReviewDialog] = useState(false);
  const { toast } = useToast();
  const queryClient = useQueryClient();

  const { data: alerts, isLoading } = useQuery({
    queryKey: ['security', 'alerts', alertType, severity, isReviewed],
    queryFn: () =>
      securityApi.getSecurityAlerts({
        alertType: alertType || undefined,
        severity: severity || undefined,
        isReviewed: isReviewed === 'all' ? undefined : isReviewed === 'reviewed',
        limit: 100,
      }),
  });

  const reviewAlert = useMutation({
    mutationFn: ({ id, notes }: { id: number; notes: string }) =>
      securityApi.reviewSecurityAlert(id, { reviewNotes: notes }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['security', 'alerts'] });
      queryClient.invalidateQueries({ queryKey: ['security', 'stats'] });
      toast({ title: 'Alert reviewed successfully' });
      setShowReviewDialog(false);
      setSelectedAlert(null);
    },
    onError: () => {
      toast({ title: 'Failed to review alert', variant: 'destructive' });
    },
  });

  const getSeverityColor = (sev: string) => {
    switch (sev.toLowerCase()) {
      case 'critical':
        return 'destructive';
      case 'high':
        return 'default';
      case 'medium':
        return 'secondary';
      default:
        return 'outline';
    }
  };

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-2xl font-semibold">Security Alerts</h2>
          <p className="text-sm text-muted-foreground">Review and respond to security events</p>
        </div>
        <div className="flex items-center gap-2">
          <Select value={alertType} onValueChange={setAlertType}>
            <SelectTrigger className="w-[180px]">
              <SelectValue placeholder="All Types" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="">All Types</SelectItem>
              <SelectItem value="FailedLogin">Failed Login</SelectItem>
              <SelectItem value="BruteForce">Brute Force</SelectItem>
              <SelectItem value="SuspiciousActivity">Suspicious Activity</SelectItem>
              <SelectItem value="RateLimitExceeded">Rate Limit</SelectItem>
            </SelectContent>
          </Select>

          <Select value={severity} onValueChange={setSeverity}>
            <SelectTrigger className="w-[180px]">
              <SelectValue placeholder="All Severities" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="">All Severities</SelectItem>
              <SelectItem value="Critical">Critical</SelectItem>
              <SelectItem value="High">High</SelectItem>
              <SelectItem value="Medium">Medium</SelectItem>
              <SelectItem value="Low">Low</SelectItem>
            </SelectContent>
          </Select>

          <Select value={isReviewed} onValueChange={setIsReviewed}>
            <SelectTrigger className="w-[180px]">
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="unreviewed">Unreviewed</SelectItem>
              <SelectItem value="reviewed">Reviewed</SelectItem>
              <SelectItem value="all">All</SelectItem>
            </SelectContent>
          </Select>
        </div>
      </div>

      <div className="border border-border/50 rounded-lg p-4 bg-muted/10">
        {isLoading ? (
          <p>Loading...</p>
        ) : !alerts?.alerts.length ? (
          <p className="text-muted-foreground text-center py-8">No alerts found</p>
        ) : (
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Type</TableHead>
                <TableHead>Severity</TableHead>
                <TableHead>Message</TableHead>
                <TableHead>IP Address</TableHead>
                <TableHead>User</TableHead>
                <TableHead>Time</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {alerts.alerts.map((alert) => (
                <TableRow key={alert.id}>
                  <TableCell>
                    <Badge variant="outline">{alert.alertType}</Badge>
                  </TableCell>
                  <TableCell>
                    <Badge variant={getSeverityColor(alert.severity)}>{alert.severity}</Badge>
                  </TableCell>
                  <TableCell className="max-w-xs truncate">{alert.message}</TableCell>
                  <TableCell className="font-mono text-sm">
                    {alert.ipAddress || <span className="text-muted-foreground">-</span>}
                  </TableCell>
                  <TableCell className="text-sm">
                    {alert.userEmail || <span className="text-muted-foreground">-</span>}
                  </TableCell>
                  <TableCell className="text-sm">
                    {new Date(alert.createdAt).toLocaleString()}
                  </TableCell>
                  <TableCell>
                    {alert.isReviewed ? (
                      <Badge variant="secondary">
                        <Check className="h-3 w-3 mr-1" />
                        Reviewed
                      </Badge>
                    ) : (
                      <Badge variant="outline">Pending</Badge>
                    )}
                  </TableCell>
                  <TableCell className="text-right">
                    {!alert.isReviewed && (
                      <Button
                        size="sm"
                        variant="ghost"
                        onClick={() => {
                          setSelectedAlert(alert);
                          setShowReviewDialog(true);
                        }}
                      >
                        Review
                      </Button>
                    )}
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        )}
      </div>

      <ReviewAlertDialog
        open={showReviewDialog}
        onOpenChange={setShowReviewDialog}
        alert={selectedAlert}
        onReview={(notes) => {
          if (selectedAlert) {
            reviewAlert.mutate({ id: selectedAlert.id, notes });
          }
        }}
      />
    </div>
  );
}

function ReviewAlertDialog({
  open,
  onOpenChange,
  alert,
  onReview,
}: {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  alert: securityApi.SecurityAlert | null;
  onReview: (notes: string) => void;
}) {
  const [notes, setNotes] = useState('');

  const handleSubmit = () => {
    if (!notes) return;
    onReview(notes);
    setNotes('');
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Review Security Alert</DialogTitle>
          <DialogDescription>Add your review notes for this security alert</DialogDescription>
        </DialogHeader>

        {alert && (
          <div className="space-y-4">
            <div className="rounded-lg border p-4 space-y-2">
              <div className="flex items-center justify-between">
                <span className="text-sm font-medium">Type:</span>
                <Badge variant="outline">{alert.alertType}</Badge>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-sm font-medium">Severity:</span>
                <Badge>{alert.severity}</Badge>
              </div>
              <div>
                <span className="text-sm font-medium">Message:</span>
                <p className="text-sm text-muted-foreground mt-1">{alert.message}</p>
              </div>
              {alert.ipAddress && (
                <div>
                  <span className="text-sm font-medium">IP Address:</span>
                  <p className="text-sm font-mono">{alert.ipAddress}</p>
                </div>
              )}
            </div>

            <div>
              <Label htmlFor="notes">Review Notes *</Label>
              <Textarea
                id="notes"
                placeholder="Add your review notes..."
                value={notes}
                onChange={(e) => setNotes(e.target.value)}
                rows={4}
              />
            </div>
          </div>
        )}

        <DialogFooter>
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            Cancel
          </Button>
          <Button onClick={handleSubmit} disabled={!notes}>
            Submit Review
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}

// ============= FAILED LOGINS TAB =============

function FailedLoginsTab() {
  const [hours, setHours] = useState(24);

  const { data: stats, isLoading } = useQuery({
    queryKey: ['security', 'failed-logins', hours],
    queryFn: () => securityApi.getFailedLoginStats(hours),
  });

  return (
    <div className="space-y-4">
      <div className="space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <h2 className="text-2xl font-semibold">Failed Login Statistics</h2>
            <p className="text-sm text-muted-foreground">Monitor failed authentication attempts</p>
          </div>
          <Select value={hours.toString()} onValueChange={(v) => setHours(parseInt(v))}>
            <SelectTrigger className="w-[180px]">
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="1">Last Hour</SelectItem>
              <SelectItem value="6">Last 6 Hours</SelectItem>
              <SelectItem value="24">Last 24 Hours</SelectItem>
              <SelectItem value="168">Last 7 Days</SelectItem>
            </SelectContent>
          </Select>
        </div>

        {isLoading ? (
          <p>Loading...</p>
        ) : (
          <div className="bg-muted/20 border border-border/50 rounded-lg p-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-6">
              <div>
                <div className="text-sm font-medium text-muted-foreground mb-1">
                  Total Failed Logins
                </div>
                <div className="text-2xl font-bold">{stats?.totalFailedLogins ?? 0}</div>
              </div>
              <div>
                <div className="text-sm font-medium text-muted-foreground mb-1">Unique IPs</div>
                <div className="text-2xl font-bold">{stats?.uniqueIpAddresses ?? 0}</div>
              </div>
              <div>
                <div className="text-sm font-medium text-muted-foreground mb-1">Unique Users</div>
                <div className="text-2xl font-bold">{stats?.uniqueUsers ?? 0}</div>
              </div>
            </div>
          </div>
        )}
      </div>

      <div className="grid gap-4 md:grid-cols-2">
        <div className="space-y-4">
          <div>
            <h3 className="text-lg font-semibold">Top Failed IPs</h3>
            <p className="text-sm text-muted-foreground">IPs with most failed login attempts</p>
          </div>
          <div className="border border-border/50 rounded-lg p-4 bg-muted/10">
            {isLoading ? (
              <p>Loading...</p>
            ) : !stats?.topFailedIps.length ? (
              <p className="text-muted-foreground text-center py-8">No data</p>
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>IP Address</TableHead>
                    <TableHead>Attempts</TableHead>
                    <TableHead>Last Attempt</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {stats.topFailedIps.map((ip, idx) => (
                    <TableRow key={idx}>
                      <TableCell className="font-mono">{ip.ipAddress}</TableCell>
                      <TableCell>
                        <Badge variant="destructive">{ip.failedAttempts}</Badge>
                      </TableCell>
                      <TableCell className="text-sm">
                        {new Date(ip.lastAttempt).toLocaleString()}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            )}
          </div>
        </div>

        <div className="space-y-4">
          <div>
            <h3 className="text-lg font-semibold">Top Failed Users</h3>
            <p className="text-sm text-muted-foreground">Users with most failed login attempts</p>
          </div>
          <div className="border border-border/50 rounded-lg p-4 bg-muted/10">
            {isLoading ? (
              <p>Loading...</p>
            ) : !stats?.topFailedUsers.length ? (
              <p className="text-muted-foreground text-center py-8">No data</p>
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Email</TableHead>
                    <TableHead>Attempts</TableHead>
                    <TableHead>Last Attempt</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {stats.topFailedUsers.map((user, idx) => (
                    <TableRow key={idx}>
                      <TableCell>{user.email}</TableCell>
                      <TableCell>
                        <Badge variant="destructive">{user.failedAttempts}</Badge>
                      </TableCell>
                      <TableCell className="text-sm">
                        {new Date(user.lastAttempt).toLocaleString()}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
