/**
 * VersionDetailModal Component
 * Displays detailed view of a specific prompt version
 * SPEC-029 Phase 9: Renders content according to original format
 */
import { usePromptVersion, useRestoreVersion } from '@features/prompts/hooks/usePromptVersions';
import { Check, Copy, Loader2, RotateCcw, X } from '@shared/icons';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@shared/ui/dialog';
import { formatDistanceToNow } from 'date-fns';
import { useState } from 'react';
import { PromptContentPreview } from './PromptContentPreview';
import { RestoreVersionDialog } from './RestoreVersionDialog';

interface VersionDetailModalProps {
  promptId: string;
  versionNumber: number;
  open: boolean;
  onClose: () => void;
  isOwner?: boolean;
}

export function VersionDetailModal({
  promptId,
  versionNumber,
  open,
  onClose,
  isOwner = false,
}: VersionDetailModalProps) {
  const { data: version, isLoading, isError } = usePromptVersion(promptId, versionNumber);
  const restoreMutation = useRestoreVersion(promptId);
  const [restoreDialogOpen, setRestoreDialogOpen] = useState(false);
  const [copied, setCopied] = useState(false);

  const formatTimestamp = (timestamp: string) => {
    try {
      return formatDistanceToNow(new Date(timestamp), { addSuffix: true });
    } catch {
      return new Date(timestamp).toLocaleDateString();
    }
  };

  const handleRestore = () => {
    restoreMutation.mutate(versionNumber, {
      onSuccess: () => {
        setRestoreDialogOpen(false);
        onClose();
      },
    });
  };

  const handleCopyPrompt = async () => {
    if (version?.promptText) {
      await navigator.clipboard.writeText(version.promptText);
      setCopied(true);
      setTimeout(() => setCopied(false), 2000);
    }
  };

  return (
    <>
      <Dialog open={open} onOpenChange={onClose}>
        <DialogContent className="max-w-3xl max-h-[80vh] overflow-y-auto">
          <DialogHeader>
            <DialogTitle>Version {versionNumber} Details</DialogTitle>
            <DialogDescription>View the content of this version snapshot</DialogDescription>
          </DialogHeader>

          {isLoading && (
            <div className="flex items-center justify-center py-12">
              <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
            </div>
          )}

          {isError && (
            <div className="rounded-md bg-destructive/10 p-4 text-sm text-destructive">
              <p className="font-medium">Error loading version details</p>
              <p className="mt-1 text-xs">This version may have been archived or deleted</p>
            </div>
          )}

          {version && (
            <div className="space-y-6">
              {/* Metadata */}
              <div className="flex items-center gap-6 rounded-lg bg-muted/50 p-4">
                <div className="flex items-center gap-2">
                  <span className="text-sm font-medium text-muted-foreground">Version:</span>
                  <Badge variant="outline">{version.versionNumber}</Badge>
                </div>
                <div className="h-4 w-px bg-border"></div>
                <div className="flex items-center gap-2">
                  <span className="text-sm font-medium text-muted-foreground">Created:</span>
                  <span className="text-sm">{formatTimestamp(version.createdAt)}</span>
                </div>
                {version.isArchived && (
                  <>
                    <div className="h-4 w-px bg-border"></div>
                    <Badge variant="secondary" className="text-xs">
                      Archived
                    </Badge>
                  </>
                )}
              </div>

              {/* Title */}
              <div>
                <h3 className="text-sm font-medium text-muted-foreground mb-2">Title</h3>
                <p className="text-lg font-medium">{version.title}</p>
              </div>

              {/* Description */}
              {version.description && (
                <div>
                  <h3 className="text-sm font-medium text-muted-foreground mb-2">Description</h3>
                  <p className="text-sm text-muted-foreground">{version.description}</p>
                </div>
              )}

              {/* Prompt Text */}
              <div>
                <div className="flex items-center justify-between mb-2">
                  <h3 className="text-sm font-medium text-muted-foreground">Prompt Text</h3>
                  <div className="flex items-center gap-2">
                    {version.contentFormat && (
                      <Badge variant="outline" className="text-xs">
                        {version.contentFormat}
                      </Badge>
                    )}
                    <Button variant="ghost" size="sm" onClick={handleCopyPrompt} className="h-8">
                      {copied ? (
                        <>
                          <Check className="h-4 w-4 mr-1" />
                          Copied!
                        </>
                      ) : (
                        <>
                          <Copy className="h-4 w-4 mr-1" />
                          Copy
                        </>
                      )}
                    </Button>
                  </div>
                </div>
                <PromptContentPreview
                  content={version.promptText}
                  contentFormat={version.contentFormat || 'PlainText'}
                />
              </div>

              {/* Metadata Tags */}
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {/* Prompt Type */}
                {version.promptType && (
                  <div>
                    <h3 className="text-sm font-medium text-muted-foreground mb-2">Type</h3>
                    <Badge variant="secondary">{version.promptType}</Badge>
                  </div>
                )}

                {/* Target Models */}
                {version.targetModels && version.targetModels.length > 0 && (
                  <div>
                    <h3 className="text-sm font-medium text-muted-foreground mb-2">
                      Target Models
                    </h3>
                    <div className="flex flex-wrap gap-2">
                      {version.targetModels.map((model) => (
                        <Badge key={model} variant="outline">
                          {model}
                        </Badge>
                      ))}
                    </div>
                  </div>
                )}

                {/* Languages */}
                {version.languages && version.languages.length > 0 && (
                  <div>
                    <h3 className="text-sm font-medium text-muted-foreground mb-2">Languages</h3>
                    <div className="flex flex-wrap gap-2">
                      {version.languages.map((lang) => (
                        <Badge key={lang} variant="outline">
                          {lang}
                        </Badge>
                      ))}
                    </div>
                  </div>
                )}

                {/* Use Case Tags */}
                {version.useCaseTags && version.useCaseTags.length > 0 && (
                  <div className="md:col-span-2">
                    <h3 className="text-sm font-medium text-muted-foreground mb-2">Tags</h3>
                    <div className="flex flex-wrap gap-2">
                      {version.useCaseTags.map((tag) => (
                        <Badge key={tag} variant="secondary">
                          {tag}
                        </Badge>
                      ))}
                    </div>
                  </div>
                )}
              </div>

              {/* Action Buttons */}
              <div className="flex justify-between pt-4 border-t">
                <div>
                  {isOwner && !version.isArchived && (
                    <Button
                      variant="default"
                      onClick={() => setRestoreDialogOpen(true)}
                      disabled={restoreMutation.isPending}
                    >
                      <RotateCcw className="mr-2 h-4 w-4" />
                      Restore This Version
                    </Button>
                  )}
                </div>
                <Button variant="outline" onClick={onClose}>
                  <X className="mr-2 h-4 w-4" />
                  Close
                </Button>
              </div>
            </div>
          )}
        </DialogContent>
      </Dialog>

      {/* Restore Confirmation Dialog */}
      <RestoreVersionDialog
        open={restoreDialogOpen}
        onOpenChange={setRestoreDialogOpen}
        versionNumber={versionNumber}
        onConfirm={handleRestore}
        isLoading={restoreMutation.isPending}
      />
    </>
  );
}
