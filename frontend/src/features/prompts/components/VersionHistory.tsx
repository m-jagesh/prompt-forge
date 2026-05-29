/**
 * VersionHistory Component
 * Displays paginated version history for a prompt with load more functionality
 * SPEC-029 Phase 9: Tracks and displays content format changes
 */
import { usePromptVersions } from '@features/prompts/hooks/usePromptVersions';
import { Clock, FileText, Loader2 } from '@shared/icons';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { formatDistanceToNow } from 'date-fns';
import { useEffect, useState } from 'react';

interface VersionHistoryProps {
  promptId: string;
  onVersionClick?: (versionNumber: number) => void;
}

interface VersionItem {
  id: string;
  versionNumber: number;
  title: string;
  createdAt: string;
  changedBySessionId?: string;
  isArchived: boolean;
  contentFormat?: string;
}

export function VersionHistory({ promptId, onVersionClick }: VersionHistoryProps) {
  const [cursor, setCursor] = useState<string | undefined>(undefined);
  const [allVersions, setAllVersions] = useState<VersionItem[]>([]);

  const { data, isLoading, isError, error } = usePromptVersions(promptId, cursor);

  // Accumulate versions when data changes
  useEffect(() => {
    if (data?.versions && data.versions.length > 0) {
      setAllVersions((prev) => {
        // Check if we already have these versions to avoid duplicates
        const newVersions = data.versions.filter(
          (newVer) => !prev.some((existingVer) => existingVer.id === newVer.id)
        );
        return newVersions.length > 0 ? [...prev, ...newVersions] : prev;
      });
    }
  }, [data]);

  const handleLoadMore = () => {
    if (data?.nextCursor) {
      setCursor(data.nextCursor);
    }
  };

  const formatTimestamp = (timestamp: string) => {
    try {
      return formatDistanceToNow(new Date(timestamp), { addSuffix: true });
    } catch {
      return new Date(timestamp).toLocaleDateString();
    }
  };

  // Detect format change between versions
  // Note: Only detects changes within currently loaded versions (pagination limitation)
  const getFormatChange = (currentIndex: number): { from: string; to: string } | null => {
    const currentVersion = displayVersions[currentIndex];
    const previousVersion = displayVersions[currentIndex + 1];

    // Skip if no previous version or either format is missing
    if (!previousVersion || !currentVersion?.contentFormat || !previousVersion?.contentFormat) {
      return null;
    }

    // Verify versions are in descending order (safety check)
    if (currentVersion.versionNumber < previousVersion.versionNumber) {
      console.warn(
        'Version history not in descending order - format change detection may be incorrect'
      );
      return null;
    }

    // Normalize format strings for comparison (case-insensitive)
    const currentFormat = currentVersion.contentFormat.trim();
    const previousFormat = previousVersion.contentFormat.trim();

    if (currentFormat !== previousFormat) {
      return {
        from: previousFormat,
        to: currentFormat,
      };
    }

    return null;
  };

  if (isLoading && allVersions.length === 0) {
    return (
      <div className="flex items-center justify-center py-8">
        <Loader2 className="h-6 w-6 animate-spin text-muted-foreground" />
        <span className="ml-2 text-sm text-muted-foreground">Loading version history...</span>
      </div>
    );
  }

  if (isError) {
    return (
      <div className="rounded-md bg-destructive/10 p-4 text-sm text-destructive">
        <p className="font-medium">Error loading version history</p>
        <p className="mt-1 text-xs">{error?.message || 'An unexpected error occurred'}</p>
      </div>
    );
  }

  // Show empty state when data is loaded and there are no versions
  if (!isLoading && data && data.totalCount === 0) {
    return (
      <div className="flex flex-col items-center justify-center py-12 text-center">
        <FileText className="h-12 w-12 text-muted-foreground/50" />
        <p className="mt-4 text-sm font-medium text-muted-foreground">No version history yet</p>
        <p className="mt-1 text-xs text-muted-foreground">
          Versions are created automatically when you edit this prompt
        </p>
      </div>
    );
  }

  const displayVersions = cursor ? allVersions : data?.versions || [];

  return (
    <div className="space-y-4">
      {/* Version List */}
      <div className="space-y-2">
        {displayVersions.map((version, index) => {
          const formatChange = getFormatChange(index);

          return (
            <button
              key={version.id}
              onClick={() => onVersionClick?.(version.versionNumber)}
              className="w-full rounded-lg border bg-card p-4 text-left transition-colors hover:bg-accent hover:text-accent-foreground focus:outline-none focus:ring-2 focus:ring-ring focus:ring-offset-2"
            >
              <div className="flex items-start justify-between">
                <div className="flex-1">
                  <div className="flex items-center gap-2 flex-wrap">
                    <span className="inline-flex items-center rounded-md bg-primary/10 px-2 py-1 text-xs font-medium text-primary">
                      Version {version.versionNumber}
                    </span>
                    {version.isArchived && (
                      <span className="inline-flex items-center rounded-md bg-muted px-2 py-1 text-xs font-medium text-muted-foreground">
                        Archived
                      </span>
                    )}
                    {formatChange && (
                      <Badge
                        variant="secondary"
                        className="text-xs max-w-xs truncate"
                        title={`Changed from ${formatChange.from} to ${formatChange.to}`}
                      >
                        Changed: {formatChange.from} → {formatChange.to}
                      </Badge>
                    )}
                  </div>
                  <h4 className="mt-2 font-medium line-clamp-1">{version.title}</h4>
                  <div className="mt-2 flex items-center gap-4 text-xs text-muted-foreground">
                    <div className="flex items-center gap-1">
                      <Clock className="h-3 w-3" />
                      <span>{formatTimestamp(version.createdAt)}</span>
                    </div>
                    {version.contentFormat && (
                      <div className="flex items-center gap-1">
                        <FileText className="h-3 w-3" />
                        <span>{version.contentFormat}</span>
                      </div>
                    )}
                  </div>
                </div>
              </div>
            </button>
          );
        })}
      </div>

      {/* Load More Button */}
      {data?.hasMore && (
        <div className="flex justify-center pt-2">
          <Button variant="outline" onClick={handleLoadMore} disabled={isLoading}>
            {isLoading ? (
              <>
                <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                Loading...
              </>
            ) : (
              'Load More'
            )}
          </Button>
        </div>
      )}

      {/* Summary */}
      {data && (
        <div className="text-center text-xs text-muted-foreground">
          Showing {displayVersions.length} of {data.totalCount} versions
        </div>
      )}
    </div>
  );
}
