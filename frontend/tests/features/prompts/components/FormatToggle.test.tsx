import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { FormatToggle } from '../../../../src/features/prompts/components/FormatToggle';

/**
 * SPEC-029 Phase 6: FormatToggle Component Tests
 * Tests the format selection component for Plain Text and Markdown
 */
describe('FormatToggle', () => {
  it('renders with PlainText selected by default', () => {
    const onChange = vi.fn();
    render(<FormatToggle value="PlainText" onChange={onChange} />);

    const plainTextRadio = screen.getByLabelText(/plain text format/i);
    const markdownRadio = screen.getByLabelText(/markdown format/i);

    expect(plainTextRadio).toBeChecked();
    expect(markdownRadio).not.toBeChecked();
  });

  it('renders with Markdown selected', () => {
    const onChange = vi.fn();
    render(<FormatToggle value="Markdown" onChange={onChange} />);

    const plainTextRadio = screen.getByLabelText(/plain text format/i);
    const markdownRadio = screen.getByLabelText(/markdown format/i);

    expect(plainTextRadio).not.toBeChecked();
    expect(markdownRadio).toBeChecked();
  });

  it('calls onChange when selecting PlainText', async () => {
    const user = userEvent.setup();
    const onChange = vi.fn();
    render(<FormatToggle value="Markdown" onChange={onChange} />);

    const plainTextRadio = screen.getByLabelText(/plain text format/i);
    await user.click(plainTextRadio);

    expect(onChange).toHaveBeenCalledWith('PlainText');
  });

  it('calls onChange when selecting Markdown', async () => {
    const user = userEvent.setup();
    const onChange = vi.fn();
    render(<FormatToggle value="PlainText" onChange={onChange} />);

    const markdownRadio = screen.getByLabelText(/markdown format/i);
    await user.click(markdownRadio);

    expect(onChange).toHaveBeenCalledWith('Markdown');
  });

  it('displays correct helper text for PlainText', () => {
    const onChange = vi.fn();
    render(<FormatToggle value="PlainText" onChange={onChange} />);

    expect(
      screen.getByText(/plain text will display in monospace font without formatting/i)
    ).toBeInTheDocument();
  });

  it('displays correct helper text for Markdown', () => {
    const onChange = vi.fn();
    render(<FormatToggle value="Markdown" onChange={onChange} />);

    expect(
      screen.getByText(/markdown supports bold, italic, code blocks, lists, links, and headings/i)
    ).toBeInTheDocument();
  });

  it('is disabled when disabled prop is true', () => {
    const onChange = vi.fn();
    render(<FormatToggle value="PlainText" onChange={onChange} disabled={true} />);

    const plainTextRadio = screen.getByLabelText(/plain text format/i);
    const markdownRadio = screen.getByLabelText(/markdown format/i);

    expect(plainTextRadio).toBeDisabled();
    expect(markdownRadio).toBeDisabled();
  });

  it('does not call onChange when disabled', async () => {
    const user = userEvent.setup();
    const onChange = vi.fn();
    render(<FormatToggle value="PlainText" onChange={onChange} disabled={true} />);

    const markdownRadio = screen.getByLabelText(/markdown format/i);
    await user.click(markdownRadio);

    expect(onChange).not.toHaveBeenCalled();
  });

  it('has proper ARIA labels for accessibility', () => {
    const onChange = vi.fn();
    render(<FormatToggle value="PlainText" onChange={onChange} />);

    const radioGroup = screen.getByRole('radiogroup', { name: /select content format/i });
    expect(radioGroup).toBeInTheDocument();

    const plainTextRadio = screen.getByLabelText(/plain text format/i);
    const markdownRadio = screen.getByLabelText(/markdown format/i);

    expect(plainTextRadio).toHaveAccessibleName();
    expect(markdownRadio).toHaveAccessibleName();
  });

  it('displays icons for both options', () => {
    const onChange = vi.fn();
    const { container } = render(<FormatToggle value="PlainText" onChange={onChange} />);

    // Check for Lucide icons (FileText and Code)
    const icons = container.querySelectorAll('svg');
    expect(icons.length).toBeGreaterThanOrEqual(2);
  });
});
