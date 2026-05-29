import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import * as promptsApi from '../../../../src/core/api/prompts';
import { CopyButton } from '../../../../src/features/prompts/components/CopyButton';

/**
 * SPEC-029 Phase 8: CopyButton Component Tests
 * Tests format-aware copy functionality
 */

// Mock the prompts API
vi.mock('../../../../src/core/api/prompts', () => ({
  promptsApi: {
    incrementCopyCount: vi.fn(),
  },
}));

// Mock clipboard API
const mockWriteText = vi.fn();
Object.defineProperty(navigator, 'clipboard', {
  value: {
    writeText: mockWriteText,
  },
  writable: true,
});

const createWrapper = () => {
  const queryClient = new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });

  return ({ children }: { children: React.ReactNode }) => (
    <QueryClientProvider client={queryClient}>{children}</QueryClientProvider>
  );
};

describe('CopyButton', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockWriteText.mockResolvedValue(undefined);
    (promptsApi.promptsApi.incrementCopyCount as any).mockResolvedValue({});
  });

  describe('Plain Text Prompts', () => {
    it('renders simple copy button for plain text format', () => {
      render(
        <CopyButton promptId="test-id" promptText="Test prompt text" contentFormat="PlainText" />,
        { wrapper: createWrapper() }
      );

      const copyButton = screen.getByRole('button', { name: /copy prompt/i });
      expect(copyButton).toBeInTheDocument();
      expect(screen.getByText('Copy')).toBeInTheDocument();
    });

    it('copies plain text when clicked', async () => {
      const user = userEvent.setup();
      const promptText = 'Test prompt text';

      render(<CopyButton promptId="test-id" promptText={promptText} contentFormat="PlainText" />, {
        wrapper: createWrapper(),
      });

      const copyButton = screen.getByRole('button', { name: /copy prompt/i });
      await user.click(copyButton);

      await waitFor(() => {
        expect(mockWriteText).toHaveBeenCalledWith(promptText);
      });
    });

    it('shows checkmark after successful copy', async () => {
      const user = userEvent.setup();

      render(
        <CopyButton promptId="test-id" promptText="Test prompt text" contentFormat="PlainText" />,
        { wrapper: createWrapper() }
      );

      const copyButton = screen.getByRole('button', { name: /copy prompt/i });
      await user.click(copyButton);

      await waitFor(() => {
        expect(screen.getByText('Copied!')).toBeInTheDocument();
      });
    });

    it('increments copy count on server', async () => {
      const user = userEvent.setup();
      const promptId = 'test-id';

      render(
        <CopyButton promptId={promptId} promptText="Test prompt text" contentFormat="PlainText" />,
        { wrapper: createWrapper() }
      );

      const copyButton = screen.getByRole('button', { name: /copy prompt/i });
      await user.click(copyButton);

      await waitFor(() => {
        expect(promptsApi.promptsApi.incrementCopyCount).toHaveBeenCalledWith(promptId);
      });
    });
  });

  describe('Markdown Prompts', () => {
    it('renders dropdown menu for markdown format', () => {
      render(
        <CopyButton
          promptId="test-id"
          promptText="# Heading\n**Bold text**"
          contentFormat="Markdown"
        />,
        { wrapper: createWrapper() }
      );

      const copyButton = screen.getByRole('button', { name: /copy prompt menu/i });
      expect(copyButton).toBeInTheDocument();
    });

    it('shows copy options in dropdown menu', async () => {
      const user = userEvent.setup();

      render(
        <CopyButton
          promptId="test-id"
          promptText="# Heading\n**Bold text**"
          contentFormat="Markdown"
        />,
        { wrapper: createWrapper() }
      );

      const menuButton = screen.getByRole('button', { name: /copy prompt menu/i });
      await user.click(menuButton);

      await waitFor(() => {
        expect(screen.getByText('Copy as Markdown')).toBeInTheDocument();
        expect(screen.getByText('Copy as Plain Text')).toBeInTheDocument();
      });
    });

    it('copies markdown syntax when "Copy as Markdown" selected', async () => {
      const user = userEvent.setup();
      const markdownText = '# Heading\n**Bold text**';

      render(<CopyButton promptId="test-id" promptText={markdownText} contentFormat="Markdown" />, {
        wrapper: createWrapper(),
      });

      const menuButton = screen.getByRole('button', { name: /copy prompt menu/i });
      await user.click(menuButton);

      const copyMarkdownOption = await screen.findByText('Copy as Markdown');
      await user.click(copyMarkdownOption);

      await waitFor(() => {
        expect(mockWriteText).toHaveBeenCalledWith(markdownText);
      });
    });

    it('strips markdown formatting when "Copy as Plain Text" selected', async () => {
      const user = userEvent.setup();
      const markdownText = '# Heading\n**Bold text**';

      render(<CopyButton promptId="test-id" promptText={markdownText} contentFormat="Markdown" />, {
        wrapper: createWrapper(),
      });

      const menuButton = screen.getByRole('button', { name: /copy prompt menu/i });
      await user.click(menuButton);

      const copyPlainOption = await screen.findByText('Copy as Plain Text');
      await user.click(copyPlainOption);

      await waitFor(() => {
        const copiedText = mockWriteText.mock.calls[0][0];
        // Markdown formatting should be stripped
        expect(copiedText).not.toContain('**');
        expect(copiedText).not.toContain('#');
        expect(copiedText).toContain('Bold text');
      });
    });

    it('shows "Copied as Markdown!" after copying markdown', async () => {
      const user = userEvent.setup();

      render(
        <CopyButton
          promptId="test-id"
          promptText="# Heading\n**Bold text**"
          contentFormat="Markdown"
        />,
        { wrapper: createWrapper() }
      );

      const menuButton = screen.getByRole('button', { name: /copy prompt menu/i });
      await user.click(menuButton);

      const copyMarkdownOption = await screen.findByText('Copy as Markdown');
      await user.click(copyMarkdownOption);

      await waitFor(() => {
        expect(screen.getByText('Copied as Markdown!')).toBeInTheDocument();
      });
    });

    it('shows "Copied as Plain Text!" after copying plain text', async () => {
      const user = userEvent.setup();

      render(
        <CopyButton
          promptId="test-id"
          promptText="# Heading\n**Bold text**"
          contentFormat="Markdown"
        />,
        { wrapper: createWrapper() }
      );

      const menuButton = screen.getByRole('button', { name: /copy prompt menu/i });
      await user.click(menuButton);

      const copyPlainOption = await screen.findByText('Copy as Plain Text');
      await user.click(copyPlainOption);

      await waitFor(() => {
        expect(screen.getByText('Copied as Plain Text!')).toBeInTheDocument();
      });
    });
  });

  describe('Copy Count Display', () => {
    it('displays copy count when showCount is true', () => {
      render(
        <CopyButton
          promptId="test-id"
          promptText="Test prompt"
          contentFormat="PlainText"
          copyCount={42}
          showCount={true}
        />,
        { wrapper: createWrapper() }
      );

      expect(screen.getByText('(42)')).toBeInTheDocument();
    });

    it('does not display copy count when showCount is false', () => {
      render(
        <CopyButton
          promptId="test-id"
          promptText="Test prompt"
          contentFormat="PlainText"
          copyCount={42}
          showCount={false}
        />,
        { wrapper: createWrapper() }
      );

      expect(screen.queryByText('(42)')).not.toBeInTheDocument();
    });
  });

  describe('Callback Handling', () => {
    it('calls onCopySuccess after successful copy', async () => {
      const user = userEvent.setup();
      const onCopySuccess = vi.fn();

      render(
        <CopyButton
          promptId="test-id"
          promptText="Test prompt"
          contentFormat="PlainText"
          onCopySuccess={onCopySuccess}
        />,
        { wrapper: createWrapper() }
      );

      const copyButton = screen.getByRole('button', { name: /copy prompt/i });
      await user.click(copyButton);

      await waitFor(() => {
        expect(onCopySuccess).toHaveBeenCalled();
      });
    });
  });

  describe('Accessibility', () => {
    it('has proper ARIA label for plain text button', () => {
      render(<CopyButton promptId="test-id" promptText="Test prompt" contentFormat="PlainText" />, {
        wrapper: createWrapper(),
      });

      const copyButton = screen.getByRole('button', { name: /copy prompt to clipboard/i });
      expect(copyButton).toBeInTheDocument();
    });

    it('updates ARIA label after successful copy', async () => {
      const user = userEvent.setup();

      render(<CopyButton promptId="test-id" promptText="Test prompt" contentFormat="PlainText" />, {
        wrapper: createWrapper(),
      });

      const copyButton = screen.getByRole('button', { name: /copy prompt to clipboard/i });
      await user.click(copyButton);

      await waitFor(() => {
        expect(
          screen.getByRole('button', { name: /prompt copied to clipboard/i })
        ).toBeInTheDocument();
      });
    });

    it('has proper ARIA labels for dropdown menu items', async () => {
      const user = userEvent.setup();

      render(<CopyButton promptId="test-id" promptText="# Heading" contentFormat="Markdown" />, {
        wrapper: createWrapper(),
      });

      const menuButton = screen.getByRole('button', { name: /copy prompt menu/i });
      await user.click(menuButton);

      await waitFor(() => {
        expect(screen.getByText('Preserves formatting syntax')).toBeInTheDocument();
        expect(screen.getByText('Strips markdown formatting')).toBeInTheDocument();
      });
    });
  });

  describe('Edge Cases', () => {
    it('handles complex markdown with code blocks', async () => {
      const user = userEvent.setup();
      const complexMarkdown = '# Title\n\n```javascript\nconst x = 1;\n```\n\n**Bold**';

      render(
        <CopyButton promptId="test-id" promptText={complexMarkdown} contentFormat="Markdown" />,
        { wrapper: createWrapper() }
      );

      const menuButton = screen.getByRole('button', { name: /copy prompt menu/i });
      await user.click(menuButton);

      const copyPlainOption = await screen.findByText('Copy as Plain Text');
      await user.click(copyPlainOption);

      await waitFor(() => {
        const copiedText = mockWriteText.mock.calls[0][0];
        expect(copiedText).toContain('const x = 1');
        expect(copiedText).not.toContain('```');
      });
    });

    it('defaults to PlainText format when contentFormat is undefined', () => {
      render(<CopyButton promptId="test-id" promptText="Test prompt" />, {
        wrapper: createWrapper(),
      });

      // Should render simple button, not dropdown
      const copyButton = screen.getByRole('button', { name: /copy prompt/i });
      expect(copyButton).toBeInTheDocument();
    });
  });
});
