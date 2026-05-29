import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from '@shared/ui/alert-dialog';
import { Checkbox } from '@shared/ui/checkbox';
import { Label } from '@shared/ui/label';
import { AlertTriangle } from 'lucide-react';
import React, { useEffect, useState } from 'react';

interface DeactivateConfirmDialogProps {
  isOpen: boolean;
  onClose: () => void;
  onConfirm: () => void;
  itemName: string;
  usageCount: number;
  isDeactivating?: boolean;
}

export const DeactivateConfirmDialog: React.FC<DeactivateConfirmDialogProps> = ({
  isOpen,
  onClose,
  onConfirm,
  itemName,
  usageCount,
  isDeactivating = false,
}) => {
  const [confirmed, setConfirmed] = useState(false);

  // Reset confirmation when dialog opens/closes
  useEffect(() => {
    if (!isOpen) {
      setConfirmed(false);
    }
  }, [isOpen]);

  const handleConfirm = () => {
    if (usageCount > 0 && !confirmed) {
      return;
    }
    onConfirm();
  };

  const isDisabled = (usageCount > 0 && !confirmed) || isDeactivating;

  return (
    <AlertDialog open={isOpen} onOpenChange={onClose}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <div className="flex items-center gap-3">
            <AlertTriangle className="h-6 w-6 text-destructive" />
            <AlertDialogTitle>Deactivate "{itemName}"?</AlertDialogTitle>
          </div>
          <AlertDialogDescription className="space-y-3">
            {usageCount > 0 ? (
              <>
                <p className="font-semibold text-destructive">
                  Warning: This item is currently used by {usageCount} prompt
                  {usageCount !== 1 ? 's' : ''}.
                </p>
                <p>
                  Deactivating this item will hide it from future selections, but it will still
                  appear on existing prompts that use it.
                </p>
                <div className="flex items-start gap-2 mt-4 p-3 bg-muted rounded-md">
                  <Checkbox
                    id="confirm-deactivate"
                    checked={confirmed}
                    onCheckedChange={(checked) => setConfirmed(checked as boolean)}
                    disabled={isDeactivating}
                  />
                  <Label
                    htmlFor="confirm-deactivate"
                    className="text-sm font-normal cursor-pointer leading-tight"
                  >
                    I understand this will hide this option for future use, but existing prompts
                    will retain it.
                  </Label>
                </div>
              </>
            ) : (
              <p>This item is not currently in use. Are you sure you want to deactivate it?</p>
            )}
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={isDeactivating}>Cancel</AlertDialogCancel>
          <AlertDialogAction
            onClick={handleConfirm}
            disabled={isDisabled}
            className="bg-destructive hover:bg-destructive/90"
          >
            {isDeactivating ? 'Deactivating...' : 'Deactivate'}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
};
