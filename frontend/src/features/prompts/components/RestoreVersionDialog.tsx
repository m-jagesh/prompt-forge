/**
 * RestoreVersionDialog Component
 * Confirmation dialog for restoring a previous version
 */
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
import { Loader2 } from '@shared/icons';

interface RestoreVersionDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  versionNumber: number;
  onConfirm: () => void;
  isLoading?: boolean;
}

export function RestoreVersionDialog({
  open,
  onOpenChange,
  versionNumber,
  onConfirm,
  isLoading = false,
}: RestoreVersionDialogProps) {
  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>Restore Version {versionNumber}?</AlertDialogTitle>
          <AlertDialogDescription className="space-y-2">
            <p>This will restore the prompt to the content from version {versionNumber}.</p>
            <p className="font-medium text-foreground">
              ⚠️ This creates a new version with the restored content. Your current content will be
              preserved as a version snapshot.
            </p>
            <p className="text-sm text-muted-foreground">
              This is a non-destructive operation - no data will be lost.
            </p>
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={isLoading}>Cancel</AlertDialogCancel>
          <AlertDialogAction
            onClick={(e) => {
              e.preventDefault();
              onConfirm();
            }}
            disabled={isLoading}
            className="bg-primary hover:bg-primary/90"
          >
            {isLoading ? (
              <>
                <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                Restoring...
              </>
            ) : (
              'Confirm Restore'
            )}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
