/**
 * UserTable Component
 * Table displaying users with actions
 */

import { type UserDetailDto } from '@core/api/admin-v2';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@shared/ui/table';
import { format } from 'date-fns';
import { Ban, Eye, Shield, Unlock, UserCheck } from '@shared/icons';

export interface UserTableProps {
  /** List of users to display */
  users: UserDetailDto[];
  /** Callback when suspending a user */
  onSuspend: (user: UserDetailDto) => void;
  /** Callback when unsuspending a user */
  onUnsuspend: (userId: string) => void;
  /** Callback when viewing user details */
  onViewDetails: (user: UserDetailDto) => void;
  /** Whether any action is loading */
  isLoading?: boolean;
}

/**
 * UserTable - Displays users in a table with actions
 */
export function UserTable({
  users,
  onSuspend,
  onUnsuspend,
  onViewDetails,
  isLoading = false,
}: UserTableProps) {
  // Format date helper
  const formatDate = (dateStr?: string) => {
    if (!dateStr) return 'Never';
    try {
      return format(new Date(dateStr), 'MMM dd, yyyy');
    } catch {
      return 'Invalid date';
    }
  };

  // Get role badge variant
  const getRoleBadgeVariant = (roles: string[]) => {
    if (roles.includes('Admin')) return 'destructive';
    if (roles.includes('Moderator')) return 'default';
    return 'secondary';
  };

  if (users.length === 0) {
    return (
      <div className="flex flex-col items-center justify-center py-12 border border-border rounded-lg">
        <UserCheck className="h-12 w-12 text-muted-foreground/20 mb-4" />
        <p className="text-muted-foreground">No users found</p>
      </div>
    );
  }

  return (
    <div className="border border-border rounded-lg overflow-hidden">
      <Table>
        <TableHeader>
          <TableRow className="bg-muted/50">
            <TableHead className="font-semibold">User</TableHead>
            <TableHead className="font-semibold">Email</TableHead>
            <TableHead className="font-semibold">Roles</TableHead>
            <TableHead className="font-semibold">Status</TableHead>
            <TableHead className="font-semibold">Joined</TableHead>
            <TableHead className="font-semibold">Last Login</TableHead>
            <TableHead className="text-right font-semibold">Actions</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {users.map((user) => (
            <TableRow key={user.id} className="hover:bg-muted/30">
              {/* User Column */}
              <TableCell className="font-medium">
                <div className="flex items-center gap-2">
                  {user.userName || 'N/A'}
                  {user.emailConfirmed && <UserCheck className="h-4 w-4 text-green-600" />}
                </div>
              </TableCell>

              {/* Email Column */}
              <TableCell className="text-muted-foreground">{user.email}</TableCell>

              {/* Roles Column */}
              <TableCell>
                <div className="flex gap-1 flex-wrap">
                  {user.roles.map((role) => (
                    <Badge key={role} variant={getRoleBadgeVariant(user.roles)}>
                      {role === 'Admin' && <Shield className="h-3 w-3 mr-1" />}
                      {role}
                    </Badge>
                  ))}
                </div>
              </TableCell>

              {/* Status Column */}
              <TableCell>
                {user.isSuspended ? (
                  <div className="space-y-1">
                    <Badge variant="destructive" className="flex items-center gap-1 w-fit">
                      <Ban className="h-3 w-3" />
                      Suspended
                    </Badge>
                    {user.suspensionReason && (
                      <p className="text-xs text-muted-foreground">{user.suspensionReason}</p>
                    )}
                  </div>
                ) : (
                  <Badge variant="outline" className="bg-green-50 text-green-700 border-green-200">
                    Active
                  </Badge>
                )}
              </TableCell>

              {/* Joined Column */}
              <TableCell className="text-sm">{formatDate(user.createdAt)}</TableCell>

              {/* Last Login Column */}
              <TableCell className="text-sm">{formatDate(user.lastLoginAt)}</TableCell>

              {/* Actions Column */}
              <TableCell className="text-right">
                <div className="flex items-center justify-end gap-2">
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => onViewDetails(user)}
                    disabled={isLoading}
                  >
                    <Eye className="h-4 w-4 mr-1" />
                    Details
                  </Button>
                  {user.isSuspended ? (
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={() => onUnsuspend(user.id)}
                      disabled={isLoading}
                    >
                      <Unlock className="h-4 w-4 mr-1" />
                      Unsuspend
                    </Button>
                  ) : (
                    <Button
                      variant="destructive"
                      size="sm"
                      onClick={() => onSuspend(user)}
                      disabled={isLoading}
                    >
                      <Ban className="h-4 w-4 mr-1" />
                      Suspend
                    </Button>
                  )}
                </div>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </div>
  );
}
