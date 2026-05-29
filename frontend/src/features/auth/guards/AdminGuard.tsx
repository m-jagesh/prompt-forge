import { useAuth } from '@core/contexts/AuthContext';
import { useToast } from '@shared/hooks/use-toast';
import { useEffect } from 'react';
import { Navigate, useLocation } from 'react-router-dom';

interface AdminGuardProps {
  children: React.ReactNode;
}

/**
 * AdminGuard protects admin routes by checking if the user is authenticated
 * and has the "Admin" or "Moderator" role. If not authenticated or lacking required role,
 * redirects with appropriate toast notifications.
 */
export function AdminGuard({ children }: AdminGuardProps) {
  const { user, isLoading } = useAuth();
  const location = useLocation();
  const { toast } = useToast();

  // Check if user has Admin or Moderator role
  const hasAdminAccess = user?.roles?.includes('Admin') || user?.roles?.includes('Moderator');

  // Show toast when user lacks admin access (before any early returns)
  useEffect(() => {
    if (user && !hasAdminAccess) {
      toast({
        title: 'Access Denied',
        description:
          'You do not have permission to access this page. Admin or Moderator role required.',
        variant: 'destructive',
      });
    }
  }, [user, hasAdminAccess, toast]);

  // Show loading spinner while checking authentication
  if (isLoading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary mx-auto"></div>
          <p className="mt-4 text-muted-foreground">Checking permissions...</p>
        </div>
      </div>
    );
  }

  // Not authenticated - redirect to login
  if (!user) {
    return <Navigate to="/auth/login" state={{ from: location }} replace />;
  }

  // Authenticated but lacks admin/moderator role - redirect to home
  if (!hasAdminAccess) {
    return <Navigate to="/" replace />;
  }

  // User is authenticated and has Admin or Moderator role
  return <>{children}</>;
}
