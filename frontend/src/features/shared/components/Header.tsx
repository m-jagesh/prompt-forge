import { useAuth } from '@core/contexts/AuthContext';
import { UserMenu } from '@features/auth/components/UserMenu';
import { ThemeToggle } from '@shared/components/ThemeToggle';
import { Bookmark, Home, Search, Shield } from '@shared/icons';
import { cn } from '@shared/lib/utils';
import { Button } from '@shared/ui/button';
import { Link, useLocation } from 'react-router-dom';

interface HeaderProps {
  /** Show navigation links */
  showNavigation?: boolean;
  /** Custom className for header container */
  className?: string;
  /** Hide search (for pages that have their own search) */
  hideSearch?: boolean;
}

export function Header({ showNavigation = true, className, hideSearch = false }: HeaderProps) {
  const { isAuthenticated, user } = useAuth();
  const location = useLocation();

  // Only check moderator access for Header's own navigation (not for UserMenu)
  const hasModeratorAccess =
    user?.roles &&
    Array.isArray(user.roles) &&
    user.roles.some((role) =>
      typeof role === 'string' ? ['admin', 'moderator'].includes(role.trim().toLowerCase()) : false
    );

  const isActive = (path: string) => location.pathname === path;

  return (
    <header
      className={cn(
        'border-b border-border bg-card/50 backdrop-blur-sm sticky top-0 z-50',
        className
      )}
    >
      <div className="container mx-auto px-4 py-3">
        <div className="flex items-center justify-between gap-4">
          {/* Logo */}
          <Link to="/" className="flex items-center gap-2 shrink-0">
            <img src="/logo.svg" alt="PromptConnect Logo" className="w-8 h-8" />
            <h1 className="text-xl sm:text-2xl font-bold bg-gradient-to-r from-primary to-accent bg-clip-text text-transparent">
              Prompt Connect
            </h1>
          </Link>

          {/* Navigation Links - Desktop */}
          {showNavigation && isAuthenticated && (
            <nav className="hidden lg:flex items-center gap-1">
              <Link to="/">
                <Button variant={isActive('/') ? 'secondary' : 'ghost'} size="sm" className="gap-2">
                  <Home className="w-4 h-4" />
                  Home
                </Button>
              </Link>

              <Link to="/bookmarks">
                <Button
                  variant={isActive('/bookmarks') ? 'secondary' : 'ghost'}
                  size="sm"
                  className="gap-2"
                >
                  <Bookmark className="w-4 h-4" />
                  Bookmarks
                </Button>
              </Link>
              {hasModeratorAccess && (
                <Link to="/admin">
                  <Button
                    variant={location.pathname.startsWith('/admin') ? 'secondary' : 'ghost'}
                    size="sm"
                    className="gap-2"
                  >
                    <Shield className="w-4 h-4" />
                    Admin
                  </Button>
                </Link>
              )}
            </nav>
          )}

          {/* Right Section */}
          <div className="flex items-center gap-2">
            {/* Search Button */}
            {!hideSearch && (
              <Link to="/search">
                <Button variant="ghost" size="icon" className="hidden sm:inline-flex">
                  <Search className="w-4 h-4" />
                  <span className="sr-only">Search</span>
                </Button>
              </Link>
            )}

            {/* Theme Toggle */}
            <ThemeToggle />

            {/* User Menu */}
            <UserMenu location={location} />
          </div>
        </div>
      </div>
    </header>
  );
}
