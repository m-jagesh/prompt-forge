import type { BulkPromptOperationResponse } from '@core/api/admin';
import { adminApi } from '@core/api/admin';
import { promptsApi } from '@core/api/prompts';
import { useToast } from '@shared/hooks/use-toast';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Checkbox } from '@shared/ui/checkbox';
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
import { Textarea } from '@shared/ui/textarea';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { AlertCircle, CheckCircle2, Eye, EyeOff, Loader2, XCircle } from '@shared/icons';
import { useState } from 'react';

const STATUS_OPTIONS = [
  { value: 'all', label: 'All Prompts' },
  { value: 'visible', label: 'Visible Only' },
  { value: 'hidden', label: 'Hidden Only' },
];

/**
 * AdminPromptsPage - Manage all prompts with bulk operations
 */
function AdminPromptsPage() {
  const [statusFilter, setStatusFilter] = useState<string>('all');
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [page, setPage] = useState<number>(1);
  const [pageSize] = useState<number>(20);

  // Selection state
  const [selectedIds, setSelectedIds] = useState<Set<string>>(new Set());
  const [selectAll, setSelectAll] = useState(false);

  // Dialog state
  const [bulkHideDialogOpen, setBulkHideDialogOpen] = useState(false);
  const [bulkUnhideDialogOpen, setBulkUnhideDialogOpen] = useState(false);
  const [resultsDialogOpen, setResultsDialogOpen] = useState(false);
  const [bulkHideReason, setBulkHideReason] = useState('');
  const [operationResult, setOperationResult] = useState<BulkPromptOperationResponse | null>(null);

  const queryClient = useQueryClient();
  const { toast } = useToast();

  // Fetch prompts
  const {
    data: promptsData,
    isLoading,
    error,
  } = useQuery({
    queryKey: ['admin', 'prompts', page, pageSize, statusFilter, searchTerm],
    queryFn: async () => {
      const result = await promptsApi.list({
        page,
        pageSize,
        sortBy: 'created',
        sortOrder: 'desc',
      });
      return result;
    },
  });

  // Bulk hide mutation
  const bulkHideMutation = useMutation({
    mutationFn: ({ promptIds, reason }: { promptIds: string[]; reason: string }) =>
      adminApi.bulkHidePrompts(promptIds, reason),
    onSuccess: (result) => {
      setOperationResult(result);
      setResultsDialogOpen(true);
      setBulkHideDialogOpen(false);
      setBulkHideReason('');
      setSelectedIds(new Set());
      setSelectAll(false);
      queryClient.invalidateQueries({ queryKey: ['admin', 'prompts'] });

      if (result.failedCount === 0) {
        toast({
          title: 'Success',
          description: `Successfully hidden ${result.successCount} prompts.`,
        });
      } else {
        toast({
          title: 'Partial Success',
          description: `Hidden ${result.successCount} prompts, ${result.failedCount} failed.`,
          variant: 'default',
        });
      }
    },
    onError: (error: any) => {
      toast({
        title: 'Error',
        description: error?.response?.data?.detail || 'Failed to hide prompts.',
        variant: 'destructive',
      });
    },
  });

  // Bulk unhide mutation
  const bulkUnhideMutation = useMutation({
    mutationFn: (promptIds: string[]) => adminApi.bulkUnhidePrompts(promptIds),
    onSuccess: (result) => {
      setOperationResult(result);
      setResultsDialogOpen(true);
      setBulkUnhideDialogOpen(false);
      setSelectedIds(new Set());
      setSelectAll(false);
      queryClient.invalidateQueries({ queryKey: ['admin', 'prompts'] });

      if (result.failedCount === 0) {
        toast({
          title: 'Success',
          description: `Successfully restored ${result.successCount} prompts.`,
        });
      } else {
        toast({
          title: 'Partial Success',
          description: `Restored ${result.successCount} prompts, ${result.failedCount} failed.`,
          variant: 'default',
        });
      }
    },
    onError: (error: any) => {
      toast({
        title: 'Error',
        description: error?.response?.data?.detail || 'Failed to unhide prompts.',
        variant: 'destructive',
      });
    },
  });

  const prompts = promptsData?.items || [];
  const totalCount = promptsData?.totalCount || 0;

  // Apply client-side filtering (since backend doesn't support status filter)
  const filteredPrompts = prompts.filter((prompt) => {
    const matchesStatus =
      statusFilter === 'all' ||
      (statusFilter === 'visible' && !prompt.isHidden) ||
      (statusFilter === 'hidden' && prompt.isHidden);

    const matchesSearch =
      !searchTerm ||
      prompt.title.toLowerCase().includes(searchTerm.toLowerCase()) ||
      prompt.contentPreview.toLowerCase().includes(searchTerm.toLowerCase());

    return matchesStatus && matchesSearch;
  });

  const handleSelectAll = () => {
    if (selectAll) {
      setSelectedIds(new Set());
      setSelectAll(false);
    } else {
      const allIds = new Set<string>(filteredPrompts.map((p) => p.id));
      setSelectedIds(allIds);
      setSelectAll(true);
    }
  };

  const handleToggleSelect = (id: string) => {
    const newSelected = new Set(selectedIds);
    if (newSelected.has(id)) {
      newSelected.delete(id);
    } else {
      newSelected.add(id);
    }
    setSelectedIds(newSelected);
    setSelectAll(newSelected.size === filteredPrompts.length);
  };

  const handleBulkHide = () => {
    if (selectedIds.size === 0) {
      toast({
        title: 'No Selection',
        description: 'Please select prompts to hide.',
        variant: 'destructive',
      });
      return;
    }
    setBulkHideDialogOpen(true);
  };

  const handleBulkUnhide = () => {
    if (selectedIds.size === 0) {
      toast({
        title: 'No Selection',
        description: 'Please select prompts to unhide.',
        variant: 'destructive',
      });
      return;
    }
    setBulkUnhideDialogOpen(true);
  };

  const confirmBulkHide = () => {
    if (!bulkHideReason.trim()) {
      toast({
        title: 'Reason Required',
        description: 'Please provide a reason for hiding these prompts.',
        variant: 'destructive',
      });
      return;
    }

    bulkHideMutation.mutate({
      promptIds: Array.from(selectedIds),
      reason: bulkHideReason.trim(),
    });
  };

  const confirmBulkUnhide = () => {
    bulkUnhideMutation.mutate(Array.from(selectedIds));
  };

  if (isLoading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <Loader2 className="h-8 w-8 animate-spin text-primary" />
      </div>
    );
  }

  if (error) {
    return (
      <div>
        <div className="bg-destructive/10 border border-destructive/50 rounded-lg p-6">
          <div className="flex items-center gap-2 text-destructive mb-2">
            <AlertCircle className="h-5 w-5" />
            <h2 className="text-lg font-semibold">Error Loading Prompts</h2>
          </div>
          <p className="text-muted-foreground">
            {(error as any)?.response?.data?.detail || 'Failed to load prompts. Please try again.'}
          </p>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header Section */}
      <div className="pb-6 border-b border-border/50">
        <h1 className="text-3xl font-bold">Prompt Management</h1>
        <p className="text-muted-foreground mt-2">
          Manage, moderate, and perform bulk operations on prompts
        </p>
      </div>

      {/* Stats Bar */}
      <div className="bg-muted/30 border border-border/50 rounded-lg p-4">
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div>
            <p className="text-sm font-medium text-muted-foreground">Total Prompts</p>
            <div className="text-3xl font-bold mt-1">{totalCount}</div>
          </div>
          <div className="hidden md:block w-px h-12 bg-border/50" />
          <div>
            <p className="text-sm font-medium text-muted-foreground">Filtered Results</p>
            <div className="text-3xl font-bold mt-1">{filteredPrompts.length}</div>
          </div>
          <div className="hidden md:block w-px h-12 bg-border/50" />
          <div>
            <p className="text-sm font-medium text-muted-foreground">Selected</p>
            <div className="text-3xl font-bold mt-1">{selectedIds.size}</div>
          </div>
        </div>
      </div>

      {/* Filters Section */}
      <div className="bg-muted/20 border border-border/50 rounded-lg p-6 space-y-4">
        <h2 className="text-lg font-semibold">Search & Filter</h2>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {/* Search */}
          <div className="space-y-2">
            <Label htmlFor="search">Search</Label>
            <Input
              id="search"
              type="text"
              placeholder="Search by title or content..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
            />
          </div>

          {/* Status Filter */}
          <div className="space-y-2">
            <Label htmlFor="status-filter">Status</Label>
            <Select value={statusFilter} onValueChange={setStatusFilter}>
              <SelectTrigger id="status-filter">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {STATUS_OPTIONS.map((option) => (
                  <SelectItem key={option.value} value={option.value}>
                    {option.label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>
        </div>
      </div>

      {/* Bulk Actions Bar */}
      {selectedIds.size > 0 && (
        <div className="bg-primary/10 border-2 border-primary/50 rounded-lg p-4">
          <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
            <div className="flex items-center gap-2">
              <CheckCircle2 className="h-5 w-5 text-primary" />
              <span className="font-semibold">
                {selectedIds.size} prompt{selectedIds.size !== 1 ? 's' : ''} selected
              </span>
            </div>
            <div className="flex gap-2">
              <Button variant="outline" size="sm" onClick={() => setSelectedIds(new Set())}>
                Clear Selection
              </Button>
              <Button variant="destructive" size="sm" onClick={handleBulkHide}>
                <EyeOff className="h-4 w-4 mr-2" />
                Hide Selected
              </Button>
              <Button variant="default" size="sm" onClick={handleBulkUnhide}>
                <Eye className="h-4 w-4 mr-2" />
                Unhide Selected
              </Button>
            </div>
          </div>
        </div>
      )}

      {/* Prompts Table */}
      <div className="border border-border/50 rounded-lg overflow-hidden">
        <div className="bg-muted/10 px-6 py-4 border-b border-border/50">
          <h2 className="text-lg font-semibold">Prompts</h2>
          <p className="text-sm text-muted-foreground mt-1">
            {filteredPrompts.length} prompt{filteredPrompts.length !== 1 ? 's' : ''} loaded
          </p>
        </div>
        <div className="p-6">
          {filteredPrompts.length === 0 ? (
            <div className="text-center py-12 text-muted-foreground">
              No prompts found matching the current filters.
            </div>
          ) : (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead className="w-[50px]">
                    <Checkbox
                      checked={selectAll}
                      onCheckedChange={handleSelectAll}
                      aria-label="Select all"
                    />
                  </TableHead>
                  <TableHead>Title</TableHead>
                  <TableHead>Author</TableHead>
                  <TableHead>Views</TableHead>
                  <TableHead>Copies</TableHead>
                  <TableHead>Status</TableHead>
                  <TableHead>Created</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {filteredPrompts.map((prompt) => (
                  <TableRow key={prompt.id}>
                    <TableCell>
                      <Checkbox
                        checked={selectedIds.has(prompt.id)}
                        onCheckedChange={() => handleToggleSelect(prompt.id)}
                        aria-label={`Select ${prompt.title}`}
                      />
                    </TableCell>
                    <TableCell>
                      <div className="space-y-1 max-w-md">
                        <div className="font-medium">{prompt.title}</div>
                        <div className="text-xs text-muted-foreground">
                          {prompt.contentPreview?.substring(0, 100) || 'No preview available'}
                          {prompt.contentPreview && prompt.contentPreview.length > 100 && '...'}
                        </div>
                      </div>
                    </TableCell>
                    <TableCell className="text-sm">{prompt.authorName || 'Anonymous'}</TableCell>
                    <TableCell>{prompt.viewCount || 0}</TableCell>
                    <TableCell>{prompt.copyCount || 0}</TableCell>
                    <TableCell>
                      {prompt.isHidden ? (
                        <Badge variant="destructive">Hidden</Badge>
                      ) : (
                        <Badge variant="default">Visible</Badge>
                      )}
                    </TableCell>
                    <TableCell className="text-sm text-muted-foreground">
                      {new Date(prompt.createdAt).toLocaleDateString()}
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          )}
        </div>
      </div>

      {/* Bulk Hide Dialog */}
      <Dialog open={bulkHideDialogOpen} onOpenChange={setBulkHideDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Hide Selected Prompts</DialogTitle>
            <DialogDescription>
              You are about to hide {selectedIds.size} prompt{selectedIds.size !== 1 ? 's' : ''}.
              Provide a reason for this action.
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">
            <div className="space-y-2">
              <Label htmlFor="bulk-hide-reason">Reason *</Label>
              <Textarea
                id="bulk-hide-reason"
                placeholder="Explain why these prompts should be hidden..."
                value={bulkHideReason}
                onChange={(e) => setBulkHideReason(e.target.value)}
                rows={4}
                maxLength={500}
              />
              <p className="text-sm text-muted-foreground">
                {bulkHideReason.length} / 500 characters
              </p>
            </div>
          </div>
          <DialogFooter>
            <Button
              variant="outline"
              onClick={() => {
                setBulkHideDialogOpen(false);
                setBulkHideReason('');
              }}
            >
              Cancel
            </Button>
            <Button
              variant="destructive"
              onClick={confirmBulkHide}
              disabled={bulkHideMutation.isPending || !bulkHideReason.trim()}
            >
              {bulkHideMutation.isPending && <Loader2 className="h-4 w-4 mr-2 animate-spin" />}
              Hide {selectedIds.size} Prompt{selectedIds.size !== 1 ? 's' : ''}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Bulk Unhide Dialog */}
      <Dialog open={bulkUnhideDialogOpen} onOpenChange={setBulkUnhideDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Unhide Selected Prompts</DialogTitle>
            <DialogDescription>
              You are about to restore {selectedIds.size} prompt{selectedIds.size !== 1 ? 's' : ''}
              and make them visible to all users.
            </DialogDescription>
          </DialogHeader>
          <div className="py-4">
            <p className="text-sm text-muted-foreground">
              This action will make the selected prompts visible in search results and on the
              platform.
            </p>
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setBulkUnhideDialogOpen(false)}>
              Cancel
            </Button>
            <Button onClick={confirmBulkUnhide} disabled={bulkUnhideMutation.isPending}>
              {bulkUnhideMutation.isPending && <Loader2 className="h-4 w-4 mr-2 animate-spin" />}
              Unhide {selectedIds.size} Prompt{selectedIds.size !== 1 ? 's' : ''}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Results Dialog */}
      <Dialog open={resultsDialogOpen} onOpenChange={setResultsDialogOpen}>
        <DialogContent className="max-w-2xl">
          <DialogHeader>
            <DialogTitle>Bulk Operation Results</DialogTitle>
            <DialogDescription>
              {operationResult?.action} operation completed in {operationResult?.processingTimeMs}ms
            </DialogDescription>
          </DialogHeader>
          {operationResult && (
            <div className="space-y-4 py-4">
              {/* Summary */}
              <div className="grid grid-cols-3 gap-4">
                <div className="bg-muted/50 p-4 rounded-lg text-center">
                  <p className="text-sm text-muted-foreground">Total</p>
                  <p className="text-2xl font-bold">{operationResult.totalRequested}</p>
                </div>
                <div className="bg-green-50 dark:bg-green-950/20 p-4 rounded-lg text-center">
                  <p className="text-sm text-green-700 dark:text-green-400">Success</p>
                  <p className="text-2xl font-bold text-green-700 dark:text-green-400">
                    {operationResult.successCount}
                  </p>
                </div>
                <div className="bg-red-50 dark:bg-red-950/20 p-4 rounded-lg text-center">
                  <p className="text-sm text-red-700 dark:text-red-400">Failed</p>
                  <p className="text-2xl font-bold text-red-700 dark:text-red-400">
                    {operationResult.failedCount}
                  </p>
                </div>
              </div>

              {/* Errors List */}
              {operationResult.errors.length > 0 && (
                <div className="space-y-2">
                  <h3 className="font-semibold flex items-center gap-2">
                    <XCircle className="h-5 w-5 text-destructive" />
                    Failures ({operationResult.errors.length})
                  </h3>
                  <div className="max-h-60 overflow-y-auto space-y-2 border border-border/50 rounded-lg p-4">
                    {operationResult.errors.map((error, idx) => (
                      <div
                        key={idx}
                        className="flex items-start gap-2 text-sm bg-destructive/10 p-2 rounded"
                      >
                        <AlertCircle className="h-4 w-4 text-destructive mt-0.5 flex-shrink-0" />
                        <div className="flex-1">
                          <p className="font-mono text-xs text-muted-foreground">
                            {error.promptId}
                          </p>
                          <p className="text-destructive">{error.error}</p>
                        </div>
                      </div>
                    ))}
                  </div>
                </div>
              )}
            </div>
          )}
          <DialogFooter>
            <Button onClick={() => setResultsDialogOpen(false)}>Close</Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}

export { AdminPromptsPage };

export default AdminPromptsPage;
