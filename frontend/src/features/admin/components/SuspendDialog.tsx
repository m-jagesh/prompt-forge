/**
 * SuspendDialog Component
 * Dialog for suspending a user with reason and duration
 */

import { type UserDetailDto } from '@core/api/admin-v2';
import { Button } from '@shared/ui/button';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@shared/ui/dialog';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Textarea } from '@shared/ui/textarea';
import { AlertCircle } from '@shared/icons';
import { useEffect, useState } from 'react';

export interface SuspendDialogProps {
  /** Whether the dialog is open */
  open: boolean;
  /** Callback when open state changes */
  onOpenChange: (open: boolean) => void;
  /** User to suspend */
  user: UserDetailDto;
  /** Callback when suspension is confirmed */
  onConfirm: (reason: string, duration?: number) => void;
  /** Whether the suspension request is loading */
  isLoading?: boolean;
}

/**
 * SuspendDialog - Modal for suspending a user
 */
export function SuspendDialog({
  open,
  onOpenChange,
  user,
  onConfirm,
  isLoading = false,
}: SuspendDialogProps) {
  const [reason, setReason] = useState('');
  const [durationType, setDurationType] = useState<'permanent' | 'temporary'>('temporary');
  const [days, setDays] = useState('7');
  const [error, setError] = useState('');

  // Reset form when dialog opens
  useEffect(() => {
    if (open) {
      setReason('');
      setDurationType('temporary');
      setDays('7');
      setError('');
    }
  }, [open]);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    // Validate reason
    const trimmedReason = reason.trim();
    if (!trimmedReason) {
      setError('Suspension reason is required');
      return;
    }

    if (trimmedReason.length < 10) {
      setError('Reason must be at least 10 characters');
      return;
    }

    // Validate duration
    if (durationType === 'temporary') {
      const daysNum = parseInt(days, 10);
      if (isNaN(daysNum) || daysNum < 1 || daysNum > 365) {
        setError('Duration must be between 1 and 365 days');
        return;
      }
      onConfirm(trimmedReason, daysNum);
    } else {
      onConfirm(trimmedReason); // Permanent (no duration)
    }
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-[500px]">
        <DialogHeader>
          <DialogTitle>Suspend User</DialogTitle>
          <DialogDescription>
            Suspend <strong>{user.email}</strong> from accessing the platform. Provide a clear
            reason and specify the suspension duration.
          </DialogDescription>
        </DialogHeader>

        <form onSubmit={handleSubmit} className="space-y-4">
          {/* Reason Field */}
          <div className="space-y-2">
            <Label htmlFor="reason">
              Suspension Reason <span className="text-destructive">*</span>
            </Label>
            <Textarea
              id="reason"
              placeholder="e.g., Violating community guidelines..."
              value={reason}
              onChange={(e) => setReason(e.target.value)}
              rows={4}
              className="resize-none"
              disabled={isLoading}
            />
            <p className="text-xs text-muted-foreground">{reason.length}/500 characters</p>
          </div>

          {/* Duration Type */}
          <div className="space-y-2">
            <Label htmlFor="duration-type">Duration</Label>
            <Select
              value={durationType}
              onValueChange={(v) => setDurationType(v as 'permanent' | 'temporary')}
              disabled={isLoading}
            >
              <SelectTrigger id="duration-type">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="temporary">Temporary</SelectItem>
                <SelectItem value="permanent">Permanent</SelectItem>
              </SelectContent>
            </Select>
          </div>

          {/* Days Input (only for temporary) */}
          {durationType === 'temporary' && (
            <div className="space-y-2">
              <Label htmlFor="days">Number of Days</Label>
              <div className="flex items-center gap-2">
                <Input
                  id="days"
                  type="number"
                  min="1"
                  max="365"
                  value={days}
                  onChange={(e) => setDays(e.target.value)}
                  disabled={isLoading}
                  className="w-24"
                />
                <span className="text-sm text-muted-foreground">days (1-365)</span>
              </div>
            </div>
          )}

          {/* Error Message */}
          {error && (
            <div className="flex items-start gap-2 p-3 rounded-lg bg-destructive/10 border border-destructive/20">
              <AlertCircle className="h-4 w-4 text-destructive mt-0.5 flex-shrink-0" />
              <p className="text-sm text-destructive">{error}</p>
            </div>
          )}

          {/* Warning Message */}
          <div className="flex items-start gap-2 p-3 rounded-lg bg-yellow-500/10 border border-yellow-500/20">
            <AlertCircle className="h-4 w-4 text-yellow-600 mt-0.5 flex-shrink-0" />
            <div className="text-sm text-yellow-700 dark:text-yellow-600">
              <p className="font-medium">Warning</p>
              <p>
                The user will be immediately logged out and unable to access their account
                {durationType === 'temporary' ? ` for ${days} days` : ' permanently'}.
              </p>
            </div>
          </div>

          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              onClick={() => onOpenChange(false)}
              disabled={isLoading}
            >
              Cancel
            </Button>
            <Button type="submit" variant="destructive" disabled={isLoading}>
              {isLoading ? 'Suspending...' : 'Suspend User'}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
