/**
 * Admin Local Login Page (CS-41237)
 * Provides database-authenticated login for admin users without Auth0.
 *
 * SECURITY NOTES:
 * - This route is intentionally NOT linked from any UI elements
 * - Only admin users with PasswordHash in database can log in
 * - Rate limited to prevent brute force attacks
 */

import { useAuth } from '@core/contexts/AuthContext';
import { logger } from '@core/utils/logger';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { AlertCircle, Loader2, Lock, Mail, Shield } from 'lucide-react';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000';

interface LoginError {
  title: string;
  detail: string;
}

export function AdminLoginPage() {
  const navigate = useNavigate();
  const { setAuth } = useAuth();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<LoginError | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setIsLoading(true);

    try {
      const response = await fetch(`${API_BASE_URL}/api/admin/login`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        credentials: 'include', // Include cookies for refresh token
        body: JSON.stringify({ email, password }),
      });

      if (!response.ok) {
        const errorData = await response.json();

        // Handle specific error codes
        if (response.status === 401) {
          setError({
            title: 'Invalid Credentials',
            detail: errorData.detail || 'Invalid email or password',
          });
        } else if (response.status === 403) {
          setError({
            title: 'Access Denied',
            detail: errorData.detail || 'Admin privileges required',
          });
        } else if (response.status === 429) {
          setError({
            title: 'Too Many Attempts',
            detail: 'Please wait before trying again',
          });
        } else if (response.status === 503) {
          setError({
            title: 'Service Unavailable',
            detail: 'Service temporarily unavailable. Please try again later.',
          });
        } else {
          setError({
            title: 'Login Failed',
            detail: errorData.detail || 'An error occurred. Please try again.',
          });
        }
        return;
      }

      const data = await response.json();

      // Store authentication data and update React state
      setAuth({
        accessToken: data.accessToken,
        expiresAt: data.expiresAt,
        user: data.user,
      });

      logger.log('[AdminLogin] Login successful', { userId: data.user.id });

      // Redirect to admin dashboard
      navigate('/admin', { replace: true });
    } catch (err) {
      logger.error('[AdminLogin] Login error', err);
      setError({
        title: 'Connection Error',
        detail: 'Unable to connect to server. Please check your connection.',
      });
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-br from-slate-900 via-slate-800 to-slate-900 p-4">
      <Card className="w-full max-w-md border-slate-700 bg-slate-800/50 backdrop-blur">
        <CardHeader className="space-y-1 text-center">
          <div className="mx-auto mb-4 flex h-12 w-12 items-center justify-center rounded-full bg-primary/10">
            <Shield className="h-6 w-6 text-primary" />
          </div>
          <CardTitle className="text-2xl font-bold text-white">Admin Login</CardTitle>
          <CardDescription className="text-slate-400">
            Enter your admin credentials to access the system
          </CardDescription>
        </CardHeader>
        <CardContent>
          <form onSubmit={handleSubmit} className="space-y-4">
            {error && (
              <div className="flex items-start gap-3 rounded-lg border border-red-500/30 bg-red-500/10 p-3">
                <AlertCircle className="h-5 w-5 text-red-500 mt-0.5 flex-shrink-0" />
                <div>
                  <p className="font-medium text-red-400">{error.title}</p>
                  <p className="text-sm text-red-300/80">{error.detail}</p>
                </div>
              </div>
            )}

            <div className="space-y-2">
              <Label htmlFor="email" className="text-slate-200">
                Email
              </Label>
              <div className="relative">
                <Mail className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
                <Input
                  id="email"
                  type="email"
                  placeholder="admin@example.com"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  required
                  disabled={isLoading}
                  className="pl-10 bg-slate-900/50 border-slate-600 text-white placeholder:text-slate-500 focus:border-primary"
                  autoComplete="email"
                />
              </div>
            </div>

            <div className="space-y-2">
              <Label htmlFor="password" className="text-slate-200">
                Password
              </Label>
              <div className="relative">
                <Lock className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
                <Input
                  id="password"
                  type="password"
                  placeholder="••••••••"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  required
                  disabled={isLoading}
                  className="pl-10 bg-slate-900/50 border-slate-600 text-white placeholder:text-slate-500 focus:border-primary"
                  autoComplete="current-password"
                />
              </div>
            </div>

            <Button type="submit" className="w-full" disabled={isLoading || !email || !password}>
              {isLoading ? (
                <>
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                  Signing in...
                </>
              ) : (
                'Sign In'
              )}
            </Button>
          </form>

          <p className="mt-6 text-center text-xs text-slate-500">
            This is a secure admin-only login. Unauthorized access is prohibited.
          </p>
        </CardContent>
      </Card>
    </div>
  );
}

export default AdminLoginPage;
