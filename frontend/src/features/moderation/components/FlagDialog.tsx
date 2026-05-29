import { ApiError } from '@/features/shared/types';
import type { SubmitFlagRequest } from '@core/api/moderation-v2';
import { moderationApiV2 } from '@core/api/moderation-v2';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@shared/ui/dialog';
import { Label } from '@shared/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Textarea } from '@shared/ui/textarea';
import { AlertCircle } from '@shared/icons';
import { useState } from 'react';

interface FlagDialogProps {
  open: boolean;
  onClose: () => void;
  contentId: string;
  contentType: 'prompt' | 'comment';
  onSuccess?: () => void;
}

const FLAG_REASONS = [
  { value: 'Spam', label: 'Spam' },
  { value: 'OffensiveLanguage', label: 'Offensive Language' },
  { value: 'MisleadingInformation', label: 'Misleading Information' },
  { value: 'CopyrightInfringement', label: 'Copyright Infringement' },
  { value: 'Other', label: 'Other' },
] as const;

export function FlagDialog({ open, onClose, contentId, contentType, onSuccess }: FlagDialogProps) {
  const [reason, setReason] = useState<string>('');
  const [details, setDetails] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState(false);

  const handleReset = () => {
    setReason('');
    setDetails('');
    setError(null);
    setSuccess(false);
  };

  const handleClose = () => {
    handleReset();
    onClose();
  };

  const handleSubmit = async () => {
    if (!reason) {
      setError('Please select a reason for flagging this content.');
      return;
    }

    setLoading(true);
    setError(null);

    try {
      const request: SubmitFlagRequest = {
        contentId: contentId,
        contentType: contentType,
        reason: reason as SubmitFlagRequest['reason'],
        description: details.trim() || undefined,
      };

      await moderationApiV2.submitFlag(request);

      setSuccess(true);

      // Auto-close after success
      setTimeout(() => {
        onSuccess?.();
        handleClose();
      }, 1500);
    } catch (err) {
      // Handle ApiError thrown by API client interceptor
      if (err instanceof ApiError) {
        const { statusCode, problemDetails } = err;

        // Use detail from ProblemDetails (e.g., "You have already flagged this content")
        if (problemDetails.detail) {
          setError(problemDetails.detail);
        } else if (problemDetails.errors) {
          // Validation errors
          const errorMessages = Object.values(problemDetails.errors).flat();
          setError(errorMessages.join(' '));
        } else if (problemDetails.title) {
          setError(problemDetails.title);
        } else if (statusCode === 429) {
          setError('You have submitted too many flags. Please try again later.');
        } else {
          setError('Failed to submit flag. Please try again.');
        }
      } else {
        // Fallback for non-ApiError exceptions
        setError('An unexpected error occurred. Please try again.');
      }
    } finally {
      setLoading(false);
    }
  };

  const handleReasonChange = (value: string) => {
    setReason(value);
    setError(null);
  };

  const handleDetailsChange = (e: React.ChangeEvent<HTMLTextAreaElement>) => {
    const value = e.target.value;
    if (value.length <= 2000) {
      setDetails(value);
      setError(null);
    }
  };

  return (
    <Dialog open={open} onOpenChange={(isOpen) => !isOpen && handleClose()}>
      <DialogContent className="sm:max-w-[500px]">
        <DialogHeader>
          <DialogTitle>Report {contentType === 'prompt' ? 'Prompt' : 'Comment'}</DialogTitle>
          <DialogDescription>
            Help us maintain a safe and respectful community by reporting content that violates our
            guidelines.
          </DialogDescription>
        </DialogHeader>

        {success ? (
          <Alert className="bg-green-50 border-green-200">
            <AlertDescription className="text-green-800">
              Thank you for your report. Our moderation team will review it shortly.
            </AlertDescription>
          </Alert>
        ) : (
          <div className="space-y-4 py-4">
            {error && (
              <Alert variant="destructive">
                <AlertCircle className="h-4 w-4" />
                <AlertDescription>{error}</AlertDescription>
              </Alert>
            )}

            <div className="space-y-2">
              <Label htmlFor="reason">Reason *</Label>
              <Select value={reason} onValueChange={handleReasonChange} disabled={loading}>
                <SelectTrigger id="reason">
                  <SelectValue placeholder="Select a reason" />
                </SelectTrigger>
                <SelectContent>
                  {FLAG_REASONS.map((option) => (
                    <SelectItem key={option.value} value={option.value}>
                      {option.label}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>

            <div className="space-y-2">
              <Label htmlFor="details">
                Additional Details (Optional)
                <span className="text-xs text-muted-foreground ml-2">{details.length}/2000</span>
              </Label>
              <Textarea
                id="details"
                value={details}
                onChange={handleDetailsChange}
                placeholder="Provide additional context to help us review your report..."
                rows={4}
                disabled={loading}
                className="resize-none"
              />
            </div>

            <p className="text-sm text-muted-foreground">
              False or abusive reports may result in account restrictions.
            </p>
          </div>
        )}

        <DialogFooter>
          <Button variant="outline" onClick={handleClose} disabled={loading}>
            Cancel
          </Button>
          {!success && (
            <Button onClick={handleSubmit} disabled={loading || !reason}>
              {loading ? 'Submitting...' : 'Submit Report'}
            </Button>
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
