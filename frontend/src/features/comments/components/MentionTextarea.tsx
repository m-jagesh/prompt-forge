import { Textarea, TextareaProps } from '@shared/ui/textarea';
import { forwardRef, useCallback, useEffect, useRef, useState } from 'react';
import { MentionAutocomplete } from './MentionAutocomplete';

interface MentionTextareaProps extends Omit<TextareaProps, 'onChange'> {
  value: string;
  onChange: (value: string) => void;
}

/**
 * Textarea component with @mention autocomplete support
 * FEATURE_026: User mentions in comments
 */
export const MentionTextarea = forwardRef<HTMLTextAreaElement, MentionTextareaProps>(
  ({ value, onChange, ...props }, ref) => {
    const [showAutocomplete, setShowAutocomplete] = useState(false);
    const [mentionQuery, setMentionQuery] = useState('');
    const [cursorPosition, setCursorPosition] = useState(0);
    const textareaRef = useRef<HTMLTextAreaElement>(null);
    const triggerRef = useRef<HTMLSpanElement>(null);

    // Detect @ mentions while typing
    const handleTextChange = useCallback(
      (e: React.ChangeEvent<HTMLTextAreaElement>) => {
        const newValue = e.target.value;
        const cursorPos = e.target.selectionStart || 0;

        onChange(newValue);
        setCursorPosition(cursorPos);

        // Check if we're typing after an @
        const textBeforeCursor = newValue.slice(0, cursorPos);
        const mentionMatch = textBeforeCursor.match(/@([a-zA-Z0-9_]*)$/);

        if (mentionMatch) {
          setMentionQuery(mentionMatch[1]);
          setShowAutocomplete(true);
        } else {
          setShowAutocomplete(false);
          setMentionQuery('');
        }
      },
      [onChange]
    );

    // Handle mention selection from autocomplete
    const handleMentionSelect = useCallback(
      (username: string) => {
        if (!textareaRef.current) return;

        const textBeforeCursor = value.slice(0, cursorPosition);
        const textAfterCursor = value.slice(cursorPosition);

        // Find the @ symbol position
        const atSymbolIndex = textBeforeCursor.lastIndexOf('@');

        if (atSymbolIndex !== -1) {
          // Replace @query with @username
          const newValue = value.slice(0, atSymbolIndex) + `@${username} ` + textAfterCursor;

          onChange(newValue);
          setShowAutocomplete(false);
          setMentionQuery('');

          // Set cursor position after the mention
          setTimeout(() => {
            if (textareaRef.current) {
              const newCursorPos = atSymbolIndex + username.length + 2; // +2 for @ and space
              textareaRef.current.setSelectionRange(newCursorPos, newCursorPos);
              textareaRef.current.focus();
            }
          }, 0);
        }
      },
      [value, cursorPosition, onChange]
    );

    // Merge refs
    useEffect(() => {
      if (typeof ref === 'function') {
        ref(textareaRef.current);
      } else if (ref) {
        ref.current = textareaRef.current;
      }
    }, [ref]);

    return (
      <div className="relative">
        <Textarea ref={textareaRef} value={value} onChange={handleTextChange} {...props} />
        <MentionAutocomplete
          query={mentionQuery}
          onSelect={handleMentionSelect}
          open={showAutocomplete}
          onOpenChange={setShowAutocomplete}
          triggerRef={triggerRef}
        />
      </div>
    );
  }
);

MentionTextarea.displayName = 'MentionTextarea';
