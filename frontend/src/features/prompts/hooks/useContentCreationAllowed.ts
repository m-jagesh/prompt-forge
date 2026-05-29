import { useAuth } from '@core/contexts/AuthContext';
import { logger } from '@core/utils/logger';
import { useMemo } from 'react';

export interface ContentCreationStatus {
  allowed: boolean;
  blockedReason: string | null;
}

/**
 * Hook to determine if the current user is allowed to create content (prompts, comments, ratings, votes).
 *
 * Returns false if:
 * - User is not authenticated (anonymous users cannot create content)
 * - User has Admin or Moderator role (blocked per VERSION_1_3.md)
 *
 * Returns true for authenticated regular users without Admin/Moderator roles.
 *
 * @returns {ContentCreationStatus} Object with allowed flag and blockedReason
 *
 * @example
 * ```tsx
 * const { allowed, blockedReason } = useContentCreation();
 *
 * if (!allowed) {
 *   return <p>{blockedReason}</p>;
 * }
 *
 * return <CreatePromptButton />;
 * ```
 */
export function useContentCreation(): ContentCreationStatus {
  const { user, isAuthenticated } = useAuth();

  return useMemo(() => {
    // Anonymous users cannot create content - authentication required
    if (!isAuthenticated || !user) {
      return { allowed: false, blockedReason: 'You must be signed in to create content.' };
    }

    // Defensive: Handle missing or invalid roles array
    if (user.roles !== null && user.roles !== undefined && !Array.isArray(user.roles)) {
      logger.warn('User roles is not an array', { userId: user.id, rolesType: typeof user.roles });
    }
    const roles = Array.isArray(user.roles) ? user.roles : [];

    // Normalize role strings (trim whitespace, case-insensitive comparison)
    const normalizedRoles = roles.map((role) => {
      if (typeof role !== 'string') {
        logger.warn('Non-string role detected', { userId: user.id, role, roleType: typeof role });
        return '';
      }
      return role.trim().toLowerCase();
    });

    // Check if user has Admin or Moderator role (case-insensitive)
    // Note: These role names must match backend configuration
    const hasAdminRole = normalizedRoles.includes('admin');
    const hasModeratorRole = normalizedRoles.includes('moderator');

    // Block if user has Admin OR Moderator role
    if (hasAdminRole || hasModeratorRole) {
      return {
        allowed: false,
        blockedReason:
          'Admins and Moderators cannot create content. Please use a separate user account.',
      };
    }

    // Allow all other authenticated users
    return { allowed: true, blockedReason: null };
  }, [user, isAuthenticated]);
}

/**
 * @deprecated Use useContentCreation() instead
 */
export function useContentCreationAllowed(): boolean {
  return useContentCreation().allowed;
}

/**
 * @deprecated Use useContentCreation() instead
 */
export function useContentCreationBlockedReason(): string | null {
  return useContentCreation().blockedReason;
}
