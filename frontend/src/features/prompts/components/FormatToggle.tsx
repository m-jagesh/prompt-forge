import { cn } from '@shared/lib/utils';
import { Label } from '@shared/ui/label';
import { RadioGroup, RadioGroupItem } from '@shared/ui/radio-group';
import { Code, FileText } from 'lucide-react';

export type ContentFormat = 'PlainText' | 'Markdown';

interface FormatToggleProps {
  value: ContentFormat;
  onChange: (value: ContentFormat) => void;
  disabled?: boolean;
  className?: string;
}

/**
 * FormatToggle component
 * SPEC-029: Rich Text & Markdown Support - Phase 5
 * Allows users to choose between Plain Text and Markdown format
 */
export function FormatToggle({ value, onChange, disabled = false, className }: FormatToggleProps) {
  return (
    <div className={cn('space-y-2', className)}>
      <Label htmlFor="content-format" className="text-sm font-medium">
        Content Format
      </Label>
      <RadioGroup
        id="content-format"
        value={value}
        onValueChange={(val) => onChange(val as ContentFormat)}
        disabled={disabled}
        className="flex gap-4"
        aria-label="Select content format"
      >
        <div className="flex items-center space-x-2">
          <RadioGroupItem value="PlainText" id="format-plaintext" aria-label="Plain text format" />
          <Label
            htmlFor="format-plaintext"
            className={cn(
              'flex items-center gap-2 cursor-pointer font-normal',
              disabled && 'cursor-not-allowed opacity-50'
            )}
          >
            <FileText className="h-4 w-4" />
            Plain Text
          </Label>
        </div>
        <div className="flex items-center space-x-2">
          <RadioGroupItem value="Markdown" id="format-markdown" aria-label="Markdown format" />
          <Label
            htmlFor="format-markdown"
            className={cn(
              'flex items-center gap-2 cursor-pointer font-normal',
              disabled && 'cursor-not-allowed opacity-50'
            )}
          >
            <Code className="h-4 w-4" />
            Markdown
          </Label>
        </div>
      </RadioGroup>
      <p className="text-xs text-muted-foreground">
        {value === 'PlainText'
          ? 'Plain text will display in monospace font without formatting.'
          : 'Markdown supports bold, italic, code blocks, lists, links, and headings.'}
      </p>
    </div>
  );
}
