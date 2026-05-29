import { promptsApi } from '@core/api';
import type { PromptListResponse } from '@core/api/types';
import Home from '@features/prompts/pages/Home';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';

// Mock dependencies
vi.mock('@core/api', () => ({
  promptsApi: {
    list: vi.fn(),
  },
}));

vi.mock('@features/prompts/components/PromptListItem', () => ({
  PromptListItem: ({ prompt }: { prompt: any }) => (
    <div data-testid={`prompt-${prompt.id}`}>{prompt.title}</div>
  ),
}));

vi.mock('@features/shared/components/Header', () => ({
  default: () => <div data-testid="header">Header</div>,
}));

vi.mock('@features/shared/components/Footer', () => ({
  default: () => <div data-testid="footer">Footer</div>,
}));

vi.mock('@features/search/components/SearchBar', () => ({
  default: () => <div data-testid="search-bar">Search</div>,
}));

vi.mock('@features/shared/hooks/useSortState', () => ({
  default: () => ['recent', vi.fn()],
}));

vi.mock('@core/contexts/AuthContext', () => ({
  useAuth: () => ({
    isAuthenticated: false,
    user: null,
    hasPermission: () => false,
  }),
}));

// Mock IntersectionObserver
const mockIntersectionObserver = vi.fn((callback) => ({
  observe: () => callback([{ isIntersecting: true }]),
  unobserve: vi.fn(),
  disconnect: vi.fn(),
}));

global.IntersectionObserver = mockIntersectionObserver as any;

const mockPrompts = (count: number, startId = 0) =>
  Array.from({ length: count }, (_, i) => ({
    id: `prompt-${startId + i}`,
    title: `Test Prompt ${startId + i}`,
    promptText: `Test content ${startId + i}`,
    category: 'Test',
    authorName: 'Test Author',
    tags: ['test'],
    upvotes: 10,
    downvotes: 2,
    rating: 4.5,
    submittedAt: new Date().toISOString(),
    viewCount: 100,
    copyCount: 50,
    commentCount: 5,
  }));

const createWrapper = () => {
  const queryClient = new QueryClient({
    defaultOptions: {
      queries: {
        retry: false,
      },
    },
  });

  return ({ children }: { children: React.ReactNode }) => (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>{children}</BrowserRouter>
    </QueryClientProvider>
  );
};

describe('Home - Integration Tests', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    // Mock window.scrollTo
    window.scrollTo = vi.fn();
  });

  it('TEST-008: renders initial 20 prompts', async () => {
    const mockResponse: PromptListResponse = {
      items: mockPrompts(20),
      totalItems: 100,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 5,
    };

    vi.mocked(promptsApi.list).mockResolvedValueOnce(mockResponse);

    render(<Home />, { wrapper: createWrapper() });

    // Wait for prompts to load
    await waitFor(() => {
      expect(screen.queryByText(/loading/i)).not.toBeInTheDocument();
    });

    // Verify 20 prompts rendered
    for (let i = 0; i < 20; i++) {
      expect(screen.getByTestId(`prompt-prompt-${i}`)).toBeInTheDocument();
    }

    // Verify API called correctly
    expect(promptsApi.list).toHaveBeenCalledWith(
      expect.objectContaining({
        skip: 0,
        take: 20,
        sort: 'recent',
      })
    );
  });

  it('TEST-009: loads next page on scroll (intersection)', async () => {
    const mockPage1: PromptListResponse = {
      items: mockPrompts(20, 0),
      totalItems: 100,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 5,
    };

    const mockPage2: PromptListResponse = {
      items: mockPrompts(20, 20),
      totalItems: 100,
      pageNumber: 2,
      pageSize: 20,
      totalPages: 5,
    };

    vi.mocked(promptsApi.list)
      .mockResolvedValueOnce(mockPage1)
      .mockResolvedValueOnce(mockPage2);

    render(<Home />, { wrapper: createWrapper() });

    // Wait for initial prompts
    await waitFor(() => {
      expect(screen.getByTestId('prompt-prompt-0')).toBeInTheDocument();
    });

    // Wait for intersection observer to trigger next page
    await waitFor(() => {
      expect(promptsApi.list).toHaveBeenCalledTimes(2);
    });

    // Verify second page loaded
    await waitFor(() => {
      expect(screen.getByTestId('prompt-prompt-20')).toBeInTheDocument();
      expect(screen.getByTestId('prompt-prompt-39')).toBeInTheDocument();
    });
  });

  it('TEST-010: clicking Load More button loads next page', async () => {
    const mockPage1: PromptListResponse = {
      items: mockPrompts(20, 0),
      totalItems: 100,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 5,
    };

    const mockPage2: PromptListResponse = {
      items: mockPrompts(20, 20),
      totalItems: 100,
      pageNumber: 2,
      pageSize: 20,
      totalPages: 5,
    };

    // Disable auto-trigger by mocking IntersectionObserver to not trigger
    global.IntersectionObserver = vi.fn(() => ({
      observe: vi.fn(),
      unobserve: vi.fn(),
      disconnect: vi.fn(),
    })) as any;

    vi.mocked(promptsApi.list)
      .mockResolvedValueOnce(mockPage1)
      .mockResolvedValueOnce(mockPage2);

    render(<Home />, { wrapper: createWrapper() });

    // Wait for initial load
    await waitFor(() => {
      expect(screen.getByTestId('prompt-prompt-0')).toBeInTheDocument();
    });

    // Find and click Load More button
    const loadMoreButton = screen.getByRole('button', { name: /load more/i });
    fireEvent.click(loadMoreButton);

    // Wait for second page to load
    await waitFor(() => {
      expect(promptsApi.list).toHaveBeenCalledTimes(2);
      expect(screen.getByTestId('prompt-prompt-20')).toBeInTheDocument();
    });
  });

  it('TEST-011: displays end message when no more pages', async () => {
    const mockResponse: PromptListResponse = {
      items: mockPrompts(15), // Less than 20 = last page
      totalItems: 15,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 1,
    };

    vi.mocked(promptsApi.list).mockResolvedValueOnce(mockResponse);

    render(<Home />, { wrapper: createWrapper() });

    // Wait for prompts to load
    await waitFor(() => {
      expect(screen.getByTestId('prompt-prompt-0')).toBeInTheDocument();
    });

    // Verify end message displayed
    await waitFor(() => {
      expect(screen.getByText(/you've reached the end/i)).toBeInTheDocument();
    });

    // Verify Load More button is NOT present
    expect(screen.queryByRole('button', { name: /load more/i })).not.toBeInTheDocument();
  });

  it('TEST-013: displays error message on fetch failure', async () => {
    const mockError = new Error('Network error');
    vi.mocked(promptsApi.list).mockRejectedValueOnce(mockError);

    render(<Home />, { wrapper: createWrapper() });

    // Wait for error to appear
    await waitFor(() => {
      expect(screen.getByText(/failed to load prompts/i)).toBeInTheDocument();
    });

    // Verify retry button exists
    const retryButton = screen.getByRole('button', { name: /retry/i });
    expect(retryButton).toBeInTheDocument();
  });

  it('TEST-014: retry functionality works', async () => {
    const mockError = new Error('Network error');
    const mockResponse: PromptListResponse = {
      items: mockPrompts(20),
      totalItems: 100,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 5,
    };

    // First call fails, second succeeds
    vi.mocked(promptsApi.list)
      .mockRejectedValueOnce(mockError)
      .mockResolvedValueOnce(mockResponse);

    render(<Home />, { wrapper: createWrapper() });

    // Wait for error
    await waitFor(() => {
      expect(screen.getByText(/failed to load prompts/i)).toBeInTheDocument();
    });

    // Click retry
    const retryButton = screen.getByRole('button', { name: /retry/i });
    fireEvent.click(retryButton);

    // Wait for successful load
    await waitFor(() => {
      expect(screen.getByTestId('prompt-prompt-0')).toBeInTheDocument();
    });
  });

  it('TEST-015: disables retry after 3 attempts', async () => {
    const mockError = new Error('Network error');
    vi.mocked(promptsApi.list).mockRejectedValue(mockError);

    render(<Home />, { wrapper: createWrapper() });

    // Wait for first error
    await waitFor(() => {
      expect(screen.getByRole('button', { name: /retry/i })).toBeInTheDocument();
    });

    // Click retry 3 times
    for (let i = 0; i < 3; i++) {
      const retryButton = screen.getByRole('button', { name: /retry/i });
      fireEvent.click(retryButton);
      await waitFor(() => {
        expect(screen.getByText(/failed to load prompts/i)).toBeInTheDocument();
      });
    }

    // After 3 retries, button should be disabled
    const retryButton = screen.getByRole('button', { name: /retry/i });
    expect(retryButton).toBeDisabled();
  });

  it('TEST-016: shows loading spinner during fetch', async () => {
    const mockResponse: PromptListResponse = {
      items: mockPrompts(20),
      totalItems: 100,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 5,
    };

    vi.mocked(promptsApi.list).mockImplementation(
      () =>
        new Promise((resolve) => {
          setTimeout(() => resolve(mockResponse), 100);
        })
    );

    render(<Home />, { wrapper: createWrapper() });

    // Should show loading state initially
    expect(screen.getByText(/loading/i)).toBeInTheDocument();

    // Wait for data to load
    await waitFor(() => {
      expect(screen.getByTestId('prompt-prompt-0')).toBeInTheDocument();
    });

    // Loading should disappear
    expect(screen.queryByText(/loading/i)).not.toBeInTheDocument();
  });
});
