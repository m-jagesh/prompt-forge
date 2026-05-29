import { useJourneyTracking } from '@/hooks/useJourneyTracking';
import { AuthProvider } from '@core/contexts/AuthContext';
import { useTokenRefresh } from '@features/auth/hooks/useTokenRefresh';
import { ErrorBoundary } from '@shared/components/ErrorBoundary';
import { Toaster as Sonner } from '@shared/ui/sonner';
import { Toaster } from '@shared/ui/toaster';
import { TooltipProvider } from '@shared/ui/tooltip';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import React, { lazy, Suspense } from 'react';
import { createBrowserRouter, Outlet, RouterProvider } from 'react-router-dom';

// Lazy load ALL pages for optimal code-splitting (PERF-012)
const Home = lazy(() => import('@features/prompts/pages/Home'));
const SearchResults = lazy(() => import('@features/prompts/pages/SearchResults'));
const PromptDetail = lazy(() => import('@features/prompts/pages/PromptDetail'));
const PromptViewer = lazy(() => import('@features/prompts/pages/PromptViewer'));
const SubmitPrompt = lazy(() => import('@features/prompts/pages/SubmitPrompt'));
const NotFound = lazy(() => import('@shared/components/NotFound'));
const CallbackPage = lazy(() => import('@/pages/CallbackPage'));
const UserProfilePage = lazy(() =>
  import('@features/profile/pages/UserProfilePage').then((m) => ({ default: m.UserProfilePage }))
);
const PublicUserProfilePage = lazy(() =>
  import('@features/users/pages/PublicUserProfilePage').then((m) => ({
    default: m.PublicUserProfilePage,
  }))
);
const FollowersPage = lazy(() =>
  import('@features/users/pages/FollowersPage').then((m) => ({ default: m.FollowersPage }))
);
const FollowingPage = lazy(() =>
  import('@features/users/pages/FollowingPage').then((m) => ({ default: m.FollowingPage }))
);
const UserSettingsPage = lazy(() =>
  import('@features/users/pages/UserSettingsPage').then((m) => ({ default: m.UserSettingsPage }))
);
const BookmarksPage = lazy(() => import('@features/bookmarks/pages/BookmarksPage'));
const MyPromptsPage = lazy(() => import('@features/prompts/pages/MyPromptsPage'));
const AdminAuditEventsPage = lazy(() => import('@features/admin/pages/AdminAuditEventsPage'));
const MetricsDashboard = lazy(() => import('@features/metrics/components/MetricsDashboard'));
const EditPrompt = lazy(() => import('@features/prompts/pages/EditPrompt'));
const ProtectedRoute = lazy(() =>
  import('@features/auth/guards/ProtectedRoute').then((m) => ({ default: m.ProtectedRoute }))
);
const AdminGuard = lazy(() =>
  import('@features/auth/guards/AdminGuard').then((m) => ({ default: m.AdminGuard }))
);
const AdminLayout = lazy(() =>
  import('@features/admin/components/AdminLayout').then((m) => ({ default: m.AdminLayout }))
);
const AdminDashboard = lazy(() =>
  import('@features/admin/pages/AdminDashboard').then((m) => ({ default: m.AdminDashboard }))
);
const AnalyticsPage = lazy(() =>
  import('@features/admin/pages/AnalyticsPage').then((m) => ({ default: m.AnalyticsPage }))
);
const UserManagement = lazy(() =>
  import('@features/admin/pages/UserManagement').then((m) => ({ default: m.UserManagement }))
);
const ModerationQueue = lazy(() => import('@features/admin/pages/ModerationQueue'));
const ModerationAnalyticsPage = lazy(() =>
  import('@features/admin/pages/ModerationAnalyticsPage').then((m) => ({
    default: m.ModerationAnalyticsPage,
  }))
);
const ModeratorsManagement = lazy(() =>
  import('@features/admin/pages/ModeratorsManagement').then((m) => ({
    default: m.ModeratorsManagement,
  }))
);
const AdminPromptsPage = lazy(() =>
  import('@features/admin/pages/AdminPromptsPage').then((m) => ({ default: m.AdminPromptsPage }))
);
const AdminSettingsPage = lazy(() =>
  import('@features/admin/pages/AdminSettingsPage').then((m) => ({ default: m.AdminSettingsPage }))
);
const ConfigurationPage = lazy(() =>
  import('@features/admin/pages/ConfigurationPage').then((m) => ({ default: m.ConfigurationPage }))
);
const AdminSecurityPage = lazy(() => import('@features/admin/pages/AdminSecurityPage'));
const AdminEngagementPage = lazy(() => import('@features/admin/pages/AdminEngagementPage'));
// Disabled features:
// const AdminCohortsPage = lazy(() => import('@features/admin/pages/AdminCohortsPage'));
const AdminPowerUsersPage = lazy(() => import('@features/admin/pages/AdminPowerUsersPage'));
// const AdminJourneyFunnelsPage = lazy(() => import('@features/admin/pages/AdminJourneyFunnelsPage'));
// const AdminUserPathsPage = lazy(() => import('@features/admin/pages/AdminUserPathsPage'));
const EmailMonitoringPage = lazy(() =>
  import('@features/admin/pages/EmailMonitoringPage').then((m) => ({
    default: m.EmailMonitoringPage,
  }))
);
// CS-41237: Admin local login page (no auth guard)
const AdminLoginPage = lazy(() =>
  import('@features/admin/pages/AdminLoginPage').then((m) => ({ default: m.AdminLoginPage }))
);
const LeaderboardPage = lazy(() => import('@features/prompts/pages/LeaderboardPage'));
const ReputationLeaderboardPage = lazy(() =>
  import('@features/users/pages/LeaderboardPage').then((m) => ({ default: m.LeaderboardPage }))
);
const ActivityFeedPage = lazy(() =>
  import('@features/activityFeed/pages/ActivityFeedPage').then((m) => ({
    default: m.ActivityFeedPage,
  }))
);

// Minimal loading component with delay to avoid flash
const MinimalLoadingFallback = () => {
  const [show, setShow] = React.useState(false);

  React.useEffect(() => {
    // Only show loading after 200ms to avoid flash for fast loads
    const timer = setTimeout(() => setShow(true), 200);
    return () => clearTimeout(timer);
  }, []);

  if (!show) return null;

  return (
    <div className="min-h-screen flex items-center justify-center">
      <div className="w-8 h-8 border-4 border-primary/30 border-t-primary rounded-full animate-spin" />
    </div>
  );
};

// Wrapper component for lazy-loaded routes
const LazyRoute = ({ children }: { children: React.ReactNode }) => (
  <Suspense fallback={<MinimalLoadingFallback />}>{children}</Suspense>
);

// Configure TanStack Query with optimized caching strategies
const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      // Cache duration before data is considered stale
      staleTime: 5 * 60 * 1000, // 5 minutes
      // Cache lifetime before garbage collection
      gcTime: 10 * 60 * 1000, // 10 minutes (formerly cacheTime)
      // Retry failed requests
      retry: 2,
      // Exponential backoff for retries (1s, 2s, 4s max)
      retryDelay: (attemptIndex) => Math.min(1000 * 2 ** attemptIndex, 4000),
      // Don't refetch on window focus in production to reduce server load
      refetchOnWindowFocus: import.meta.env.DEV,
      // Don't refetch on mount if data is fresh
      refetchOnMount: false,
      // Refetch on reconnect for data consistency
      refetchOnReconnect: true,
    },
    mutations: {
      // Retry mutations once on failure
      retry: 1,
      // Shorter retry delay for mutations
      retryDelay: 1000,
    },
  },
});

// Lazy load AdminModeIndicator
const AdminModeIndicator = lazy(() =>
  import('@shared/components/AdminModeIndicator').then((m) => ({ default: m.AdminModeIndicator }))
);

// FEATURE_027: Lazy load SessionTimeoutWarning
const SessionTimeoutWarning = lazy(() =>
  import('@core/components/SessionTimeoutWarning').then((m) => ({
    default: m.SessionTimeoutWarning,
  }))
);

// Root component that provides auth context and token refresh
function RootLayout() {
  // Enable automatic token refresh (FEATURE_027: Updated to 2 min before expiry)
  useTokenRefresh();

  // Enable automatic journey tracking (v1.5)
  useJourneyTracking();

  // Note: Metadata is fetched on-demand when needed (edit/submit forms) instead of
  // prefetching globally to reduce unnecessary API calls on view-only pages

  return (
    <>
      <Suspense fallback={null}>
        <AdminModeIndicator />
      </Suspense>
      <Suspense fallback={null}>
        <SessionTimeoutWarning />
      </Suspense>
      <Outlet />
    </>
  );
}

// Create router with data router API (required for useBlocker)
// Enable v7_startTransition to fix React 18 Suspense warnings when using browser back button
const router = createBrowserRouter(
  [
    {
      element: <RootLayout />,
      children: [
        {
          path: '/',
          element: (
            <LazyRoute>
              <Home />
            </LazyRoute>
          ),
        },
        {
          path: '/search',
          element: (
            <LazyRoute>
              <SearchResults />
            </LazyRoute>
          ),
        },
        {
          path: '/prompt/:id',
          element: (
            <LazyRoute>
              <PromptDetail />
            </LazyRoute>
          ),
        },
        {
          path: '/prompt/:id/view',
          element: (
            <LazyRoute>
              <PromptViewer />
            </LazyRoute>
          ),
        },
        {
          path: '/prompt/:id/edit',
          element: (
            <ErrorBoundary>
              <LazyRoute>
                <EditPrompt />
              </LazyRoute>
            </ErrorBoundary>
          ),
        },
        {
          path: '/submit',
          element: (
            <LazyRoute>
              <SubmitPrompt />
            </LazyRoute>
          ),
        },

        // Auth callback route (Auth0 OIDC)
        {
          path: '/callback',
          element: (
            <LazyRoute>
              <CallbackPage />
            </LazyRoute>
          ),
        },

        // User profile
        {
          path: '/profile',
          element: (
            <LazyRoute>
              <UserProfilePage />
            </LazyRoute>
          ),
        },

        // Public user profiles (FEATURE_026)
        {
          path: '/users/:username',
          element: (
            <LazyRoute>
              <PublicUserProfilePage />
            </LazyRoute>
          ),
        },
        {
          path: '/users/:userId/followers',
          element: (
            <LazyRoute>
              <FollowersPage />
            </LazyRoute>
          ),
        },
        {
          path: '/users/:userId/following',
          element: (
            <LazyRoute>
              <FollowingPage />
            </LazyRoute>
          ),
        },
        // Settings route disabled
        // {
        //   path: '/settings',
        //   element: (
        //     <LazyRoute>
        //       <UserSettingsPage />
        //     </LazyRoute>
        //   ),
        // },

        // Bookmarks
        {
          path: '/bookmarks',
          element: (
            <LazyRoute>
              <BookmarksPage />
            </LazyRoute>
          ),
        },

        // My Prompts
        {
          path: '/my-prompts',
          element: (
            <LazyRoute>
              <MyPromptsPage />
            </LazyRoute>
          ),
        },

        // Public leaderboard (old prompt leaderboard)
        {
          path: '/leaderboard',
          element: (
            <LazyRoute>
              <LeaderboardPage />
            </LazyRoute>
          ),
        },

        // Reputation leaderboard (FEATURE_026)
        {
          path: '/reputation',
          element: (
            <LazyRoute>
              <ReputationLeaderboardPage />
            </LazyRoute>
          ),
        },

        // Activity feed (FEATURE_026)
        {
          path: '/feed',
          element: (
            <LazyRoute>
              <ActivityFeedPage />
            </LazyRoute>
          ),
        },

        // CS-41237: Admin local login (no auth guard - accessible without login)
        {
          path: '/admin/login',
          element: (
            <LazyRoute>
              <AdminLoginPage />
            </LazyRoute>
          ),
        },

        // Admin routes - wrapped with AdminGuard and AdminLayout
        {
          path: '/admin',
          element: (
            <LazyRoute>
              <AdminGuard>
                <AdminLayout />
              </AdminGuard>
            </LazyRoute>
          ),
          children: [
            { index: true, element: <AdminDashboard /> },
            { path: 'analytics', element: <AnalyticsPage /> },
            { path: 'moderation', element: <ModerationQueue /> },
            { path: 'moderation/analytics', element: <ModerationAnalyticsPage /> },
            { path: 'users', element: <UserManagement /> },
            { path: 'moderators', element: <ModeratorsManagement /> },
            { path: 'prompts', element: <AdminPromptsPage /> },
            { path: 'settings', element: <AdminSettingsPage /> },
            { path: 'configuration', element: <ConfigurationPage /> },
            { path: 'security', element: <AdminSecurityPage /> },
            { path: 'insights/engagement', element: <AdminEngagementPage /> },
            // Disabled features:
            // { path: 'insights/cohorts', element: <AdminCohortsPage /> },
            { path: 'insights/power-users', element: <AdminPowerUsersPage /> },
            // { path: 'insights/funnels', element: <AdminJourneyFunnelsPage /> },
            // { path: 'insights/paths', element: <AdminUserPathsPage /> },
            {
              path: 'audit',
              element: <AdminAuditEventsPage />,
            },
            {
              path: 'metrics',
              element: <MetricsDashboard />,
            },
            {
              path: 'emails',
              element: <EmailMonitoringPage />,
            },
          ],
        },

        // ADD ALL CUSTOM ROUTES ABOVE THE CATCH-ALL "*" ROUTE
        {
          path: '*',
          element: (
            <LazyRoute>
              <NotFound />
            </LazyRoute>
          ),
        },
      ],
    },
  ],
  {
    future: {
      // Enable React.startTransition wrapping for navigation state updates
      // This fixes "component suspended while responding to synchronous input" errors
      // when using browser back/forward buttons with lazy-loaded routes
      v7_startTransition: true,
      // Also enable relative routing and fetch behavior for consistency
      v7_relativeSplatPath: true,
    },
  }
);

// Wrapper to handle navigation transitions properly
function RouterProviderWrapper() {
  return (
    <React.Suspense fallback={<MinimalLoadingFallback />}>
      <RouterProvider router={router} />
    </React.Suspense>
  );
}

const App = () => (
  <ErrorBoundary>
    <QueryClientProvider client={queryClient}>
      <TooltipProvider>
        <Toaster />
        <Sonner />
        <AuthProvider>
          <RouterProviderWrapper />
        </AuthProvider>
      </TooltipProvider>
    </QueryClientProvider>
  </ErrorBoundary>
);

export default App;
