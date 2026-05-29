/**
 * BulkActions Component
 * Toolbar for bulk moderation operations
 */

import { Alert, AlertDescription } from '@shared/ui/alert';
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
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Ban, CheckCircle, Eye, X } from '@shared/icons';
import { useState } from 'react';

export interface BulkActionsProps {
  /** Array of selected flag IDs */
  selectedFlagIds: string[];
  /** Callback to clear selection */
  onClearSelection: () => void;
  /** Callback for bulk resolve action */
  onBulkResolve: () => void;
  /** Callback for bulk dismiss action */
  onBulkDismiss: () => void;
  /** Callback for bulk hide content action */
  onBulkHideContent: () => void;
  /** Whether a bulk operation is in progress */
  isLoading?: boolean;
}

/**
 * BulkActions - Toolbar for performing bulk moderation operations
 */
export function BulkActions({
  selectedFlagIds,
  onClearSelection,
  onBulkResolve,
  onBulkDismiss,
  onBulkHideContent,
  isLoading = false,
}: BulkActionsProps) {
  const [confirmDialogOpen, setConfirmDialogOpen] = useState(false);
  const [pendingAction, setPendingAction] = useState<'resolve' | 'dismiss' | 'hide' | null>(null);

  const handleActionClick = (action: 'resolve' | 'dismiss' | 'hide') => {
    setPendingAction(action);
    setConfirmDialogOpen(true);
  };

  const handleConfirm = () => {
    if (pendingAction === 'resolve') {
      onBulkResolve();
    } else if (pendingAction === 'dismiss') {
      onBulkDismiss();
    } else if (pendingAction === 'hide') {
      onBulkHideContent();
    }
    setConfirmDialogOpen(false);
    setPendingAction(null);
  };

  const handleCancel = () => {
    setConfirmDialogOpen(false);
    setPendingAction(null);
  };

  if (selectedFlagIds.length === 0) {
    return null;
  }

  return (
    <>
      <Alert className="border-primary bg-primary/5">
        <AlertDescription className="flex items-center justify-between gap-4">
          <div className="flex items-center gap-3">
            <Badge variant="secondary" className="px-3 py-1">
              {selectedFlagIds.length} selected
            </Badge>
            <span className="text-sm text-muted-foreground">
              Perform bulk actions on selected items
            </span>
          </div>

          <div className="flex items-center gap-2">
            {/* Resolve All Button */}
            <Button
              variant="outline"
              size="sm"
              onClick={() => handleActionClick('resolve')}
              disabled={isLoading}
              className="gap-1"
            >
              <CheckCircle className="h-4 w-4" />
              Resolve All
            </Button>

            {/* Dismiss All Button */}
            <Button
              variant="outline"
              size="sm"
              onClick={() => handleActionClick('dismiss')}
              disabled={isLoading}
              className="gap-1"
            >
              <Eye className="h-4 w-4" />
              Dismiss All
            </Button>

            {/* Hide All Button */}
            <Button
              variant="destructive"
              size="sm"
              onClick={() => handleActionClick('hide')}
              disabled={isLoading}
              className="gap-1"
            >
              <Ban className="h-4 w-4" />
              Hide All
            </Button>

            {/* Clear Selection Button */}
            <Button
              variant="ghost"
              size="sm"
              onClick={onClearSelection}
              disabled={isLoading}
              className="gap-1"
            >
              <X className="h-4 w-4" />
              Clear
            </Button>
          </div>
        </AlertDescription>
      </Alert>

      {/* Confirmation Dialog */}
      <AlertDialog open={confirmDialogOpen} onOpenChange={setConfirmDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>
              {pendingAction === 'resolve' && 'Resolve Selected Items?'}
              {pendingAction === 'dismiss' && 'Dismiss Selected Items?'}
              {pendingAction === 'hide' && 'Hide Selected Content?'}
            </AlertDialogTitle>
            <AlertDialogDescription>
              {pendingAction === 'resolve' && (
                <>
                  You are about to resolve <strong>{selectedFlagIds.length}</strong> item(s). This
                  will mark them as reviewed and approved. The content will remain visible.
                </>
              )}
              {pendingAction === 'dismiss' && (
                <>
                  You are about to dismiss <strong>{selectedFlagIds.length}</strong> item(s). This
                  will mark them as invalid or not actionable. The content will remain visible.
                </>
              )}
              {pendingAction === 'hide' && (
                <div className="space-y-2">
                  <p>
                    You are about to hide <strong>{selectedFlagIds.length}</strong> content item(s).
                  </p>
                  <p className="text-destructive font-medium">
                    ⚠️ Warning: This will immediately hide the content from public view. This action
                    cannot be easily undone.
                  </p>
                </div>
              )}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel onClick={handleCancel}>Cancel</AlertDialogCancel>
            <AlertDialogAction
              onClick={handleConfirm}
              className={pendingAction === 'hide' ? 'bg-destructive hover:bg-destructive/90' : ''}
            >
              {pendingAction === 'resolve' && 'Resolve All'}
              {pendingAction === 'dismiss' && 'Dismiss All'}
              {pendingAction === 'hide' && 'Hide All Content'}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </>
  );
}
