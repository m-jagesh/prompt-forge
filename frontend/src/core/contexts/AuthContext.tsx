import { UserInfo } from '@core/api/auth';
import {
  clearAuthData,
  getAccessToken,
  initializeAuthState,
  setAuthData,
} from '@core/storage/authStorage';
import { clearSession } from '@core/storage/session';
import { logger } from '@core/utils/logger';
import { useQueryClient } from '@tanstack/react-query';
import { ReactNode, createContext, useContext, useEffect, useState } from 'react';

interface AuthContextType {
  user: UserInfo | null;
  accessToken: string | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  loginWithAuth0: () => void;
  logout: () => Promise<void>;
  handleCallback: (code: string, state: string) => Promise<void>;
  refreshAuth: () => Promise<boolean>;
  /** CS-41237: Set auth data directly (for admin local login) */
  setAuth: (data: { accessToken: string; expiresAt: string; user: UserInfo }) => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

// Auth0 Configuration - Replace with your Auth0 tenant details
const AUTH0_DOMAIN = import.meta.env.VITE_AUTH0_DOMAIN || 'your-tenant.auth0.com';
const AUTH0_CLIENT_ID = import.meta.env.VITE_AUTH0_CLIENT_ID || 'your-client-id';
const AUTH0_AUDIENCE = import.meta.env.VITE_AUTH0_AUDIENCE || 'https://api.promptvault.local';
const REDIRECT_URI = `${window.location.origin}/callback`;
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000';

// PKCE Helper Functions
function generateRandomString(length: number): string {
  const charset = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-._~';
  const randomValues = new Uint8Array(length);
  crypto.getRandomValues(randomValues);
  return Array.from(randomValues)
    .map((v) => charset[v % charset.length])
    .join('');
}

async function sha256(plain: string): Promise<ArrayBuffer> {
  const encoder = new TextEncoder();
  const data = encoder.encode(plain);
  return crypto.subtle.digest('SHA-256', data);
}

function base64urlencode(buffer: ArrayBuffer): string {
  const bytes = new Uint8Array(buffer);
  let str = '';
  bytes.forEach((byte) => {
    str += String.fromCharCode(byte);
  });
  return btoa(str).replace(/\+/g, '-').replace(/\//g, '_').replace(/=/g, '');
}

async function generateCodeChallenge(codeVerifier: string): Promise<string> {
  const hashed = await sha256(codeVerifier);
  return base64urlencode(hashed);
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<UserInfo | null>(null);
  const [accessToken, setAccessToken] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const queryClient = useQueryClient();

  // Load auth state from storage on mount
  useEffect(() => {
    const initAuth = () => {
      const { user: storedUser, isExpired } = initializeAuthState();

      if (storedUser && !isExpired) {
        const token = getAccessToken();
        if (token) {
          setAccessToken(token);
          setUser(storedUser);
          logger.log('[Auth] Restored authentication state from storage');
        } else {
          logger.warn('[Auth] User found but token missing, clearing auth state');
          clearAuthData();
        }
      } else if (isExpired) {
        logger.warn('[Auth] Token expired, clearing auth state');
        clearAuthData();
      }

      setIsLoading(false);
    };

    initAuth();
  }, []);

  const loginWithAuth0 = async () => {
    try {
      // Generate PKCE code verifier and challenge
      const codeVerifier = generateRandomString(128);
      const codeChallenge = await generateCodeChallenge(codeVerifier);
      const state = generateRandomString(32);

      // Store code verifier and state in sessionStorage for callback
      sessionStorage.setItem('pkce_code_verifier', codeVerifier);
      sessionStorage.setItem('auth0_state', state);

      // Construct Auth0 authorization URL with PKCE
      const params = new URLSearchParams({
        response_type: 'code',
        client_id: AUTH0_CLIENT_ID,
        redirect_uri: REDIRECT_URI,
        scope: 'openid profile email',
        state: state,
        code_challenge: codeChallenge,
        code_challenge_method: 'S256',
      });

      // Only add audience if it's configured and not the placeholder
      if (AUTH0_AUDIENCE && AUTH0_AUDIENCE !== 'https://api.promptvault.local') {
        params.append('audience', AUTH0_AUDIENCE);
      }

      const authUrl = `https://${AUTH0_DOMAIN}/authorize?${params.toString()}`;

      logger.log('[Auth] Redirecting to Auth0 for authentication');

      // Redirect to Auth0 login page
      window.location.href = authUrl;
    } catch (error) {
      logger.error('[Auth] Failed to initiate Auth0 login', error);
      throw error;
    }
  };

  const handleCallback = async (code: string, state: string) => {
    try {
      // Verify state to prevent CSRF attacks
      const storedState = sessionStorage.getItem('auth0_state');
      if (state !== storedState) {
        throw new Error('Invalid state parameter - possible CSRF attack');
      }

      // Get code verifier
      const codeVerifier = sessionStorage.getItem('pkce_code_verifier');
      if (!codeVerifier) {
        throw new Error('Code verifier not found in session');
      }

      // Exchange authorization code for tokens via backend
      const response = await fetch(`${API_BASE_URL}/api/v2/auth/callback`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        credentials: 'include', // Include cookies for refresh token
        body: JSON.stringify({
          code,
          codeVerifier,
          redirectUri: REDIRECT_URI, // Must match the redirect_uri used in authorization request
        }),
      });

      if (!response.ok) {
        const error = await response.json();
        throw new Error(error.detail || 'Token exchange failed');
      }

      const data = await response.json();

      // Store authentication data
      setAuthData({
        accessToken: data.accessToken,
        expiresAt: data.expiresAt,
        user: data.user,
      });

      setAccessToken(data.accessToken);
      setUser(data.user);

      // Clean up PKCE session data
      sessionStorage.removeItem('pkce_code_verifier');
      sessionStorage.removeItem('auth0_state');

      logger.log('[Auth] OIDC login successful', { userId: data.user.id });
    } catch (error) {
      logger.error('[Auth] Callback handling failed', error);
      clearAuthData();
      throw error;
    }
  };

  const refreshAuth = async (): Promise<boolean> => {
    try {
      logger.log('[Auth] Refreshing access token...');

      // Call backend refresh endpoint (uses HttpOnly cookie)
      const response = await fetch(`${API_BASE_URL}/api/v2/auth/refresh`, {
        method: 'POST',
        credentials: 'include', // Include refresh token cookie
      });

      if (!response.ok) {
        logger.error('[Auth] Token refresh failed:', response.status);
        return false;
      }

      const data = await response.json();

      // Update authentication data
      setAuthData({
        accessToken: data.accessToken,
        expiresAt: data.expiresAt,
        user: data.user,
      });

      setAccessToken(data.accessToken);
      setUser(data.user);

      logger.log('[Auth] Token refreshed successfully');
      return true;
    } catch (error) {
      logger.error('[Auth] Token refresh error:', error);
      return false;
    }
  };

  /**
   * CS-41237: Set auth data directly (for admin local login)
   * Updates both storage and React state
   */
  const setAuth = (data: { accessToken: string; expiresAt: string; user: UserInfo }) => {
    // Store in localStorage/memory
    setAuthData({
      accessToken: data.accessToken,
      expiresAt: data.expiresAt,
      user: data.user,
    });

    // Update React state
    setAccessToken(data.accessToken);
    setUser(data.user);

    logger.log('[Auth] Auth data set directly', { userId: data.user.id });
  };

  const logout = async () => {
    try {
      // Call backend logout to revoke refresh token
      await fetch(`${API_BASE_URL}/api/v2/auth/logout`, {
        method: 'POST',
        credentials: 'include',
        headers: {
          Authorization: `Bearer ${accessToken}`,
        },
      });

      logger.log('[Auth] Logout successful');
    } catch (error) {
      logger.error('[Auth] Logout error:', error);
    } finally {
      // Clear state regardless of API call success
      clearAuthData();
      setAccessToken(null);
      setUser(null);

      // Clear session ID
      clearSession();
      logger.log('[Auth] Cleared session ID');

      // Clear all React Query caches
      queryClient.clear();
      logger.log('[Auth] Cleared all query caches');

      // Redirect to Auth0 logout to clear Auth0 session
      const logoutUrl = `https://${AUTH0_DOMAIN}/v2/logout?client_id=${AUTH0_CLIENT_ID}&returnTo=${encodeURIComponent(window.location.origin)}`;
      window.location.href = logoutUrl;
    }
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        accessToken,
        isAuthenticated: !!user && !!accessToken,
        isLoading,
        loginWithAuth0,
        logout,
        handleCallback,
        refreshAuth,
        setAuth,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
