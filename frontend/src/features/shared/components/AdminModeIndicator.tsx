/**
 * AdminModeIndicator Component
 *
 * Displays a persistent badge/notice when user has Admin or Moderator role.
 * Provides clear visual feedback about content creation restrictions.
 * Shows on all pages when authenticated with Admin/Moderator role.
 */
import { useAuth } from '@core/contexts/AuthContext';
import {
  useContentCreationAllowed,
  useContentCreationBlockedReason,
} from '@features/prompts/hooks/useContentCreationAllowed';
import { ShieldAlert } from '@shared/icons';

export function AdminModeIndicator() {
  const { user } = useAuth();
  const canCreateContent = useContentCreationAllowed();
  const blockedReason = useContentCreationBlockedReason();

  // Only show if user is authenticated and cannot create content (Admin/Moderator)
  if (!user || canCreateContent) {
    return null;
  }

  return (
    <div className="bg-amber-50 dark:bg-amber-950/20 border-b border-amber-200 dark:border-amber-800/30 py-2">
      <div className="container mx-auto px-4 flex items-center gap-2 text-sm">
        <ShieldAlert className="h-4 w-4 text-amber-600 dark:text-amber-500 flex-shrink-0" />
        <span className="text-amber-800 dark:text-amber-200">
          <strong>Admin Mode:</strong> {blockedReason}
        </span>
      </div>
    </div>
  );
}
