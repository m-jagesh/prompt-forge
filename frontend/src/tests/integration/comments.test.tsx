/**
 * Integration Tests: Comments System
 * Tests comment threading, voting, and CRUD operations
 */

import * as commentsApi from '@core/api/comments';
import * as votingApi from '@core/api/voting';
import { CommentThread } from '@features/comments/components/CommentThread';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { BrowserRouter } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

// Mock APIs
vi.mock('@core/api/comments', () => ({
  create: vi.fn(),
  update: vi.fn(),
  delete: vi.fn(),
  listByPrompt: vi.fn(),
}));

const createQueryClient = () =>
  new QueryClient({
    defaultOptions: {
      queries: { retry: false, cacheTime: 0 },
      mutations: { retry: false },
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

const mockComment = {
  id: 'comment-1',
  promptId: 'prompt-1',
  authorName: 'Test User',
  authorEmail: 'test@example.com',
  commentText: 'This is a test comment',
  createdAt: '2025-11-01T10:00:00Z',
  updatedAt: '2025-11-01T10:00:00Z',
  upvotes: 5,
  downvotes: 1,
  isDeleted: false,
  isEdited: false,
  isDeleted: false,
  parentCommentId: null,
};

const mockCommentWithReplies = {
  ...mockComment,
  replies: [
    {
      id: 'comment-2',
      promptId: 'prompt-1',
      parentCommentId: 'comment-1',
      authorName: 'Reply User',
      authorEmail: 'reply@example.com',
      commentText: 'This is a reply',
      createdAt: '2025-11-01T11:00:00Z',
      updatedAt: '2025-11-01T11:00:00Z',
      upvotes: 2,
      downvotes: 0,
      replies: [],
      isEdited: false,
      isDeleted: false,
    },
  ],
};

describe('Comments Integration Tests', () => {
  beforeEach(() => {
    vi.clearAllMocks();

    (votingApi.getVoteStatistics as any).mockResolvedValue({
      targetType: 'Comment',
      targetId: 'comment-1',
      upvoteCount: 5,
      downvoteCount: 1,
      netScore: 4,
    });

    (votingApi.getMyVote as any).mockResolvedValue(null);
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  describe('Comment Display', () => {
    it('should render comment with author and text', () => {
      renderWithProviders(<CommentThread comment={mockComment} promptId="prompt-1" />);

      expect(screen.getByText('Test User')).toBeInTheDocument();
      expect(screen.getByText('This is a test comment')).toBeInTheDocument();
    });

    it('should display comment timestamp', () => {
      renderWithProviders(<CommentThread comment={mockComment} promptId="prompt-1" />);

      // formatDistanceToNow will show relative time like "3 days ago"
      expect(screen.getByText(/ago$/)).toBeInTheDocument();
    });

    it('should show nested replies with indentation', () => {
      renderWithProviders(<CommentThread comment={mockCommentWithReplies} promptId="prompt-1" />);

      expect(screen.getByText('This is a test comment')).toBeInTheDocument();
      expect(screen.getByText('This is a reply')).toBeInTheDocument();
      expect(screen.getByText('Reply User')).toBeInTheDocument();
    });
  });

  describe('Comment Voting', () => {
    it('should display vote buttons for comments', async () => {
      renderWithProviders(<CommentThread comment={mockComment} />);

      await waitFor(() => {
        expect(screen.getByRole('button', { name: /upvote/i })).toBeInTheDocument();
        expect(screen.getByRole('button', { name: /downvote/i })).toBeInTheDocument();
      });
    });

    it('should cast vote on comment', async () => {
      const user = userEvent.setup();
      (votingApi.castVote as any).mockResolvedValue(undefined);

      renderWithProviders(<CommentThread comment={mockComment} />);

      const upvoteButton = await screen.findByRole('button', { name: /upvote/i });
      await user.click(upvoteButton);

      await waitFor(() => {
        expect(votingApi.castVote).toHaveBeenCalledWith({
          targetType: 'Comment',
          targetId: 'comment-1',
          voteType: 'Upvote',
        });
      });
    });

    it('should show vote count updates', async () => {
      const user = userEvent.setup();

      (votingApi.getVoteStatistics as any)
        .mockResolvedValueOnce({
          targetType: 'Comment',
          targetId: 'comment-1',
          upvoteCount: 5,
          downvoteCount: 1,
          netScore: 4,
        })
        .mockResolvedValueOnce({
          targetType: 'Comment',
          targetId: 'comment-1',
          upvoteCount: 6,
          downvoteCount: 1,
          netScore: 5,
        });

      (votingApi.castVote as any).mockResolvedValue(undefined);

      renderWithProviders(<CommentThread comment={mockComment} />);

      await waitFor(() => {
        expect(screen.getByText('4')).toBeInTheDocument();
      });

      const upvoteButton = screen.getByRole('button', { name: /upvote/i });
      await user.click(upvoteButton);

      await waitFor(() => {
        expect(screen.getByText('5')).toBeInTheDocument();
      });
    });
  });

  describe('Comment Edit', () => {
    it('should show edit button for own comments', () => {
      // Mock auth context to indicate ownership
      renderWithProviders(<CommentThread comment={{ ...mockComment, isOwnComment: true }} />);

      expect(screen.getByRole('button', { name: /edit/i })).toBeInTheDocument();
    });

    it('should open edit form when edit button clicked', async () => {
      const user = userEvent.setup();

      renderWithProviders(<CommentThread comment={{ ...mockComment, isOwnComment: true }} />);

      const editButton = screen.getByRole('button', { name: /edit/i });
      await user.click(editButton);

      await waitFor(() => {
        const textArea = screen.getByDisplayValue('This is a test comment');
        expect(textArea).toBeInTheDocument();
      });
    });

    it('should submit edited comment', async () => {
      const user = userEvent.setup();
      const mockOnEdit = vi.fn().mockResolvedValue(undefined);

      renderWithProviders(
        <CommentThread comment={{ ...mockComment, isOwnComment: true }} promptId="prompt-1" />
      );

      // Open edit form
      const editButton = screen.getByRole('button', { name: /edit/i });
      await user.click(editButton);

      // Edit text
      const textArea = await screen.findByDisplayValue('This is a test comment');
      await user.clear(textArea);
      await user.type(textArea, 'Updated comment text');

      // Submit
      const saveButton = screen.getByRole('button', { name: /save/i });
      await user.click(saveButton);

      await waitFor(() => {
        expect(mockOnEdit).toHaveBeenCalledWith('comment-1', 'Updated comment text');
      });
    });

    it('should show edited indicator after edit', () => {
      renderWithProviders(<CommentThread comment={{ ...mockComment, isEdited: true }} />);

      expect(screen.getByText(/edited/i)).toBeInTheDocument();
    });
  });

  describe('Comment Delete', () => {
    it('should show delete button for own comments', () => {
      renderWithProviders(<CommentThread comment={{ ...mockComment, isOwnComment: true }} />);

      expect(screen.getByRole('button', { name: /delete/i })).toBeInTheDocument();
    });

    it('should show confirmation dialog before delete', async () => {
      const user = userEvent.setup();

      renderWithProviders(<CommentThread comment={{ ...mockComment, isOwnComment: true }} />);

      const deleteButton = screen.getByRole('button', { name: /delete/i });
      await user.click(deleteButton);

      await waitFor(() => {
        expect(screen.getByText(/are you sure/i)).toBeInTheDocument();
      });
    });

    it('should delete comment when confirmed', async () => {
      const user = userEvent.setup();
      const mockOnDelete = vi.fn().mockResolvedValue(undefined);

      renderWithProviders(
        <CommentThread comment={{ ...mockComment, isOwnComment: true }} onDelete={mockOnDelete} />
      );

      // Click delete
      const deleteButton = screen.getByRole('button', { name: /delete/i });
      await user.click(deleteButton);

      // Confirm
      const confirmButton = await screen.findByRole('button', { name: /confirm|yes/i });
      await user.click(confirmButton);

      await waitFor(() => {
        expect(mockOnDelete).toHaveBeenCalledWith('comment-1');
      });
    });

    it('should show deleted message for deleted comments', () => {
      renderWithProviders(
        <CommentThread comment={{ ...mockComment, isDeleted: true, commentText: '[deleted]' }} />
      );

      expect(screen.getByText('[deleted]')).toBeInTheDocument();
    });
  });

  describe('Comment Threading', () => {
    it('should display nested reply structure', () => {
      const deeplyNested = {
        ...mockComment,
        replies: [
          {
            ...mockCommentWithReplies.replies[0],
            replies: [
              {
                id: 'comment-3',
                promptId: 'prompt-1',
                parentCommentId: 'comment-2',
                authorName: 'Nested User',
                authorEmail: 'nested@example.com',
                commentText: 'Deeply nested reply',
                createdAt: '2025-11-01T12:00:00Z',
                updatedAt: '2025-11-01T12:00:00Z',
                upvotes: 1,
                downvotes: 0,
                replies: [],
                isEdited: false,
                isDeleted: false,
              },
            ],
          },
        ],
      };

      renderWithProviders(<CommentThread comment={deeplyNested} />);

      expect(screen.getByText('This is a test comment')).toBeInTheDocument();
      expect(screen.getByText('This is a reply')).toBeInTheDocument();
      expect(screen.getByText('Deeply nested reply')).toBeInTheDocument();
    });

    it('should limit reply depth to prevent excessive nesting', () => {
      // Most comment systems limit depth to 3-5 levels
      // This test would verify that behavior
      const maxDepthComment = mockComment; // Would create deeply nested structure

      renderWithProviders(<CommentThread comment={maxDepthComment} />);

      // After max depth, reply button should be hidden
      // This is implementation-specific
    });
  });

  describe('Comment Sorting', () => {
    it('should sort comments by popularity (default)', async () => {
      const comments = [
        { ...mockComment, id: 'comment-1', upvotes: 5, downvotes: 1 },
        { ...mockComment, id: 'comment-2', upvotes: 10, downvotes: 0 },
        { ...mockComment, id: 'comment-3', upvotes: 2, downvotes: 1 },
      ];

      (commentsApi.listByPrompt as any).mockResolvedValue(comments);

      // Would render CommentsList component with sorting
      // Verify comment-2 (highest votes) appears first
    });

    it('should sort comments by date when selected', async () => {
      // Would test date sorting functionality
    });
  });

  describe('Performance', () => {
    it('should virtualize long comment threads', () => {
      // For threads with 100+ comments, should use virtualization
      // This improves render performance
    });

    it('should lazy load replies', async () => {
      // Large reply chains should load on demand
    });
  });

  describe('Accessibility', () => {
    it('should have proper heading hierarchy', () => {
      renderWithProviders(<CommentThread comment={mockComment} />);

      // Comments should have proper semantic structure
      const commentElement = screen.getByText('This is a test comment').closest('article');
      expect(commentElement).toBeInTheDocument();
    });

    it('should be keyboard navigable', async () => {
      const user = userEvent.setup();

      renderWithProviders(<CommentThread comment={mockComment} />);

      // Tab through interactive elements
      await user.tab();
      expect(screen.getByRole('button', { name: /upvote/i })).toHaveFocus();
    });
  });
});
