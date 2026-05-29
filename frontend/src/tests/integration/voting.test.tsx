/**
 * Integration Tests: Voting System
 * Tests voting functionality across prompts and comments with v2 API
 */

import * as votingApi from '@core/api/voting';
import { PromptCard } from '@features/prompts/components/PromptCard';
import { VoteButtons } from '@features/shared/components/VoteButtons';
import type { PromptWithComments } from '@shared/types';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { BrowserRouter } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

// Mock the voting API
vi.mock('@core/api/voting', () => ({
  castVote: vi.fn(),
  removeVote: vi.fn(),
  getVoteStatistics: vi.fn(),
  getMyVote: vi.fn(),
}));

// Test utilities
const createQueryClient = () =>
  new QueryClient({
    defaultOptions: {
      queries: {
        retry: false,
        cacheTime: 0,
      },
      mutations: {
        retry: false,
      },
    },
  });

const renderWithProviders = (ui: React.ReactElement) => {
  const queryClient = createQueryClient();
  return render(
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>{ui}</BrowserRouter>
    </QueryClientProvider>
  );
};

// Mock data
const mockPrompt: PromptWithComments = {
  id: 'prompt-1',
  title: 'Test Prompt',
  description: 'Test Description',
  promptText: 'Test prompt text',
  promptType: 'Code Generation',
  targetModels: ['GPT-4'],
  languages: ['English'],
  useCaseTags: ['Testing'],
  upvotes: 10,
  downvotes: 2,
  commentCount: 5,
  viewCount: 100,
  copyCount: 20,
  averageRating: 4.5,
  ratingCount: 10,
  createdAt: '2025-11-01T10:00:00Z',
  updatedAt: '2025-11-01T10:00:00Z',
};

describe('Voting Integration Tests', () => {
  beforeEach(() => {
    vi.clearAllMocks();

    // Default mock responses
    (votingApi.getVoteStatistics as any).mockResolvedValue({
      targetType: 'Prompt',
      targetId: 'prompt-1',
      upvoteCount: 10,
      downvoteCount: 2,
      netScore: 8,
    });

    (votingApi.getMyVote as any).mockResolvedValue(null);
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  describe('VoteButtons Component', () => {
    it('should render vote buttons with correct vote counts', async () => {
      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        expect(screen.getByText('8')).toBeInTheDocument(); // Net score
      });

      expect(screen.getByRole('button', { name: /upvote/i })).toBeInTheDocument();
      expect(screen.getByRole('button', { name: /downvote/i })).toBeInTheDocument();
    });

    it('should cast upvote when upvote button clicked', async () => {
      const user = userEvent.setup();
      (votingApi.castVote as any).mockResolvedValue(undefined);

      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        expect(screen.getByText('8')).toBeInTheDocument();
      });

      const upvoteButton = screen.getByRole('button', { name: /upvote/i });
      await user.click(upvoteButton);

      await waitFor(() => {
        expect(votingApi.castVote).toHaveBeenCalledWith({
          targetType: 'Prompt',
          targetId: 'prompt-1',
          voteType: 'Upvote',
        });
      });
    });

    it('should cast downvote when downvote button clicked', async () => {
      const user = userEvent.setup();
      (votingApi.castVote as any).mockResolvedValue(undefined);

      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        expect(screen.getByText('8')).toBeInTheDocument();
      });

      const downvoteButton = screen.getByRole('button', { name: /downvote/i });
      await user.click(downvoteButton);

      await waitFor(() => {
        expect(votingApi.castVote).toHaveBeenCalledWith({
          targetType: 'Prompt',
          targetId: 'prompt-1',
          voteType: 'Downvote',
        });
      });
    });

    it('should remove vote when same button clicked twice', async () => {
      const user = userEvent.setup();

      // First click casts vote
      (votingApi.getMyVote as any).mockResolvedValueOnce(null);
      (votingApi.castVote as any).mockResolvedValueOnce(undefined);

      // After first click, user has upvoted
      (votingApi.getMyVote as any).mockResolvedValue({
        voteType: 'Upvote',
        targetType: 'Prompt',
        targetId: 'prompt-1',
        votedAt: '2025-11-05T10:00:00Z',
      });

      // Second click removes vote
      (votingApi.removeVote as any).mockResolvedValue(undefined);

      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        expect(screen.getByText('8')).toBeInTheDocument();
      });

      const upvoteButton = screen.getByRole('button', { name: /upvote/i });

      // First click - cast vote
      await user.click(upvoteButton);

      await waitFor(() => {
        expect(votingApi.castVote).toHaveBeenCalled();
      });

      // Second click - remove vote
      await user.click(upvoteButton);

      await waitFor(() => {
        expect(votingApi.removeVote).toHaveBeenCalledWith('Prompt', 'prompt-1');
      });
    });

    it('should show loading state during vote operation', async () => {
      const user = userEvent.setup();

      // Delay the API response
      (votingApi.castVote as any).mockImplementation(
        () => new Promise((resolve) => setTimeout(resolve, 100))
      );

      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        expect(screen.getByText('8')).toBeInTheDocument();
      });

      const upvoteButton = screen.getByRole('button', { name: /upvote/i });
      await user.click(upvoteButton);

      // Check for loading spinner (Loader2 component)
      await waitFor(() => {
        const spinner = upvoteButton.querySelector('.animate-spin');
        expect(spinner).toBeInTheDocument();
      });
    });

    it('should highlight active vote button', async () => {
      (votingApi.getMyVote as any).mockResolvedValue({
        voteType: 'Upvote',
        targetType: 'Prompt',
        targetId: 'prompt-1',
        votedAt: '2025-11-05T10:00:00Z',
      });

      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        const upvoteButton = screen.getByRole('button', { name: /remove upvote/i });
        expect(upvoteButton).toHaveClass('bg-green-500');
      });
    });
  });

  describe('PromptCard Voting Integration', () => {
    it('should render PromptCard with VoteButtons', async () => {
      renderWithProviders(<PromptCard prompt={mockPrompt} />);

      await waitFor(() => {
        expect(screen.getByText('Test Prompt')).toBeInTheDocument();
        expect(screen.getByText('8')).toBeInTheDocument(); // Net score
      });
    });

    it('should not navigate to detail page when voting', async () => {
      const user = userEvent.setup();
      (votingApi.castVote as any).mockResolvedValue(undefined);

      renderWithProviders(<PromptCard prompt={mockPrompt} />);

      await waitFor(() => {
        expect(screen.getByText('Test Prompt')).toBeInTheDocument();
      });

      const upvoteButton = screen.getByRole('button', { name: /upvote/i });
      await user.click(upvoteButton);

      // Should not navigate (Link should not be triggered)
      expect(window.location.pathname).not.toBe('/prompt/prompt-1');
    });
  });

  describe('Cross-Component Vote Synchronization', () => {
    it('should update vote statistics across components', async () => {
      const user = userEvent.setup();
      const queryClient = createQueryClient();

      // Mock updated statistics after vote
      (votingApi.getVoteStatistics as any)
        .mockResolvedValueOnce({
          targetType: 'Prompt',
          targetId: 'prompt-1',
          upvoteCount: 10,
          downvoteCount: 2,
          netScore: 8,
        })
        .mockResolvedValueOnce({
          targetType: 'Prompt',
          targetId: 'prompt-1',
          upvoteCount: 11,
          downvoteCount: 2,
          netScore: 9,
        });

      (votingApi.castVote as any).mockResolvedValue(undefined);

      const { rerender } = render(
        <QueryClientProvider client={queryClient}>
          <BrowserRouter>
            <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
          </BrowserRouter>
        </QueryClientProvider>
      );

      await waitFor(() => {
        expect(screen.getByText('8')).toBeInTheDocument();
      });

      const upvoteButton = screen.getByRole('button', { name: /upvote/i });
      await user.click(upvoteButton);

      await waitFor(() => {
        expect(screen.getByText('9')).toBeInTheDocument();
      });
    });
  });

  describe('Error Handling', () => {
    it('should show error toast on vote failure', async () => {
      const user = userEvent.setup();
      const consoleErrorSpy = vi.spyOn(console, 'error').mockImplementation(() => {});

      (votingApi.castVote as any).mockRejectedValue(new Error('Failed to cast vote'));

      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        expect(screen.getByText('8')).toBeInTheDocument();
      });

      const upvoteButton = screen.getByRole('button', { name: /upvote/i });
      await user.click(upvoteButton);

      // Error should be logged
      await waitFor(() => {
        expect(consoleErrorSpy).toHaveBeenCalled();
      });

      consoleErrorSpy.mockRestore();
    });

    it('should handle network errors gracefully', async () => {
      const user = userEvent.setup();

      (votingApi.castVote as any).mockRejectedValue(new Error('Network error'));

      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        expect(screen.getByText('8')).toBeInTheDocument();
      });

      const upvoteButton = screen.getByRole('button', { name: /upvote/i });
      await user.click(upvoteButton);

      // Component should still be interactive after error
      await waitFor(() => {
        expect(upvoteButton).not.toBeDisabled();
      });
    });
  });

  describe('Accessibility', () => {
    it('should have proper ARIA labels', async () => {
      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        expect(screen.getByRole('button', { name: /upvote/i })).toHaveAttribute('aria-label');
        expect(screen.getByRole('button', { name: /downvote/i })).toHaveAttribute('aria-label');
      });
    });

    it('should indicate active vote with aria-pressed', async () => {
      (votingApi.getMyVote as any).mockResolvedValue({
        voteType: 'Upvote',
        targetType: 'Prompt',
        targetId: 'prompt-1',
        votedAt: '2025-11-05T10:00:00Z',
      });

      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        const upvoteButton = screen.getByRole('button', { name: /remove upvote/i });
        expect(upvoteButton).toHaveAttribute('aria-pressed', 'true');
      });
    });

    it('should be keyboard accessible', async () => {
      const user = userEvent.setup();
      (votingApi.castVote as any).mockResolvedValue(undefined);

      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        expect(screen.getByText('8')).toBeInTheDocument();
      });

      // Tab to upvote button
      await user.tab();

      // Press Enter to vote
      await user.keyboard('{Enter}');

      await waitFor(() => {
        expect(votingApi.castVote).toHaveBeenCalled();
      });
    });
  });

  describe('Performance', () => {
    it('should debounce rapid clicks', async () => {
      const user = userEvent.setup({ delay: null }); // No delay for rapid clicks
      (votingApi.castVote as any).mockResolvedValue(undefined);

      renderWithProviders(
        <VoteButtons targetType="Prompt" targetId="prompt-1" variant="default" showNetScore />
      );

      await waitFor(() => {
        expect(screen.getByText('8')).toBeInTheDocument();
      });

      const upvoteButton = screen.getByRole('button', { name: /upvote/i });

      // Rapid clicks
      await user.click(upvoteButton);
      await user.click(upvoteButton);
      await user.click(upvoteButton);

      // Should only call API once due to debouncing
      await waitFor(() => {
        expect(votingApi.castVote).toHaveBeenCalledTimes(1);
      });
    });
  });
});
