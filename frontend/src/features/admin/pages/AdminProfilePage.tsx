import { useAuth } from '@core/contexts/AuthContext';
import { logger } from '@core/utils/logger';
import { ModerationQueueCard } from '@features/admin/components/ModerationQueueCard';
import { RecentModerationActions } from '@features/admin/components/RecentModerationActions';
import { SystemHealthMetrics } from '@features/admin/components/SystemHealthMetrics';
import { Header } from '@shared/components/Header';
import { useToast } from '@shared/hooks/use-toast';
import {
  AlertCircle,
  ChevronDown,
  FileSearch,
  LayoutDashboard,
  Settings,
  ShieldAlert,
  Users,
} from '@shared/icons';
import {
  AdminDashboardStats,
  getAdminDashboardStats,
  getRecentModerationActions,
  ModerationAction,
} from '@shared/lib/api/admin';
import { getProfileStats, ProfileStats } from '@shared/lib/api/profile';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Badge } from '@shared/ui/badge';
import { Skeleton } from '@shared/ui/skeleton';
import { useEffect, useState } from 'react';
import { Link, Navigate, useNavigate } from 'react-router-dom';

export function AdminProfilePage() {
  const { accessToken, user, isAuthenticated, isLoading: authLoading } = useAuth();
  const navigate = useNavigate();
  const { toast } = useToast();
  const [stats, setStats] = useState<ProfileStats | null>(null);
  const [adminStats, setAdminStats] = useState<AdminDashboardStats | null>(null);
  const [recentActions, setRecentActions] = useState<ModerationAction[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isLoadingAdminData, setIsLoadingAdminData] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [showRecentActions, setShowRecentActions] = useState(false);

  useEffect(() => {
    async function loadStats() {
      if (!accessToken) {
        setIsLoading(false);
        return;
      }

      try {
        setIsLoading(true);
        setError(null);
        const data = await getProfileStats(accessToken);
        setStats(data);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load profile statistics');
      } finally {
        setIsLoading(false);
      }
    }

    loadStats();
  }, [accessToken]);

  // Load admin-specific data
  useEffect(() => {
    let isInitialLoad = true;

    async function loadAdminData() {
      if (!accessToken || !user) return;

      const isAdmin = user.roles?.includes('Admin') ?? false;
      const isModerator = user.roles?.includes('Moderator') ?? false;

      if (!isAdmin && !isModerator) return;

      try {
        setIsLoadingAdminData(true);
        const [statsData, actionsData] = await Promise.all([
          getAdminDashboardStats(accessToken),
          getRecentModerationActions(accessToken, 10),
        ]);
        setAdminStats(statsData);
        setRecentActions(actionsData);

        // Show toast notification for auto-refresh (but not on initial load)
        if (!isInitialLoad) {
          toast({
            title: 'Dashboard refreshed',
            description: 'Latest stats and actions loaded',
          });
        }
        isInitialLoad = false;
      } catch (err) {
        logger.error('Failed to load admin data:', err);
        // Don't set error state, just log it - admin data is optional
      } finally {
        setIsLoadingAdminData(false);
      }
    }

    loadAdminData();

    // Auto-refresh admin data every 60 seconds
    const refreshInterval = setInterval(() => {
      loadAdminData();
    }, 60000); // 60 seconds

    return () => clearInterval(refreshInterval);
  }, [accessToken, user, toast]);

  // Keyboard shortcuts for admin quick access (1-4 keys)
  useEffect(() => {
    const isAdmin = user?.roles?.includes('Admin') ?? false;
    const isModerator = user?.roles?.includes('Moderator') ?? false;

    if (!isAdmin && !isModerator) return;

    const handleKeyPress = (e: KeyboardEvent) => {
      // Only trigger if not typing in an input
      if (e.target instanceof HTMLInputElement || e.target instanceof HTMLTextAreaElement) return;

      switch (e.key) {
        case '1':
          navigate('/admin');
          break;
        case '2':
          navigate('/admin/users');
          break;
        case '3':
          navigate('/admin/moderation');
          break;
        case '4':
          navigate('/admin/settings');
          break;
      }
    };

    window.addEventListener('keypress', handleKeyPress);
    return () => window.removeEventListener('keypress', handleKeyPress);
  }, [user, navigate]);

  if (authLoading) {
    return (
      <div className="min-h-screen bg-background">
        <Header />
        <div className="flex items-center justify-center py-20">
          <div className="text-muted-foreground">Loading...</div>
        </div>
      </div>
    );
  }

  if (!isAuthenticated) {
    return <Navigate to="/auth/login" replace />;
  }

  if (isLoading) {
    return (
      <div className="min-h-screen bg-background">
        <Header />
        <div className="container mx-auto px-4 py-12">
          <div className="max-w-4xl mx-auto space-y-8">
            <Skeleton className="h-12 w-64" />
            <div className="space-y-4">
              <Skeleton className="h-20 w-full" />
              <Skeleton className="h-32 w-full" />
              <Skeleton className="h-24 w-full" />
            </div>
          </div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="min-h-screen bg-background">
        <Header />
        <div className="container mx-auto px-4 py-12">
          <Alert variant="destructive">
            <AlertDescription>{error}</AlertDescription>
          </Alert>
        </div>
      </div>
    );
  }

  if (!stats) {
    return null;
  }

  const formatDate = (dateString: string | null) => {
    if (!dateString) return 'Never';
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });
  };

  const isAdmin = user?.roles?.includes('Admin') ?? false;
  const isModerator = user?.roles?.includes('Moderator') ?? false;

  return (
    <div className="min-h-screen bg-background">
      {/* Header */}
      <Header showSubmitButton={false} />

      {/* Hero Section */}
      <section className="py-8 px-4 bg-gradient-to-b from-primary/5 to-transparent border-b border-border/30 animate-in fade-in duration-300">
        <div className="container mx-auto max-w-5xl">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-3">
              <ShieldAlert className="h-8 w-8 text-primary" />
              <div>
                <div className="flex items-center gap-2 flex-wrap">
                  <h1 className="text-3xl md:text-4xl font-bold bg-gradient-to-r from-primary via-purple-500 to-pink-500 bg-clip-text text-transparent">
                    {isAdmin ? 'Admin' : 'Moderator'} Profile
                  </h1>
                  <Badge variant="secondary" className="text-xs">
                    Active
                  </Badge>
                </div>
                <div className="flex items-center gap-2 text-xs text-muted-foreground mt-1 flex-wrap">
                  {adminStats && adminStats.pendingFlags > 0 && (
                    <>
                      <span className="flex items-center gap-1 text-orange-600 dark:text-orange-400 font-medium">
                        <AlertCircle className="h-3 w-3" />
                        {adminStats.pendingFlags} pending{' '}
                        {adminStats.pendingFlags === 1 ? 'flag' : 'flags'}
                      </span>
                      <span>•</span>
                    </>
                  )}
                  {stats.lastLoginAt && <span>Last login: {formatDate(stats.lastLoginAt)}</span>}
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* Admin Content */}
      <section className="py-8 px-4 animate-in fade-in slide-in-from-bottom-4 duration-500">
        <div className="container mx-auto max-w-5xl">
          {/* Quick Access Navigation */}
          <div className="mb-8">
            <div className="flex items-center justify-between mb-4">
              <h2 className="text-xl font-semibold text-foreground">Quick Access</h2>
              <span className="hidden md:block text-xs text-muted-foreground">
                Press 1-4 for shortcuts
              </span>
            </div>
            <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
              <Link to="/admin" className="group relative">
                <div className="flex flex-col items-center gap-2 p-4 md:p-5 min-h-[88px] border border-border rounded-lg hover:bg-accent/50 hover:border-primary/50 transition-all active:scale-95">
                  <span className="absolute top-2 right-2 text-[10px] font-mono bg-muted dark:bg-muted/50 px-1.5 py-0.5 rounded opacity-0 group-hover:opacity-100 transition-opacity">
                    1
                  </span>
                  <LayoutDashboard className="h-7 w-7 md:h-6 md:w-6 text-primary dark:text-primary/90 group-hover:scale-110 transition-transform" />
                  <span className="text-xs font-medium text-center">Dashboard</span>
                </div>
              </Link>
              <Link to="/admin/users" className="group relative">
                <div className="flex flex-col items-center gap-2 p-4 md:p-5 min-h-[88px] border border-border rounded-lg hover:bg-accent/50 hover:border-primary/50 transition-all active:scale-95">
                  <span className="absolute top-2 right-2 text-[10px] font-mono bg-muted dark:bg-muted/50 px-1.5 py-0.5 rounded opacity-0 group-hover:opacity-100 transition-opacity">
                    2
                  </span>
                  <Users className="h-7 w-7 md:h-6 md:w-6 text-primary dark:text-primary/90 group-hover:scale-110 transition-transform" />
                  <span className="text-xs font-medium text-center">Users</span>
                </div>
              </Link>
              <Link to="/admin/moderation" className="group relative">
                <div className="flex flex-col items-center gap-2 p-4 md:p-5 min-h-[88px] border border-border rounded-lg hover:bg-accent/50 hover:border-primary/50 transition-all active:scale-95">
                  <span className="absolute top-2 right-2 text-[10px] font-mono bg-muted dark:bg-muted/50 px-1.5 py-0.5 rounded opacity-0 group-hover:opacity-100 transition-opacity">
                    3
                  </span>
                  <FileSearch className="h-7 w-7 md:h-6 md:w-6 text-primary dark:text-primary/90 group-hover:scale-110 transition-transform" />
                  <span className="text-xs font-medium text-center">Moderation</span>
                </div>
              </Link>
              <Link to="/admin/settings" className="group relative">
                <div className="flex flex-col items-center gap-2 p-4 md:p-5 min-h-[88px] border border-border rounded-lg hover:bg-accent/50 hover:border-primary/50 transition-all active:scale-95">
                  <span className="absolute top-2 right-2 text-[10px] font-mono bg-muted dark:bg-muted/50 px-1.5 py-0.5 rounded opacity-0 group-hover:opacity-100 transition-opacity">
                    4
                  </span>
                  <Settings className="h-7 w-7 md:h-6 md:w-6 text-primary dark:text-primary/90 group-hover:scale-110 transition-transform" />
                  <span className="text-xs font-medium text-center">Settings</span>
                </div>
              </Link>
            </div>
          </div>

          {/* Moderation Queue Summary */}
          <div className="mb-8">
            <ModerationQueueCard
              pendingCount={adminStats?.pendingFlags ?? 0}
              resolvedCount={adminStats?.resolvedFlags ?? 0}
              isLoading={isLoadingAdminData}
            />
          </div>

          {/* System Health Metrics */}
          <div className="mb-8 border-t border-border/30 pt-8">
            <h2 className="text-xl font-semibold mb-4 text-foreground">System Overview</h2>
            <SystemHealthMetrics stats={adminStats} isLoading={isLoadingAdminData} />
          </div>

          {/* Recent Moderation Actions - Collapsible */}
          <div className="mb-8 border-t border-border/30 pt-8">
            <button
              id="recent-actions-toggle"
              onClick={() => setShowRecentActions(!showRecentActions)}
              onKeyDown={(e) => {
                if (e.key === ' ' || e.key === 'Enter') {
                  e.preventDefault();
                  setShowRecentActions(!showRecentActions);
                }
              }}
              className="flex items-center justify-between w-full text-left group mb-4 focus:outline-none focus:ring-2 focus:ring-primary/50 rounded-md p-2 -m-2"
              aria-expanded={showRecentActions}
              aria-controls="recent-actions-content"
            >
              <h2 className="text-xl font-semibold text-foreground group-hover:text-primary transition-colors">
                Recent Actions
                {recentActions.length > 0 && !showRecentActions && (
                  <span className="text-sm font-normal text-muted-foreground ml-2">
                    ({recentActions.length})
                  </span>
                )}
              </h2>
              <ChevronDown
                className={`h-5 w-5 text-muted-foreground transition-transform group-hover:text-primary ${
                  showRecentActions ? 'rotate-180' : ''
                }`}
              />
            </button>
            {showRecentActions && (
              <div
                id="recent-actions-content"
                className="animate-in slide-in-from-top-2 duration-200"
              >
                <RecentModerationActions actions={recentActions} isLoading={isLoadingAdminData} />
              </div>
            )}
            {!showRecentActions && recentActions.length === 0 && !isLoadingAdminData && (
              <p className="text-sm text-muted-foreground">
                No recent moderation actions. Your activity will appear here.
              </p>
            )}
          </div>
        </div>
      </section>
    </div>
  );
}
