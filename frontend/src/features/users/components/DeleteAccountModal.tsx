/**
 * DeleteAccountModal Component
 * FEATURE_026: Account deletion with confirmation
 */

import { deleteAccount } from '@core/api/account';
import { useAuth } from '@core/contexts/AuthContext';
import { toast } from '@shared/hooks/use-toast';
import { AlertTriangle, Loader2 } from '@shared/icons';
import { Button } from '@shared/ui/button';
import { Checkbox } from '@shared/ui/checkbox';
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
import { useMutation } from '@tanstack/react-query';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';

interface DeleteAccountModalProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
}

export function DeleteAccountModal({ open, onOpenChange }: DeleteAccountModalProps) {
  const { logout } = useAuth();
  const navigate = useNavigate();
  const [password, setPassword] = useState('');
  const [reason, setReason] = useState('');
  const [understood, setUnderstood] = useState(false);
  const [showError, setShowError] = useState(false);

  const { mutate: handleDelete, isPending } = useMutation({
    mutationFn: () => deleteAccount({ password, reason: reason || undefined }),
    onSuccess: (data) => {
      toast({
        title: 'Account Scheduled for Deletion',
        description:
          data.message || `Your account will be permanently deleted in ${data.daysRemaining} days.`,
      });

      // Close modal and logout
      onOpenChange(false);
      setTimeout(() => {
        logout();
        navigate('/');
      }, 2000);
    },
    onError: (error: any) => {
      toast({
        title: 'Error',
        description:
          error.response?.data?.message || 'Failed to delete account. Please check your password.',
        variant: 'destructive',
      });
      setShowError(true);
    },
  });

  const canSubmit = password.length > 0 && understood && !isPending;

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!canSubmit) return;
    handleDelete();
  };

  const handleClose = () => {
    if (!isPending) {
      setPassword('');
      setReason('');
      setUnderstood(false);
      setShowError(false);
      onOpenChange(false);
    }
  };

  return (
    <Dialog open={open} onOpenChange={handleClose}>
      <DialogContent className="sm:max-w-[500px]">
        <DialogHeader>
          <div className="flex items-center gap-2 text-destructive">
            <AlertTriangle className="h-6 w-6" />
            <DialogTitle>Delete Your Account</DialogTitle>
          </div>
          <DialogDescription className="space-y-2 pt-2">
            <p className="font-semibold">This action will:</p>
            <ul className="list-disc list-inside space-y-1 text-sm">
              <li>Mark your account for deletion</li>
              <li>Remove your email, avatar, and personal information</li>
              <li>Keep your prompts and comments (shown as "Deleted User")</li>
              <li>Sign you out from all devices</li>
            </ul>
            <p className="font-semibold text-primary pt-2">30-Day Grace Period</p>
            <p className="text-sm">
              You can restore your account within 30 days by logging back in. After 30 days, your
              account will be permanently anonymized.
            </p>
          </DialogDescription>
        </DialogHeader>

        <form onSubmit={handleSubmit} className="space-y-4">
          {/* Password Confirmation */}
          <div className="space-y-2">
            <Label htmlFor="password">
              Confirm Your Password <span className="text-destructive">*</span>
            </Label>
            <Input
              id="password"
              type="password"
              value={password}
              onChange={(e) => {
                setPassword(e.target.value);
                setShowError(false);
              }}
              placeholder="Enter your password"
              disabled={isPending}
              required
              className={showError ? 'border-destructive' : ''}
            />
            {showError && (
              <p className="text-xs text-destructive">Invalid password. Please try again.</p>
            )}
          </div>

          {/* Optional Reason */}
          <div className="space-y-2">
            <Label htmlFor="reason">Reason for Deletion (Optional)</Label>
            <Input
              id="reason"
              type="text"
              value={reason}
              onChange={(e) => setReason(e.target.value)}
              placeholder="Help us improve (optional)"
              disabled={isPending}
              maxLength={500}
            />
          </div>

          {/* Confirmation Checkbox */}
          <div className="flex items-start space-x-2">
            <Checkbox
              id="understood"
              checked={understood}
              onCheckedChange={(checked) => setUnderstood(checked === true)}
              disabled={isPending}
            />
            <label
              htmlFor="understood"
              className="text-sm leading-none peer-disabled:cursor-not-allowed peer-disabled:opacity-70"
            >
              I understand that my account will be scheduled for deletion and I have 30 days to
              restore it
            </label>
          </div>

          <DialogFooter>
            <Button type="button" variant="outline" onClick={handleClose} disabled={isPending}>
              Cancel
            </Button>
            <Button type="submit" variant="destructive" disabled={!canSubmit}>
              {isPending && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
              Delete Account
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
