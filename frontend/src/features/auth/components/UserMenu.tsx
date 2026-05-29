import { useAuth } from '@core/contexts/AuthContext';
import { Heart, LogIn, LogOut, Shield, User, UserCircle } from '@shared/icons';
import { extractUsername } from '@shared/lib/utils';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@shared/ui/dropdown-menu';
import type { Location } from 'react-router-dom';
import { Link, useNavigate } from 'react-router-dom';

interface UserMenuProps {
  /** React Router location object for returnUrl handling */
  location: Location;
}

/**
 * User account dropdown menu component.
 * Displays user info, navigation links, and logout.
 * Shows admin/moderator badge and admin panel access for privileged users.
 */
export function UserMenu({ location }: UserMenuProps) {
  const { user, isAuthenticated, logout, loginWithAuth0 } = useAuth();
  const navigate = useNavigate();

  const handleLogout = async () => {
    try {
      await logout();
    } catch (error) {
      console.error('Logout failed:', error);
      // Continue to navigate even on error to prevent stuck UI state
    } finally {
      navigate('/');
    }
  };

  const handleLogin = () => {
    loginWithAuth0();
  };

  // Defensive: Normalize roles to handle case sensitivity and whitespace
  const normalizedRoles = Array.isArray(user?.roles)
    ? user.roles.map((role) => (typeof role === 'string' ? role.trim().toLowerCase() : ''))
    : [];

  // Log warning if roles data is malformed (indicates API contract issue)
  if (user && user.roles !== undefined && !Array.isArray(user.roles)) {
    console.warn('User roles is not an array:', user.roles);
  }

  const isAdmin = normalizedRoles.includes('admin');
  const isModerator = normalizedRoles.includes('moderator');
  const hasModeratorAccess = isAdmin || isModerator;

  if (!isAuthenticated || !user) {
    return (
      <Button variant="outline" className="gap-2" onClick={handleLogin}>
        <LogIn className="w-4 h-4" />
        <span className="hidden sm:inline">Login</span>
      </Button>
    );
  }

  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button variant="outline" className="gap-2">
          <User className="w-4 h-4" />
          <span className="hidden sm:inline">
            {extractUsername(user?.displayName?.trim() || user?.email) || 'Account'}
          </span>
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end" className="w-56">
        <DropdownMenuLabel>
          <div className="flex flex-col space-y-1">
            <p className="text-sm font-medium leading-none">
              {extractUsername(user?.displayName?.trim() || user?.email) || 'User'}
            </p>
            <p className="text-xs leading-none text-muted-foreground">{user?.email}</p>
            {(isAdmin || isModerator) && (
              <Badge variant="secondary" className="w-fit mt-1">
                {isAdmin ? 'Admin' : 'Moderator'}
              </Badge>
            )}
          </div>
        </DropdownMenuLabel>
        <DropdownMenuSeparator />
        <DropdownMenuItem asChild>
          <Link to="/profile" className="cursor-pointer">
            <UserCircle className="mr-2 h-4 w-4" />
            <span>Profile</span>
          </Link>
        </DropdownMenuItem>
        {/* Hide My Prompts for Admin/Moderator (they cannot create content) */}
        {!isAdmin && !isModerator && (
          <DropdownMenuItem asChild>
            <Link to="/my-prompts" className="cursor-pointer">
              <Heart className="mr-2 h-4 w-4" />
              <span>My Prompts</span>
            </Link>
          </DropdownMenuItem>
        )}

        {hasModeratorAccess && (
          <>
            <DropdownMenuSeparator />
            <DropdownMenuItem asChild>
              <Link to="/admin" className="cursor-pointer">
                <Shield className="mr-2 h-4 w-4" />
                <span>Admin Panel</span>
              </Link>
            </DropdownMenuItem>
          </>
        )}
        <DropdownMenuSeparator />
        <DropdownMenuItem
          onClick={handleLogout}
          className="cursor-pointer text-destructive focus:text-destructive"
        >
          <LogOut className="mr-2 h-4 w-4" />
          <span>Log out</span>
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
