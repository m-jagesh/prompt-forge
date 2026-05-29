import { useAuth } from '@core/contexts/AuthContext';
import { AdminProfilePage } from '@features/admin/pages/AdminProfilePage';
import { Header } from '@shared/components/Header';
import { Navigate } from 'react-router-dom';
import { RegularUserProfilePage } from './RegularUserProfilePage';

/**
 * Main profile page router component
 * Determines whether to show the admin/moderator profile or regular user profile
 * based on user roles
 */
export function UserProfilePage() {
  const { user, isAuthenticated, isLoading: authLoading } = useAuth();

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

  // Check if user is admin or moderator
  const isAdmin = user?.roles?.includes('Admin') ?? false;
  const isModerator = user?.roles?.includes('Moderator') ?? false;
  const isAdminOrModerator = isAdmin || isModerator;

  // Render appropriate profile page based on user role
  return isAdminOrModerator ? <AdminProfilePage /> : <RegularUserProfilePage />;
}
