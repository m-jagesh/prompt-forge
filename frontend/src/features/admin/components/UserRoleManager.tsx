import { UserRoleResponse } from '@core/api/admin';
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from '@shared/ui/alert-dialog';
import { Button } from '@shared/ui/button';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@shared/ui/dropdown-menu';
import { AlertTriangle, Loader2, Minus, Plus, Settings, Shield } from '@shared/icons';
import { useState } from 'react';

interface UserRoleManagerProps {
  user: UserRoleResponse;
  onAssignRole: (userId: string, roleName: string) => void;
  onRemoveRole: (userId: string, roleName: string) => void;
  isLoading?: boolean;
}

/**
 * UserRoleManager component - Dropdown to assign/remove roles for a user
 * Updated with improved UI/UX and visual feedback
 */
export function UserRoleManager({
  user,
  onAssignRole,
  onRemoveRole,
  isLoading = false,
}: UserRoleManagerProps) {
  const [showRemoveDialog, setShowRemoveDialog] = useState(false);
  const [roleToRemove, setRoleToRemove] = useState<string | null>(null);

  // Handle both userName and username (backend inconsistency)
  const userName = (user as any).userName || (user as any).username || user.email;

  const allRoles = ['Admin', 'Moderator', 'User'];
  const availableRolesToAssign = allRoles.filter((role) => !user.roles.includes(role));

  const handleRemoveClick = (roleName: string) => {
    setRoleToRemove(roleName);
    setShowRemoveDialog(true);
  };

  const confirmRemove = () => {
    if (roleToRemove) {
      onRemoveRole(user.id, roleToRemove);
      setShowRemoveDialog(false);
      setRoleToRemove(null);
    }
  };

  const getRoleIcon = (role: string) => {
    if (role === 'Admin' || role === 'Moderator') {
      return <Shield className="mr-2 h-3.5 w-3.5" />;
    }
    return null;
  };

  const getRoleColor = (role: string) => {
    if (role === 'Admin') return 'text-red-600 dark:text-red-400';
    if (role === 'Moderator') return 'text-blue-600 dark:text-blue-400';
    return '';
  };

  return (
    <>
      <DropdownMenu>
        <DropdownMenuTrigger asChild>
          <Button
            variant="ghost"
            size="sm"
            disabled={isLoading}
            className="h-8 w-8 p-0 hover:bg-muted/50 transition-colors"
          >
            {isLoading ? (
              <Loader2 className="h-4 w-4 animate-spin text-primary" />
            ) : (
              <Settings className="h-4 w-4" />
            )}
          </Button>
        </DropdownMenuTrigger>
        <DropdownMenuContent align="end" className="w-64">
          <DropdownMenuLabel className="flex items-center gap-2">
            <Shield className="h-4 w-4 text-primary" />
            <span>Manage Roles</span>
          </DropdownMenuLabel>
          <div className="px-2 pb-1">
            <p className="text-xs text-muted-foreground">
              User: <span className="font-medium">{userName}</span>
            </p>
          </div>
          <DropdownMenuSeparator />

          {/* Assign Role Section */}
          {availableRolesToAssign.length > 0 ? (
            <>
              <DropdownMenuLabel className="text-xs font-semibold text-muted-foreground uppercase tracking-wider px-2 py-1.5">
                Assign Role
              </DropdownMenuLabel>
              <div className="px-1 pb-1">
                {availableRolesToAssign.map((role) => (
                  <DropdownMenuItem
                    key={`assign-${role}`}
                    onClick={() => onAssignRole(user.id, role)}
                    disabled={isLoading}
                    className="cursor-pointer hover:bg-green-50 dark:hover:bg-green-950/20 transition-colors"
                  >
                    <Plus className="mr-2 h-4 w-4 text-green-600 dark:text-green-400" />
                    {getRoleIcon(role)}
                    <span className="font-medium">Assign {role}</span>
                  </DropdownMenuItem>
                ))}
              </div>
              <DropdownMenuSeparator />
            </>
          ) : (
            <>
              <div className="px-3 py-2">
                <p className="text-xs text-muted-foreground text-center">
                  User has all available roles
                </p>
              </div>
              <DropdownMenuSeparator />
            </>
          )}

          {/* Remove Role Section */}
          {user.roles.length > 0 ? (
            <>
              <DropdownMenuLabel className="text-xs font-semibold text-muted-foreground uppercase tracking-wider px-2 py-1.5">
                Remove Role
              </DropdownMenuLabel>
              <div className="px-1">
                {user.roles.map((role) => (
                  <DropdownMenuItem
                    key={`remove-${role}`}
                    onClick={() => handleRemoveClick(role)}
                    disabled={isLoading}
                    className={`cursor-pointer hover:bg-red-50 dark:hover:bg-red-950/20 transition-colors ${getRoleColor(
                      role
                    )}`}
                  >
                    <Minus className="mr-2 h-4 w-4 text-red-600 dark:text-red-400" />
                    {getRoleIcon(role)}
                    <span className="font-medium">Remove {role}</span>
                  </DropdownMenuItem>
                ))}
              </div>
            </>
          ) : (
            <div className="px-3 py-2">
              <p className="text-xs text-muted-foreground text-center">
                No roles assigned to remove
              </p>
            </div>
          )}
        </DropdownMenuContent>
      </DropdownMenu>

      {/* Confirmation Dialog for Role Removal */}
      <AlertDialog open={showRemoveDialog} onOpenChange={setShowRemoveDialog}>
        <AlertDialogContent className="max-w-md">
          <AlertDialogHeader>
            <AlertDialogTitle className="flex items-center gap-2">
              <div className="h-10 w-10 rounded-full bg-red-100 dark:bg-red-900/20 flex items-center justify-center">
                <AlertTriangle className="h-5 w-5 text-red-600 dark:text-red-400" />
              </div>
              <span>Remove {roleToRemove} Role?</span>
            </AlertDialogTitle>
            <AlertDialogDescription className="space-y-3 pt-2">
              <p>
                You are about to remove the{' '}
                <span className="font-semibold text-foreground">{roleToRemove}</span> role from:
              </p>

              <div className="bg-muted/50 border border-border/50 rounded-lg p-3">
                <div className="flex items-center gap-2">
                  <div className="h-8 w-8 rounded-full bg-primary/10 flex items-center justify-center text-xs font-semibold">
                    {userName.charAt(0).toUpperCase()}
                  </div>
                  <div>
                    <div className="font-medium text-sm text-foreground">{userName}</div>
                    <div className="text-xs text-muted-foreground">{user.email}</div>
                  </div>
                </div>
              </div>

              {roleToRemove === 'Admin' && (
                <div className="bg-yellow-50 dark:bg-yellow-900/20 border border-yellow-200 dark:border-yellow-800 rounded-lg p-3 flex gap-3">
                  <AlertTriangle className="h-5 w-5 text-yellow-600 dark:text-yellow-400 flex-shrink-0 mt-0.5" />
                  <div className="space-y-1">
                    <p className="text-sm font-medium text-yellow-900 dark:text-yellow-100">
                      Important Warning
                    </p>
                    <p className="text-xs text-yellow-800 dark:text-yellow-200">
                      If this is the last administrator, the removal will be automatically prevented
                      to ensure the platform always has at least one admin.
                    </p>
                  </div>
                </div>
              )}

              <p className="text-sm">
                This action will immediately revoke their permissions. They can be re-assigned this
                role later if needed.
              </p>
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel className="hover:bg-muted">Cancel</AlertDialogCancel>
            <AlertDialogAction
              onClick={confirmRemove}
              className="bg-red-600 hover:bg-red-700 dark:bg-red-600 dark:hover:bg-red-700"
            >
              <Minus className="h-4 w-4 mr-2" />
              Remove Role
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </>
  );
}
