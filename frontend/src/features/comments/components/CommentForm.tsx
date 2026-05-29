/**
 * CommentForm Component
 * Form for creating or editing comments
 */

import { MentionInput } from '@shared/components/MentionInput';
import { Loader2 } from '@shared/icons';
import { cn } from '@shared/lib/utils';
import { Button } from '@shared/ui/button';
import { Input } from '@shared/ui/input';
import { useRef, useState } from 'react';

export interface CommentFormProps {
  /**
   * Form mode
   * - create: Creating a new comment
   * - reply: Replying to a comment
   * - edit: Editing an existing comment
   */
  mode?: 'create' | 'reply' | 'edit';
  /**
   * Initial value (for editing)
   */
  initialValue?: string;
  /**
   * Placeholder text
   */
  placeholder?: string;
  /**
   * Submit button label
   */
  submitLabel?: string;
  /**
   * Whether the form is submitting
   */
  isLoading?: boolean;
  /**
   * Submit callback
   */
  onSubmit: (text: string, guestInfo?: { name: string; email: string }) => Promise<void> | void;
  /**
   * Cancel callback
   */
  onCancel?: () => void;
  /**
   * Additional CSS classes
   */
  className?: string;
  /**
   * Minimum character length
   */
  minLength?: number;
  /**
   * Maximum character length
   */
  maxLength?: number;
  /**
   * Whether user is authenticated (hides name/email fields)
   * PROMPT-027: Auto-populate auth user info
   */
  isAuthenticated?: boolean;
  /**
   * Current authenticated user info (for display)
   * PROMPT-027: Auto-populate auth user info
   */
  currentUser?: {
    displayName?: string;
    email?: string;
  };
}

/**
 * Form component for creating/editing comments
 *
 * @example
 * ```tsx
 * // Create new comment
 * <CommentForm
 *   mode="create"
 *   onSubmit={async (text) => {
 *     await createComment({ commentText: text, authorName: 'User' });
 *   }}
 *   placeholder="Share your thoughts..."
 *   submitLabel="Post Comment"
 * />
 *
 * // Edit existing comment
 * <CommentForm
 *   mode="edit"
 *   initialValue={comment.commentText}
 *   onSubmit={async (text) => {
 *     await updateComment(comment.id, text);
 *   }}
 *   onCancel={() => setIsEditing(false)}
 * />
 * ```
 */
export function CommentForm({
  mode = 'create',
  initialValue = '',
  placeholder = 'Write a comment...',
  submitLabel = 'Post',
  isLoading = false,
  onSubmit,
  onCancel,
  className,
  minLength = 1,
  maxLength = 5000,
  isAuthenticated = false,
  currentUser,
}: CommentFormProps) {
  const [text, setText] = useState(initialValue);
  const [isSubmitting, setIsSubmitting] = useState(false);

  // PROMPT-027: State for anonymous user fields
  const [guestName, setGuestName] = useState('');
  const [guestEmail, setGuestEmail] = useState('');

  // CS-41236: Ref guard to prevent race condition in rapid clicks
  const isSubmittingRef = useRef(false);

  const isValid = text.trim().length >= minLength && text.length <= maxLength;
  const isAnonymousValid = isAuthenticated || (guestName.trim() && guestEmail.trim());
  const canSubmit = isValid && isAnonymousValid && !isLoading && !isSubmitting;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    // CS-41236: Synchronous guard - prevents re-entry during async state update gap
    if (!canSubmit || isSubmittingRef.current) return;

    isSubmittingRef.current = true;
    setIsSubmitting(true);
    try {
      // Pass guest info for anonymous users
      const guestInfo =
        !isAuthenticated && guestName && guestEmail
          ? { name: guestName.trim(), email: guestEmail.trim() }
          : undefined;

      await onSubmit(text.trim(), guestInfo);

      // Clear form after successful submission (except for edit mode)
      if (mode !== 'edit') {
        setText('');
        setGuestName('');
        setGuestEmail('');
      }
    } finally {
      setIsSubmitting(false);
      // CS-41236: Reset ref guard to allow subsequent submissions
      isSubmittingRef.current = false;
    }
  };

  const handleCancel = () => {
    setText(initialValue);
    onCancel?.();
  };

  const characterCount = text.length;
  const isNearLimit = characterCount > maxLength * 0.9;
  const isOverLimit = characterCount > maxLength;

  return (
    <form onSubmit={handleSubmit} className={cn('space-y-3', className)}>
      {/* PROMPT-027: User Identity Indicator (Authenticated Users) */}
      {isAuthenticated && currentUser && (
        <div className="flex items-center gap-3 p-3 bg-muted/30 rounded-lg border border-border/50">
          <div className="h-9 w-9 rounded-full bg-primary/10 flex items-center justify-center text-sm font-semibold text-primary">
            {(currentUser.displayName?.[0] || currentUser.email?.[0] || 'U').toUpperCase()}
          </div>
          <div className="flex-1">
            <p className="text-sm font-medium text-foreground">
              {mode === 'create' && 'Commenting as '}
              {mode === 'reply' && 'Replying as '}
              {mode === 'edit' && 'Editing as '}
              {currentUser.displayName || currentUser.email || 'User'}
            </p>
            {currentUser.email &&
              currentUser.displayName &&
              currentUser.displayName !== currentUser.email && (
                <p className="text-xs text-muted-foreground">{currentUser.email}</p>
              )}
          </div>
        </div>
      )}

      {/* PROMPT-027: Name/Email fields for anonymous users */}
      {!isAuthenticated && mode !== 'edit' && (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-2">
          <Input
            type="text"
            placeholder="Your name *"
            value={guestName}
            onChange={(e) => setGuestName(e.target.value)}
            required
            disabled={isLoading || isSubmitting}
          />
          <Input
            type="email"
            placeholder="Your email *"
            value={guestEmail}
            onChange={(e) => setGuestEmail(e.target.value)}
            required
            disabled={isLoading || isSubmitting}
          />
        </div>
      )}

      {/* Textarea with Mention Support */}
      <div className="relative z-0">
        <MentionInput
          value={text}
          onChange={setText}
          placeholder={placeholder}
          disabled={isLoading || isSubmitting}
          rows={4}
          className={cn(isOverLimit && 'border-red-500 focus-visible:ring-red-500')}
        />

        {/* Character Count */}
        {(isNearLimit || isOverLimit) && (
          <div
            className={cn(
              'absolute bottom-2 right-2 text-xs pointer-events-none z-10',
              isOverLimit ? 'text-red-600 dark:text-red-400' : 'text-muted-foreground'
            )}
          >
            {characterCount} / {maxLength}
          </div>
        )}
      </div>

      {/* Actions */}
      <div className="flex items-center justify-between gap-3 relative z-10">
        <div className="text-xs text-muted-foreground hidden sm:block">
          {mode === 'edit' && 'Edit your comment'}
          {mode === 'reply' && (isAuthenticated ? 'Reply to this comment' : 'Reply as guest')}
          {mode === 'create' && (isAuthenticated ? '' : 'Join the conversation')}
        </div>

        <div className="flex items-center gap-2 shrink-0 ml-auto">
          {/* Cancel Button */}
          {onCancel && (
            <Button
              type="button"
              variant="ghost"
              size="sm"
              onClick={handleCancel}
              disabled={isLoading || isSubmitting}
              className="h-9"
            >
              Cancel
            </Button>
          )}

          {/* Submit Button */}
          <Button
            type="submit"
            size="sm"
            disabled={!canSubmit}
            className="h-9 px-4 transition-all hover:shadow-md"
          >
            {(isLoading || isSubmitting) && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
            {submitLabel}
          </Button>
        </div>
      </div>

      {/* Validation Message */}
      {text.trim().length > 0 && text.trim().length < minLength && (
        <p className="text-xs text-red-600 dark:text-red-400">
          Comment must be at least {minLength} character{minLength !== 1 ? 's' : ''} long
        </p>
      )}
      {isOverLimit && (
        <p className="text-xs text-red-600 dark:text-red-400">
          Comment exceeds maximum length of {maxLength} characters
        </p>
      )}
    </form>
  );
}
