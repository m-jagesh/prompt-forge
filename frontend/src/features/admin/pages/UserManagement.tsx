import { adminApi, UserRoleResponse } from '@core/api/admin';
import { UserRoleManager } from '@features/admin/components/UserRoleManager';
import { useToast } from '@shared/hooks/use-toast';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Card, CardContent } from '@shared/ui/card';
import { Input } from '@shared/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { AlertCircle, Filter, Search, Shield, UserCheck, Users } from '@shared/icons';
import { useMemo, useState } from 'react';

/**
 * UserManagement page - Allows admins to manage users and assign/remove roles
 * Updated with minimal, clean UI/UX design principles
 */
export function UserManagement() {
  const [searchTerm, setSearchTerm] = useState('');
  const [roleFilter, setRoleFilter] = useState<string>('all');
  const [statusFilter, setStatusFilter] = useState<string>('all');
  const { toast } = useToast();
  const queryClient = useQueryClient();

  // Fetch all users
  const {
    data: users = [],
    isLoading,
    error,
  } = useQuery<UserRoleResponse[]>({
    queryKey: ['admin', 'users'],
    queryFn: () => adminApi.getAllUsers(),
  });

  // Filter and compute stats
  const { filteredUsers, stats } = useMemo(() => {
    let filtered = users;

    // Apply search filter
    if (searchTerm) {
      const search = searchTerm.toLowerCase();
      filtered = filtered.filter((user) => {
        const userName = (user as any).userName || (user as any).username || '';
        return (
          user.email.toLowerCase().includes(search) ||
          userName.toLowerCase().includes(search) ||
          user.roles.some((role) => role.toLowerCase().includes(search))
        );
      });
    }

    // Apply role filter
    if (roleFilter !== 'all') {
      filtered = filtered.filter((user) => user.roles.includes(roleFilter));
    }

    // Apply status filter
    if (statusFilter === 'verified') {
      filtered = filtered.filter((user) => user.emailConfirmed);
    } else if (statusFilter === 'unverified') {
      filtered = filtered.filter((user) => !user.emailConfirmed);
    }

    // Calculate statistics
    const totalUsers = users.length;
    const admins = users.filter((u) => u.roles.includes('Admin')).length;
    const moderators = users.filter((u) => u.roles.includes('Moderator')).length;
    const verified = users.filter((u) => u.emailConfirmed).length;

    return {
      filteredUsers: filtered,
      stats: { totalUsers, admins, moderators, verified },
    };
  }, [users, searchTerm, roleFilter, statusFilter]);

  // Assign role mutation
  const assignRoleMutation = useMutation({
    mutationFn: ({ userId, roleName }: { userId: string; roleName: string }) =>
      adminApi.assignRole(userId, { roleName }),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'users'] });
      toast({
        title: 'Role Assigned',
        description: `Successfully assigned ${data.roleName} role.`,
      });
    },
    onError: (error: any) => {
      const errorMessage = error.response?.data?.detail || 'Failed to assign role';
      toast({
        title: 'Assignment Failed',
        description: errorMessage,
        variant: 'destructive',
      });
    },
  });

  // Remove role mutation
  const removeRoleMutation = useMutation({
    mutationFn: ({ userId, roleName }: { userId: string; roleName: string }) =>
      adminApi.removeRole(userId, roleName),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'users'] });
      toast({
        title: 'Role Removed',
        description: `Successfully removed ${data.roleName} role.`,
      });
    },
    onError: (error: any) => {
      const errorMessage = error.response?.data?.detail || 'Failed to remove role';

      // Check for last admin prevention
      if (errorMessage.includes('last administrator') || errorMessage.includes('last admin')) {
        toast({
          title: 'Cannot Remove Admin Role',
          description: errorMessage,
          variant: 'destructive',
        });
      } else {
        toast({
          title: 'Removal Failed',
          description: errorMessage,
          variant: 'destructive',
        });
      }
    },
  });

  const handleAssignRole = (userId: string, roleName: string) => {
    assignRoleMutation.mutate({ userId, roleName });
  };

  const handleRemoveRole = (userId: string, roleName: string) => {
    removeRoleMutation.mutate({ userId, roleName });
  };

  const handleClearFilters = () => {
    setSearchTerm('');
    setRoleFilter('all');
    setStatusFilter('all');
  };

  const hasActiveFilters = searchTerm || roleFilter !== 'all' || statusFilter !== 'all';

  if (error) {
    return (
      <div className="space-y-4">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">User Management</h1>
          <p className="text-muted-foreground mt-2">Manage user accounts and role assignments</p>
        </div>

        <div className="bg-destructive/10 border border-destructive/20 rounded-lg p-6">
          <div className="flex items-center gap-3">
            <AlertCircle className="h-5 w-5 text-destructive" />
            <div>
              <h3 className="font-semibold text-destructive">Error Loading Users</h3>
              <p className="text-sm text-muted-foreground mt-1">
                {error instanceof Error ? error.message : 'An error occurred while loading users'}
              </p>
            </div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-8">
      {/* Header */}
      <div className="pb-6 border-b border-border/50">
        <h1 className="text-3xl font-bold tracking-tight">User Management</h1>
        <p className="text-muted-foreground mt-2">
          Manage user accounts, roles, and permissions across the platform
        </p>
      </div>

      {/* Statistics Bar */}
      <div className="bg-muted/30 border border-border/50 rounded-lg p-6">
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6">
          <div className="flex items-center gap-4">
            <div className="h-12 w-12 rounded-lg bg-primary/10 flex items-center justify-center">
              <Users className="h-6 w-6 text-primary" />
            </div>
            <div>
              <div className="text-2xl font-bold">{stats.totalUsers}</div>
              <div className="text-sm text-muted-foreground">Total Users</div>
            </div>
          </div>

          <div className="flex items-center gap-4">
            <div className="h-12 w-12 rounded-lg bg-red-500/10 flex items-center justify-center">
              <Shield className="h-6 w-6 text-red-600" />
            </div>
            <div>
              <div className="text-2xl font-bold">{stats.admins}</div>
              <div className="text-sm text-muted-foreground">Administrators</div>
            </div>
          </div>

          <div className="flex items-center gap-4">
            <div className="h-12 w-12 rounded-lg bg-blue-500/10 flex items-center justify-center">
              <Shield className="h-6 w-6 text-blue-600" />
            </div>
            <div>
              <div className="text-2xl font-bold">{stats.moderators}</div>
              <div className="text-sm text-muted-foreground">Moderators</div>
            </div>
          </div>

          <div className="flex items-center gap-4">
            <div className="h-12 w-12 rounded-lg bg-green-500/10 flex items-center justify-center">
              <UserCheck className="h-6 w-6 text-green-600" />
            </div>
            <div>
              <div className="text-2xl font-bold">{stats.verified}</div>
              <div className="text-sm text-muted-foreground">Verified Accounts</div>
            </div>
          </div>
        </div>
      </div>

      {/* Search and Filters Section */}
      <div className="space-y-4">
        <div className="flex items-center gap-2 text-sm font-medium">
          <Filter className="h-4 w-4 text-muted-foreground" />
          <span>Search & Filters</span>
        </div>

        <div className="bg-muted/20 border border-border/50 rounded-lg p-4">
          <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
            {/* Search Input */}
            <div className="md:col-span-2">
              <div className="relative">
                <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
                <Input
                  placeholder="Search by email, username, or role..."
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  className="pl-9"
                />
              </div>
            </div>

            {/* Role Filter */}
            <div>
              <Select value={roleFilter} onValueChange={setRoleFilter}>
                <SelectTrigger>
                  <SelectValue placeholder="Filter by role" />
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
              <Select value={statusFilter} onValueChange={setStatusFilter}>
                <SelectTrigger>
                  <SelectValue placeholder="Filter by status" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">All Status</SelectItem>
                  <SelectItem value="verified">Verified</SelectItem>
                  <SelectItem value="unverified">Unverified</SelectItem>
                </SelectContent>
              </Select>
            </div>
          </div>

          {/* Active Filters Indicator */}
          {hasActiveFilters && (
            <div className="mt-4 pt-4 border-t border-border/50 flex items-center justify-between">
              <div className="text-sm text-muted-foreground">
                Showing {filteredUsers.length} of {stats.totalUsers} users
              </div>
              <Button variant="ghost" size="sm" onClick={handleClearFilters} className="h-8">
                Clear filters
              </Button>
            </div>
          )}
        </div>
      </div>

      {/* Users Table Section */}
      <div className="space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <h2 className="text-lg font-semibold">User Directory</h2>
            <p className="text-sm text-muted-foreground mt-1">
              {filteredUsers.length} user{filteredUsers.length !== 1 ? 's' : ''} found
            </p>
          </div>
        </div>

        <Card className="border-border/50">
          <CardContent className="p-0">
            {isLoading ? (
              <div className="flex flex-col items-center justify-center py-16">
                <div className="relative">
                  <Users className="h-12 w-12 text-muted-foreground/20" />
                  <div className="absolute inset-0 flex items-center justify-center">
                    <div className="h-8 w-8 border-4 border-primary border-t-transparent rounded-full animate-spin" />
                  </div>
                </div>
                <p className="text-sm text-muted-foreground mt-4">Loading users...</p>
              </div>
            ) : filteredUsers.length === 0 ? (
              <div className="flex flex-col items-center justify-center py-16">
                <Users className="h-12 w-12 text-muted-foreground/20 mb-4" />
                <p className="text-muted-foreground">
                  {hasActiveFilters ? 'No users found matching your filters' : 'No users found'}
                </p>
                {hasActiveFilters && (
                  <Button variant="outline" size="sm" onClick={handleClearFilters} className="mt-4">
                    Clear filters
                  </Button>
                )}
              </div>
            ) : (
              <div className="overflow-x-auto">
                <Table>
                  <TableHeader>
                    <TableRow className="hover:bg-transparent border-border/50">
                      <TableHead className="font-semibold">User</TableHead>
                      <TableHead className="font-semibold">Email</TableHead>
                      <TableHead className="font-semibold">Roles</TableHead>
                      <TableHead className="font-semibold">Status</TableHead>
                      <TableHead className="text-right font-semibold">Actions</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {filteredUsers.map((user, index) => {
                      // Handle both userName and username casing from backend
                      const displayName =
                        (user as any).userName ||
                        (user as any).username ||
                        user.email?.split('@')[0] ||
                        'Unknown';

                      return (
                        <TableRow
                          key={user.id}
                          className="border-border/50 hover:bg-muted/30 transition-colors"
                        >
                          <TableCell className="font-medium">{displayName}</TableCell>
                          <TableCell className="text-muted-foreground">{user.email}</TableCell>
                          <TableCell>
                            <div className="flex gap-1.5 flex-wrap">
                              {user.roles.map((role) => (
                                <Badge
                                  key={role}
                                  variant="secondary"
                                  className={
                                    role === 'Admin'
                                      ? 'bg-red-500/10 text-red-700 border-red-200'
                                      : role === 'Moderator'
                                        ? 'bg-blue-500/10 text-blue-700 border-blue-200'
                                        : 'bg-muted'
                                  }
                                >
                                  {role}
                                </Badge>
                              ))}
                            </div>
                          </TableCell>
                          <TableCell>
                            {user.emailConfirmed ? (
                              <Badge
                                variant="outline"
                                className="bg-green-50 text-green-700 border-green-200 dark:bg-green-900/20 dark:text-green-400 dark:border-green-800"
                              >
                                <UserCheck className="h-3 w-3 mr-1" />
                                Verified
                              </Badge>
                            ) : (
                              <Badge
                                variant="outline"
                                className="bg-yellow-50 text-yellow-700 border-yellow-200 dark:bg-yellow-900/20 dark:text-yellow-400 dark:border-yellow-800"
                              >
                                <AlertCircle className="h-3 w-3 mr-1" />
                                Unverified
                              </Badge>
                            )}
                          </TableCell>
                          <TableCell className="text-right">
                            <UserRoleManager
                              user={user}
                              onAssignRole={handleAssignRole}
                              onRemoveRole={handleRemoveRole}
                              isLoading={
                                assignRoleMutation.isPending || removeRoleMutation.isPending
                              }
                            />
                          </TableCell>
                        </TableRow>
                      );
                    })}
                  </TableBody>
                </Table>
              </div>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
