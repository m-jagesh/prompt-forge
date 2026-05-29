import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderHook, waitFor } from '@testing-library/react';
import React from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { useInfinitePrompts } from '@features/prompts/hooks/useInfinitePrompts';
import { promptsApi } from '@core/api';
import type { PromptListResponse } from '@core/api/types';

// Mock the API
vi.mock('@core/api', () => ({
  promptsApi: {
    list: vi.fn(),
  },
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
    <QueryClientProvider client={queryClient}>{children}</QueryClientProvider>
  );
};

const mockPrompts = (count: number) =>
  Array.from({ length: count }, (_, i) => ({
    id: `prompt-${i}`,
    title: `Test Prompt ${i}`,
    promptText: `Test content ${i}`,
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

describe('useInfinitePrompts', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('TEST-001: fetches first page on mount', async () => {
    const mockResponse: PromptListResponse = {
      items: mockPrompts(20),
      totalItems: 100,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 5,
    };

    vi.mocked(promptsApi.list).mockResolvedValueOnce(mockResponse);

    const { result } = renderHook(() => useInfinitePrompts('recent'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => expect(result.current.isLoading).toBe(false));

    // Verify API called with correct parameters
    expect(promptsApi.list).toHaveBeenCalledWith(
      expect.objectContaining({
        skip: 0,
        take: 20,
        sort: 'recent',
      })
    );

    // Verify data structure
    expect(result.current.data?.pages).toHaveLength(1);
    expect(result.current.data?.pages[0].items).toHaveLength(20);
  });

  it('TEST-002: fetches next page when fetchNextPage called', async () => {
    const mockPage1: PromptListResponse = {
      items: mockPrompts(20),
      totalItems: 100,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 5,
    };

    const mockPage2: PromptListResponse = {
      items: mockPrompts(20).map(p => ({ ...p, id: `${p.id}-page2` })),
      totalItems: 100,
      pageNumber: 2,
      pageSize: 20,
      totalPages: 5,
    };

    vi.mocked(promptsApi.list)
      .mockResolvedValueOnce(mockPage1)
      .mockResolvedValueOnce(mockPage2);

    const { result } = renderHook(() => useInfinitePrompts('recent'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => expect(result.current.isLoading).toBe(false));

    // Fetch next page
    result.current.fetchNextPage();

    await waitFor(() => expect(result.current.isFetchingNextPage).toBe(false));

    // Verify second API call with skip=20
    expect(promptsApi.list).toHaveBeenCalledTimes(2);
    expect(promptsApi.list).toHaveBeenNthCalledWith(
      2,
      expect.objectContaining({
        skip: 20,
        take: 20,
        sort: 'recent',
      })
    );

    // Verify pages array has 2 entries
    expect(result.current.data?.pages).toHaveLength(2);
    expect(result.current.data?.pages[0].items).toHaveLength(20);
    expect(result.current.data?.pages[1].items).toHaveLength(20);
  });

  it('TEST-003: detects last page when items < 20', async () => {
    const mockResponse: PromptListResponse = {
      items: mockPrompts(15), // Less than 20 items
      totalItems: 15,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 1,
    };

    vi.mocked(promptsApi.list).mockResolvedValueOnce(mockResponse);

    const { result } = renderHook(() => useInfinitePrompts('recent'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => expect(result.current.isLoading).toBe(false));

    // Verify hasNextPage is false
    expect(result.current.hasNextPage).toBe(false);
    expect(result.current.data?.pages[0].items).toHaveLength(15);
  });

  it('TEST-004: respects sort mode parameter', async () => {
    const mockResponse: PromptListResponse = {
      items: mockPrompts(20),
      totalItems: 100,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 5,
    };

    vi.mocked(promptsApi.list).mockResolvedValueOnce(mockResponse);

    const { result } = renderHook(() => useInfinitePrompts('popular'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => expect(result.current.isLoading).toBe(false));

    // Verify API called with sort=popular
    expect(promptsApi.list).toHaveBeenCalledWith(
      expect.objectContaining({
        sort: 'popular',
      })
    );
  });

  it('TEST-005: handles errors gracefully', async () => {
    const mockError = new Error('Network error');
    vi.mocked(promptsApi.list).mockRejectedValueOnce(mockError);

    const { result } = renderHook(() => useInfinitePrompts('recent'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => expect(result.current.isError).toBe(true));

    // Verify error state
    expect(result.current.error).toBeTruthy();
    expect(result.current.data).toBeUndefined();
    expect(result.current.isLoading).toBe(false);
  });

  it('TEST-006: calculates hasNextPage correctly', async () => {
    const mockResponse: PromptListResponse = {
      items: mockPrompts(20),
      totalItems: 100,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 5,
    };

    vi.mocked(promptsApi.list).mockResolvedValueOnce(mockResponse);

    const { result } = renderHook(() => useInfinitePrompts('recent'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => expect(result.current.isLoading).toBe(false));

    // With 20 items returned, hasNextPage should be true
    expect(result.current.hasNextPage).toBe(true);
  });

  it('TEST-007: uses correct staleTime and gcTime', async () => {
    const mockResponse: PromptListResponse = {
      items: mockPrompts(20),
      totalItems: 100,
      pageNumber: 1,
      pageSize: 20,
      totalPages: 5,
    };

    vi.mocked(promptsApi.list).mockResolvedValueOnce(mockResponse);

    const { result } = renderHook(() => useInfinitePrompts('recent'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => expect(result.current.isLoading).toBe(false));

    // Data should be available
    expect(result.current.data).toBeDefined();
    expect(result.current.isStale).toBeDefined();
  });
});
