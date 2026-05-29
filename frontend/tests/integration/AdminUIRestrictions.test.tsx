import { AuthProvider } from '@core/contexts/AuthContext';
import Home from '@features/prompts/pages/Home';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';

// Mock the API
vi.mock('@core/api/client', () => ({
  apiClient: {
    get: vi.fn().mockResolvedValue({ data: { items: [], totalCount: 0 } }),
  },
}));

// Mock the auth context with different user types
const createMockAuthContext = (user: any = null, isAuthenticated = false) => ({
  user,
  accessToken: isAuthenticated ? 'mock-token' : null,
  isAuthenticated,
  isLoading: false,
  login: vi.fn(),
  logout: vi.fn(),
  refreshAuth: vi.fn(),
});

// Mock AuthContext module
vi.mock('@core/contexts/AuthContext', async () => {
  const actual = await vi.importActual('@core/contexts/AuthContext');
  return {
    ...actual,
    useAuth: vi.fn(),
  };
});

const TestWrapper = ({ children }: { children: React.ReactNode }) => {
  const queryClient = new QueryClient({
    defaultOptions: {
      queries: {
        retry: false,
      },
    },
  });

  return (
    <BrowserRouter>
      <QueryClientProvider client={queryClient}>
        <AuthProvider>{children}</AuthProvider>
      </QueryClientProvider>
    </BrowserRouter>
  );
};

describe('Admin UI Restrictions - Content Creation Controls', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  // ========== T016: Admin user sees no submit button ==========
  it('T016: AdminUserSeesNoSubmitButton - Admin role sees no submit button UI', async () => {
    // Arrange: Mock authenticated admin user
    const { useAuth } = await import('@core/contexts/AuthContext');
    vi.mocked(useAuth).mockReturnValue(
      createMockAuthContext(
        {
          id: 'admin-123',
          email: 'admin@test.com',
          displayName: 'Admin User',
          roles: ['Admin'],
        },
        true
      )
    );

    // Act: Render Home page
    render(
      <TestWrapper>
        <Home />
      </TestWrapper>
    );

    // Assert: No Submit button should be present
    const submitButtons = screen.queryAllByRole('button', { name: /^submit$/i });
    expect(submitButtons.length).toBe(0);

    // Verify NO restricted button is present (removed per user request)
    const restrictedButton = screen.queryByRole('button', {
      name: /content creation restricted|restricted/i,
    });
    expect(restrictedButton).not.toBeInTheDocument();
  });

  // ========== T016 (variant): Moderator user sees no submit button ==========
  it('T016 (Moderator variant): ModeratorUserSeesNoSubmitButton - Moderator role sees no submit button UI', async () => {
    // Arrange: Mock authenticated moderator user
    const { useAuth } = await import('@core/contexts/AuthContext');
    vi.mocked(useAuth).mockReturnValue(
      createMockAuthContext(
        {
          id: 'mod-123',
          email: 'moderator@test.com',
          displayName: 'Moderator User',
          roles: ['Moderator'],
        },
        true
      )
    );

    // Act: Render Home page
    render(
      <TestWrapper>
        <Home />
      </TestWrapper>
    );

    // Assert: No Submit button should be present
    const submitButtons = screen.queryAllByRole('button', { name: /^submit$/i });
    expect(submitButtons.length).toBe(0);

    // Verify NO restricted button is present (removed per user request)
    const restrictedButton = screen.queryByRole('button', {
      name: /content creation restricted|restricted/i,
    });
    expect(restrictedButton).not.toBeInTheDocument();
  });

  // ========== T017: Anonymous user sees submit button ==========
  it('T017: AnonymousUserSeesSubmitButton - Unauthenticated user sees active submit button', async () => {
    // Arrange: Mock anonymous (unauthenticated) user
    const { useAuth } = await import('@core/contexts/AuthContext');
    vi.mocked(useAuth).mockReturnValue(createMockAuthContext(null, false));

    // Act: Render Home page
    render(
      <TestWrapper>
        <Home />
      </TestWrapper>
    );

    // Assert: Active Submit button should be present
    const submitButton = screen.getByRole('button', { name: /submit/i });
    expect(submitButton).toBeInTheDocument();
    expect(submitButton).not.toBeDisabled();

    // Verify NO restricted button is present
    const restrictedButton = screen.queryByRole('button', { name: /restricted/i });
    expect(restrictedButton).not.toBeInTheDocument();
  });

  // ========== T017 (variant): Regular user sees submit button ==========
  it('T017 (User variant): RegularUserSeesSubmitButton - User role sees active submit button', async () => {
    // Arrange: Mock authenticated user with User role
    const { useAuth } = await import('@core/contexts/AuthContext');
    vi.mocked(useAuth).mockReturnValue(
      createMockAuthContext(
        {
          id: 'user-123',
          email: 'user@test.com',
          displayName: 'Regular User',
          roles: ['User'],
        },
        true
      )
    );

    // Act: Render Home page
    render(
      <TestWrapper>
        <Home />
      </TestWrapper>
    );

    // Assert: Active Submit button should be present
    const submitButton = screen.getByRole('button', { name: /submit/i });
    expect(submitButton).toBeInTheDocument();
    expect(submitButton).not.toBeDisabled();

    // Verify NO restricted button is present
    const restrictedButton = screen.queryByRole('button', { name: /restricted/i });
    expect(restrictedButton).not.toBeInTheDocument();
  });

  // ========== Edge Case: User with null roles array ==========
  it('Edge Case: NullRoles - User with null roles sees submit button', async () => {
    // Arrange: Mock user with null roles (defensive programming test)
    const { useAuth } = await import('@core/contexts/AuthContext');
    vi.mocked(useAuth).mockReturnValue(
      createMockAuthContext(
        {
          id: 'nullroles-123',
          email: 'nullroles@test.com',
          displayName: 'Null Roles User',
          roles: null as any, // Force null to test defensive code
        },
        true
      )
    );

    // Act: Render Home page
    render(
      <TestWrapper>
        <Home />
      </TestWrapper>
    );

    // Assert: Should see submit button (null roles treated as no restrictions)
    const submitButton = screen.getByRole('button', { name: /submit/i });
    expect(submitButton).toBeInTheDocument();
    expect(submitButton).not.toBeDisabled();
  });

  // ========== Edge Case: Multi-role user (Admin + User) sees restricted button ==========
  it('Edge Case: MultiRoleUser_AdminPrecedence - Admin role takes precedence over User role', async () => {
    // Arrange: Mock user with both Admin and User roles
    const { useAuth } = await import('@core/contexts/AuthContext');
    vi.mocked(useAuth).mockReturnValue(
      createMockAuthContext(
        {
          id: 'multi-123',
          email: 'multi@test.com',
          displayName: 'Multi-Role User',
          roles: ['Admin', 'User'],
        },
        true
      )
    );

    // Act: Render Home page
    render(
      <TestWrapper>
        <Home />
      </TestWrapper>
    );

    // Assert: No Submit button should be present (Admin takes precedence)
    const submitButtons = screen.queryAllByRole('button', { name: /^submit$/i });
    expect(submitButtons.length).toBe(0);

    // Verify NO restricted button is present (removed per user request)
    const restrictedButton = screen.queryByRole('button', {
      name: /content creation restricted|restricted/i,
    });
    expect(restrictedButton).not.toBeInTheDocument();
  });
});
