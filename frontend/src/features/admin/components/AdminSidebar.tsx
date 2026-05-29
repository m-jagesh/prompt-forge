import { useAuth } from '@core/contexts/AuthContext';
import {
  BarChart3,
  Crown,
  FileEdit,
  FileText,
  Flag,
  Home,
  LogOut,
  Mail,
  Settings,
  Shield,
  TrendingUp,
  Users,
} from '@shared/icons';
import { cn } from '@shared/lib/utils';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Link, useLocation } from 'react-router-dom';

// Prefetch functions for lazy-loaded admin pages
const prefetchAdminPage = (path: string) => {
  // Mapping of routes to their lazy imports
  const prefetchMap: Record<string, () => Promise<any>> = {
    '/admin': () => import('@features/admin/pages/AdminDashboard'),
    '/admin/analytics': () => import('@features/admin/pages/AnalyticsPage'),
    '/admin/moderation': () => import('@features/admin/pages/ModerationQueue'),
    '/admin/prompts': () => import('@features/admin/pages/AdminPromptsPage'),
    '/admin/moderation/analytics': () => import('@features/admin/pages/ModerationAnalyticsPage'),
    '/admin/users': () => import('@features/admin/pages/UserManagement'),
    '/admin/moderators': () => import('@features/admin/pages/ModeratorsManagement'),
    '/admin/insights/engagement': () => import('@features/admin/pages/AdminEngagementPage'),
    '/admin/insights/power-users': () => import('@features/admin/pages/AdminPowerUsersPage'),
    // Disabled features:
    // '/admin/insights/cohorts': () => import('@features/admin/pages/AdminCohortsPage'),
    // '/admin/insights/funnels': () => import('@features/admin/pages/AdminJourneyFunnelsPage'),
    // '/admin/insights/paths': () => import('@features/admin/pages/AdminUserPathsPage'),
    '/admin/security': () => import('@features/admin/pages/AdminSecurityPage'),
    '/admin/emails': () => import('@features/admin/pages/EmailMonitoringPage'),
    '/admin/configuration': () => import('@features/admin/pages/ConfigurationPage'),
    '/admin/settings': () => import('@features/admin/pages/AdminSettingsPage'),
    '/admin/audit': () => import('@features/admin/pages/AdminAuditEventsPage'),
  };

  const prefetchFn = prefetchMap[path];
  if (prefetchFn) {
    prefetchFn().catch(() => {
      // Silently fail - prefetch is optional
    });
  }
};

interface NavItem {
  title: string;
  href: string;
  icon: React.ComponentType<{ className?: string }>;
  roles?: string[]; // Optional role requirement
  description?: string;
  badge?: string;
}

interface NavSection {
  title: string;
  items: NavItem[];
}

const navSections: NavSection[] = [
  {
    title: 'Overview',
    items: [
      {
        title: 'Dashboard',
        href: '/admin',
        icon: Home,
        roles: ['Admin', 'Moderator'],
        description: 'Overview & statistics',
      },
      {
        title: 'Analytics',
        href: '/admin/analytics',
        icon: TrendingUp,
        roles: ['Admin', 'Moderator'],
        description: 'Advanced insights',
      },
    ],
  },
  {
    title: 'Content Moderation',
    items: [
      {
        title: 'Moderation Queue',
        href: '/admin/moderation',
        icon: Flag,
        roles: ['Admin', 'Moderator'],
        description: 'Review flagged content',
      },
      {
        title: 'Prompts',
        href: '/admin/prompts',
        icon: FileEdit,
        roles: ['Admin', 'Moderator'],
        description: 'Manage all prompts',
      },
      {
        title: 'Analytics',
        href: '/admin/moderation/analytics',
        icon: BarChart3,
        roles: ['Admin', 'Moderator'],
        description: 'Moderation insights',
      },
    ],
  },
  {
    title: 'User Management',
    items: [
      {
        title: 'Users',
        href: '/admin/users',
        icon: Users,
        roles: ['Admin'],
        description: 'Manage all users',
      },
      {
        title: 'Moderators',
        href: '/admin/moderators',
        icon: Shield,
        roles: ['Admin'],
        description: 'Manage moderators',
      },
    ],
  },
  {
    title: 'Insights',
    items: [
      {
        title: 'User Engagement',
        href: '/admin/insights/engagement',
        icon: TrendingUp,
        roles: ['Admin'],
        description: 'Activity & scores',
      },
      {
        title: 'Power Users',
        href: '/admin/insights/power-users',
        icon: Crown,
        roles: ['Admin'],
        description: 'Top contributors',
      },
    ],
  },
  {
    title: 'System',
    items: [
      {
        title: 'Security',
        href: '/admin/security',
        icon: Shield,
        roles: ['Admin'],
        description: 'IP blocks & alerts',
      },
      {
        title: 'Email Monitoring',
        href: '/admin/emails',
        icon: Mail,
        roles: ['Admin'],
        description: 'Email queue & logs',
      },
      {
        title: 'Configuration',
        href: '/admin/configuration',
        icon: Settings,
        roles: ['Admin'],
        description: 'Metadata config',
      },
      {
        title: 'Settings',
        href: '/admin/settings',
        icon: Settings,
        roles: ['Admin'],
        description: 'Site configuration',
      },
      {
        title: 'Audit Log',
        href: '/admin/audit',
        icon: FileText,
        roles: ['Admin'],
        description: 'System events',
      },
    ],
  },
];

/**
 * AdminSidebar provides navigation for admin pages.
 * Updated with improved UI/UX, grouped sections, and better visual hierarchy
 */
export function AdminSidebar() {
  const location = useLocation();
  const { user, logout } = useAuth();

  const handleLogout = async () => {
    await logout();
    window.location.href = '/';
  };

  // Get user's first role for badge display
  const primaryRole = user?.roles?.[0] || 'User';
  const roleColor =
    primaryRole === 'Admin'
      ? 'bg-red-500/10 text-red-700 border-red-200 dark:bg-red-900/20 dark:text-red-400 dark:border-red-800'
      : primaryRole === 'Moderator'
        ? 'bg-blue-500/10 text-blue-700 border-blue-200 dark:bg-blue-900/20 dark:text-blue-400 dark:border-blue-800'
        : 'bg-gray-500/10 text-gray-700 border-gray-200 dark:bg-gray-900/20 dark:text-gray-400 dark:border-gray-800';

  return (
    <aside className="w-72 bg-card border-r border-border/50 flex flex-col">
      {/* Header */}
      <div className="p-6 border-b border-border/50">
        <Link to="/" className="flex items-center gap-3 group">
          <div className="h-10 w-10 rounded-lg bg-primary/10 flex items-center justify-center group-hover:bg-primary/20 transition-colors">
            <Shield className="h-6 w-6 text-primary" />
          </div>
          <div>
            <span className="font-bold text-lg block">Admin Panel</span>
            <span className="text-xs text-muted-foreground">Management Console</span>
          </div>
        </Link>

        {/* {user && (
          <div className="mt-4 p-3 bg-muted/30 rounded-lg border border-border/50">
            <div className="flex items-center gap-3">
              <div className="h-9 w-9 rounded-full bg-primary/10 flex items-center justify-center text-sm font-semibold text-primary flex-shrink-0">
                {(user.displayName || user.email || 'U').charAt(0).toUpperCase()}
              </div>
              <div className="flex-1 min-w-0">
                <p className="font-medium text-sm truncate">{user.displayName || user.email}</p>
                <Badge variant="outline" className={`mt-1 text-xs ${roleColor}`}>
                  {primaryRole}
                </Badge>
              </div>
            </div>
          </div>
        )} */}
      </div>

      {/* Navigation */}
      <nav className="flex-1 p-4 space-y-6 overflow-y-auto">
        {navSections.map((section) => {
          // Filter items based on user roles
          const visibleItems = section.items.filter((item) => {
            const hasRequiredRole =
              !item.roles || item.roles.some((role) => user?.roles?.includes(role));
            return hasRequiredRole;
          });

          // Don't render section if no visible items
          if (visibleItems.length === 0) return null;

          return (
            <div key={section.title} className="space-y-2">
              <h3 className="text-xs font-semibold text-muted-foreground uppercase tracking-wider px-3">
                {section.title}
              </h3>
              <div className="space-y-1">
                {visibleItems.map((item) => {
                  const Icon = item.icon;
                  const isActive = location.pathname === item.href;

                  return (
                    <Link
                      key={item.href}
                      to={item.href}
                      onMouseEnter={() => prefetchAdminPage(item.href)}
                      onFocus={() => prefetchAdminPage(item.href)}
                      className={cn(
                        'group flex items-start gap-3 px-3 py-2.5 rounded-lg transition-all duration-200',
                        'hover:bg-muted/50',
                        isActive && 'bg-primary/10 text-primary hover:bg-primary/15'
                      )}
                    >
                      <div
                        className={cn(
                          'h-9 w-9 rounded-lg flex items-center justify-center flex-shrink-0 transition-colors',
                          isActive
                            ? 'bg-primary/20 text-primary'
                            : 'bg-muted/50 text-muted-foreground group-hover:bg-muted group-hover:text-foreground'
                        )}
                      >
                        <Icon className="h-4 w-4" />
                      </div>
                      <div className="flex-1 min-w-0 pt-0.5">
                        <div
                          className={cn(
                            'font-medium text-sm',
                            isActive ? 'text-primary' : 'text-foreground'
                          )}
                        >
                          {item.title}
                        </div>
                        {item.description && (
                          <div className="text-xs text-muted-foreground mt-0.5 line-clamp-1">
                            {item.description}
                          </div>
                        )}
                      </div>
                      {item.badge && (
                        <Badge variant="secondary" className="mt-1 text-xs">
                          {item.badge}
                        </Badge>
                      )}
                    </Link>
                  );
                })}
              </div>
            </div>
          );
        })}
      </nav>

      {/* Footer */}
      <div className="p-4 border-t border-border/50">
        <Button
          variant="outline"
          className="w-full justify-start gap-3 hover:bg-destructive/10 hover:text-destructive hover:border-destructive/30 transition-colors"
          onClick={handleLogout}
        >
          <div className="h-8 w-8 rounded-lg bg-muted/50 flex items-center justify-center">
            <LogOut className="h-4 w-4" />
          </div>
          <span className="font-medium">Sign Out</span>
        </Button>
      </div>
    </aside>
  );
}
