/**
 * User Management Page (V2)
 * Admin page for managing users, viewing details, and handling suspensions
 */

import { adminApiV2, type UserDetailDto, type UserSearchParams } from '@core/api/admin-v2';
import { useToast } from '@shared/hooks/use-toast';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import { Input } from '@shared/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Skeleton } from '@shared/ui/skeleton';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { AlertCircle, Search, Users } from '@shared/icons';
import { useState } from 'react';
import { SuspendDialog } from '../components/SuspendDialog';
import { UserDetailsDialog } from '../components/UserDetailsDialog';
import { UserTable } from '../components/UserTable';

export function UserManagementV2() {
  const queryClient = useQueryClient();
  const { toast } = useToast();

  // Search filters
  const [searchParams, setSearchParams] = useState<UserSearchParams>({
    email: '',
    role: 'all',
    status: 'all',
    page: 1,
    pageSize: 20,
    sortBy: 'createdAt',
    sortOrder: 'desc',
  });

  // Dialog states
  const [suspendDialogOpen, setSuspendDialogOpen] = useState(false);
  const [unsuspendDialogUserId, setUnsuspendDialogUserId] = useState<string | null>(null);
  const [detailsDialogUserId, setDetailsDialogUserId] = useState<string | null>(null);
  const [selectedUser, setSelectedUser] = useState<UserDetailDto | null>(null);

  // Fetch users
  const {
    data: userList,
    isLoading,
    error,
  } = useQuery({
    queryKey: ['admin', 'users', searchParams],
    queryFn: () => adminApiV2.searchUsers(searchParams),
  });

  // Suspend user mutation
  const suspendMutation = useMutation({
    mutationFn: ({
      userId,
      reason,
      duration,
    }: {
      userId: string;
      reason: string;
      duration?: number;
    }) => adminApiV2.suspendUser(userId, { reason, duration }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'users'] });
      toast({
        title: 'User suspended',
        description: 'The user has been suspended successfully.',
      });
      setSuspendDialogOpen(false);
      setSelectedUser(null);
    },
    onError: (error: any) => {
      toast({
        title: 'Suspension failed',
        description: error.response?.data?.message || 'Failed to suspend user',
        variant: 'destructive',
      });
    },
  });

  // Unsuspend user mutation
  const unsuspendMutation = useMutation({
    mutationFn: (userId: string) => adminApiV2.unsuspendUser(userId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'users'] });
      toast({
        title: 'User unsuspended',
        description: 'The user suspension has been removed.',
      });
      setUnsuspendDialogUserId(null);
    },
    onError: (error: any) => {
      toast({
        title: 'Unsuspension failed',
        description: error.response?.data?.message || 'Failed to unsuspend user',
        variant: 'destructive',
      });
    },
  });

  // Handlers
  const handleSearch = () => {
    setSearchParams((prev) => ({ ...prev, page: 1 }));
  };

  const handleSuspend = (user: UserDetailDto) => {
    setSelectedUser(user);
    setSuspendDialogOpen(true);
  };

  const handleConfirmSuspend = (reason: string, duration?: number) => {
    if (selectedUser) {
      suspendMutation.mutate({ userId: selectedUser.id, reason, duration });
    }
  };

  const handleUnsuspend = (user: UserDetailDto) => {
    setUnsuspendDialogUserId(user.id);
    unsuspendMutation.mutate(user.id);
  };

  const handleViewDetails = (user: UserDetailDto) => {
    setDetailsDialogUserId(user.id);
  };

  const handlePageChange = (newPage: number) => {
    setSearchParams((prev) => ({ ...prev, page: newPage }));
  };

  const totalPages = userList ? Math.ceil(userList.totalCount / searchParams.pageSize!) : 0;

  return (
    <div className="space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-3xl font-bold flex items-center gap-2">
          <Users className="h-8 w-8" />
          User Management
        </h1>
        <p className="text-muted-foreground mt-1">Search, view, and manage user accounts</p>
      </div>

      {/* Filters */}
      <Card>
        <CardHeader>
          <CardTitle>Search Filters</CardTitle>
          <CardDescription>Filter users by email, role, or status</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
            {/* Email Search */}
            <div className="md:col-span-2">
              <Input
                placeholder="Search by email..."
                value={searchParams.email}
                onChange={(e) => setSearchParams((prev) => ({ ...prev, email: e.target.value }))}
                onKeyDown={(e) => e.key === 'Enter' && handleSearch()}
              />
            </div>

            {/* Role Filter */}
            <div>
              <Select
                value={searchParams.role || 'all'}
                onValueChange={(v) =>
                  setSearchParams((prev) => ({
                    ...prev,
                    role: v === 'all' ? undefined : v,
                    page: 1,
                  }))
                }
              >
                <SelectTrigger>
                  <SelectValue placeholder="All Roles" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">All Roles</SelectItem>
                  <SelectItem value="Admin">Admin</SelectItem>
                  <SelectItem value="Moderator">Moderator</SelectItem>
                  <SelectItem value="User">User</SelectItem>
                </SelectContent>
              </Select>
            </div>

            {/* Status Filter */}
            <div>
              <Select
                value={searchParams.status}
                onValueChange={(v) =>
                  setSearchParams((prev) => ({ ...prev, status: v as any, page: 1 }))
                }
              >
                <SelectTrigger>
                  <SelectValue placeholder="All Statuses" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">All Statuses</SelectItem>
                  <SelectItem value="active">Active</SelectItem>
                  <SelectItem value="suspended">Suspended</SelectItem>
                </SelectContent>
              </Select>
            </div>
          </div>

          <div className="mt-4">
            <Button onClick={handleSearch}>
              <Search className="h-4 w-4 mr-2" />
              Search
            </Button>
          </div>
        </CardContent>
      </Card>

      {/* Results */}
      <Card>
        <CardHeader>
          <CardTitle>Users</CardTitle>
          <CardDescription>
            {userList ? (
              <>
                Showing {(searchParams.page! - 1) * searchParams.pageSize! + 1}-
                {Math.min(searchParams.page! * searchParams.pageSize!, userList.totalCount)} of{' '}
                {userList.totalCount} users
              </>
            ) : (
              'Loading users...'
            )}
          </CardDescription>
        </CardHeader>
        <CardContent>
          {/* Loading State */}
          {isLoading && (
            <div className="space-y-3">
              <Skeleton className="h-12 w-full" />
              <Skeleton className="h-12 w-full" />
              <Skeleton className="h-12 w-full" />
            </div>
          )}

          {/* Error State */}
          {error && (
            <Alert variant="destructive">
              <AlertCircle className="h-4 w-4" />
              <AlertDescription>Failed to load users. Please try again.</AlertDescription>
            </Alert>
          )}

          {/* User Table */}
          {!isLoading && !error && userList && (
            <>
              <UserTable
                users={userList.users}
                onSuspend={handleSuspend}
                onUnsuspend={(userId) => {
                  const user = userList.users.find((u) => u.id === userId);
                  if (user) handleUnsuspend(user);
                }}
                onViewDetails={handleViewDetails}
              />

              {/* Pagination */}
              {totalPages > 1 && (
                <div className="flex items-center justify-between mt-6">
                  <p className="text-sm text-muted-foreground">
                    Page {searchParams.page} of {totalPages}
                  </p>
                  <div className="flex gap-2">
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={() => handlePageChange(searchParams.page! - 1)}
                      disabled={searchParams.page === 1}
                    >
                      Previous
                    </Button>
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={() => handlePageChange(searchParams.page! + 1)}
                      disabled={searchParams.page === totalPages}
                    >
                      Next
                    </Button>
                  </div>
                </div>
              )}
            </>
          )}
        </CardContent>
      </Card>

      {/* Suspend Dialog */}
      {selectedUser && (
        <SuspendDialog
          open={suspendDialogOpen}
          onOpenChange={setSuspendDialogOpen}
          user={selectedUser}
          onConfirm={handleConfirmSuspend}
          isLoading={suspendMutation.isPending}
        />
      )}

      {/* User Details Dialog */}
      {detailsDialogUserId && (
        <UserDetailsDialog
          open={!!detailsDialogUserId}
          onOpenChange={(open) => !open && setDetailsDialogUserId(null)}
          userId={detailsDialogUserId}
          onSuspend={() => {
            const user = userList?.users.find((u) => u.id === detailsDialogUserId);
            if (user) {
              setDetailsDialogUserId(null);
              handleSuspend(user);
            }
          }}
          onUnsuspend={() => {
            if (detailsDialogUserId) {
              setDetailsDialogUserId(null);
              unsuspendMutation.mutate(detailsDialogUserId);
            }
          }}
        />
      )}
    </div>
  );
}
