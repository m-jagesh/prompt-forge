/**
 * CommentText Component
 * FEATURE_026: Renders comment text with @username mentions styled but not clickable
 */

interface CommentTextProps {
  text: string;
  className?: string;
}

/**
 * Regular expression to match @username mentions
 * Matches @ followed by 3-30 alphanumeric characters or underscores
 */
const MENTION_REGEX = /@([a-zA-Z0-9_]{3,30})\b/g;

/**
 * Renders comment text with @mentions styled as plain text (not clickable)
 * FEATURE_026: CS-41246 - Mentions are highlighted but not navigable
 */
export function CommentText({ text, className = '' }: CommentTextProps) {
  const parts: (string | JSX.Element)[] = [];
  let lastIndex = 0;
  let match;

  // Find all @mentions in the text
  while ((match = MENTION_REGEX.exec(text)) !== null) {
    const matchIndex = match.index;
    const username = match[1];

    // Add text before the mention
    if (matchIndex > lastIndex) {
      parts.push(text.substring(lastIndex, matchIndex));
    }

    // Add the mention as styled plain text (not clickable)
    parts.push(
      <span key={matchIndex} className="font-medium text-primary">
        @{username}
      </span>
    );

    lastIndex = matchIndex + match[0].length;
  }

  // Add remaining text after the last mention
  if (lastIndex < text.length) {
    parts.push(text.substring(lastIndex));
  }

  // If no mentions found, return plain text
  if (parts.length === 0) {
    return <span className={className}>{text}</span>;
  }

  return <span className={className}>{parts}</span>;
}
