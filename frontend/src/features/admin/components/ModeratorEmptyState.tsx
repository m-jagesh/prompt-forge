/**
 * ModeratorEmptyState Component
 * Empty state shown when no moderators exist in the system
 */

import { Button } from '@shared/ui/button';
import { Shield } from '@shared/icons';
import { useNavigate } from 'react-router-dom';

/**
 * ModeratorEmptyState - Displays when there are no moderators assigned
 *
 * Shows a friendly message with a call-to-action to navigate to user management
 * where admins can assign the moderator role to users.
 */
export function ModeratorEmptyState() {
  const navigate = useNavigate();

  const handleNavigateToUsers = () => {
    navigate('/admin/users');
  };

  return (
    <div className="flex flex-col items-center justify-center py-16 px-4 text-center">
      {/* Icon */}
      <div className="mb-6 rounded-full bg-muted/50 p-6">
        <Shield className="h-16 w-16 text-muted-foreground" />
      </div>

      {/* Heading */}
      <h3 className="text-2xl font-semibold mb-3">No Moderators Assigned</h3>

      {/* Description */}
      <p className="text-muted-foreground mb-2 max-w-md text-base">
        Moderators help review flagged content and keep the community safe.
      </p>
      <p className="text-muted-foreground mb-8 max-w-md text-sm">
        Assign your first moderator to get started with content moderation.
      </p>

      {/* Call to Action */}
      <Button onClick={handleNavigateToUsers} size="lg">
        <Shield className="mr-2 h-4 w-4" />
        Go to User Management
      </Button>

      {/* Additional Info */}
      <p className="text-xs text-muted-foreground mt-6 max-w-sm">
        In User Management, you can assign or remove the Moderator role from any user.
      </p>
    </div>
  );
}
