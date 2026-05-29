import { searchUsernames } from '@core/api/users';
import { logger } from '@core/utils/logger';
import { useState } from 'react';
import { Mention, MentionsInput, SuggestionDataItem } from 'react-mentions';
import './MentionInput.css';

/**
 * MentionInput Component
 * FEATURE_026: User mentions with @username autocomplete
 *
 * A textarea component that supports @username mentions with autocomplete dropdown.
 * Uses react-mentions library for mention detection and UI.
 */

interface MentionInputProps {
  value: string;
  onChange: (value: string) => void;
  placeholder?: string;
  className?: string;
  rows?: number;
  disabled?: boolean;
  autoFocus?: boolean;
}

export function MentionInput({
  value,
  onChange,
  placeholder = 'Write a comment...',
  className = '',
  rows = 4,
  disabled = false,
  autoFocus = false,
}: MentionInputProps) {
  const [isSearching, setIsSearching] = useState(false);

  /**
   * Search for usernames matching the query
   */
  const searchUsers = async (query: string, callback: (data: SuggestionDataItem[]) => void) => {
    if (query.length < 2) {
      callback([]);
      return;
    }

    setIsSearching(true);
    try {
      const usernames = await searchUsernames(query, 10);
      const suggestions: SuggestionDataItem[] = usernames.map((username) => ({
        id: username,
        display: username,
      }));
      callback(suggestions);
    } catch (error) {
      logger.error('Error searching usernames:', error);
      callback([]);
    } finally {
      setIsSearching(false);
    }
  };

  return (
    <div className={`mention-input-wrapper ${className}`}>
      <MentionsInput
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder={placeholder}
        className="mentions-input"
        disabled={disabled}
        autoFocus={autoFocus}
        a11ySuggestionsListLabel="Suggested users to mention"
        style={{
          control: {
            fontSize: 14,
            lineHeight: 1.5,
          },
          highlighter: {
            overflow: 'hidden',
          },
          input: {
            margin: 0,
            overflow: 'auto',
            height: `${rows * 24}px`,
            minHeight: `${rows * 24}px`,
          },
          suggestions: {
            list: {
              backgroundColor: 'white',
              border: '1px solid rgba(0,0,0,0.15)',
              fontSize: 14,
              maxHeight: '200px',
              overflow: 'auto',
            },
            item: {
              padding: '8px 12px',
              borderBottom: '1px solid rgba(0,0,0,0.05)',
              '&focused': {
                backgroundColor: '#f0f0f0',
              },
            },
          },
        }}
      >
        <Mention
          trigger="@"
          data={searchUsers}
          displayTransform={(id) => `@${id}`}
          markup="@__display__"
          className="mention"
          renderSuggestion={(suggestion, search, highlightedDisplay) => (
            <div className="flex items-center gap-2">
              <span className="font-medium">{highlightedDisplay}</span>
              {isSearching && <span className="text-xs text-muted-foreground">Loading...</span>}
            </div>
          )}
          appendSpaceOnAdd
        />
      </MentionsInput>
    </div>
  );
}
