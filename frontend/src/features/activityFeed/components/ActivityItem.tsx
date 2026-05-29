/**
 * ActivityItem Component
 * FEATURE_026: Display a single activity feed item
 */

import type { ActivityFeedItem } from '@core/api/activityFeed';
import { Avatar } from '@features/users/components/Avatar';
import { Award, FileText, MessageSquare } from '@shared/icons';
import { formatDistanceToNow } from '@shared/lib/utils';
import { Link } from 'react-router-dom';

interface ActivityItemProps {
  activity: ActivityFeedItem;
}

/**
 * Get activity icon based on type
 */
function getActivityIcon(activityType: string) {
  switch (activityType) {
    case 'PromptCreated':
      return <FileText className="h-5 w-5 text-primary" />;
    case 'CommentPosted':
      return <MessageSquare className="h-5 w-5 text-blue-500" />;
    case 'BadgeEarned':
      return <Award className="h-5 w-5 text-yellow-500" />;
    default:
      return <FileText className="h-5 w-5 text-muted-foreground" />;
  }
}

/**
 * Get activity description text
 */
function getActivityDescription(activity: ActivityFeedItem): string {
  switch (activity.activityType) {
    case 'PromptCreated':
      return 'posted a new prompt';
    case 'CommentPosted':
      return 'commented on a prompt';
    case 'BadgeEarned':
      return 'earned a badge';
    default:
      return 'performed an activity';
  }
}

/**
 * Get link to the activity content
 */
function getActivityLink(activity: ActivityFeedItem): string {
  switch (activity.activityType) {
    case 'PromptCreated':
      return `/prompts/${activity.targetId}`;
    case 'CommentPosted':
      return `/prompts/${activity.targetId}`;
    case 'BadgeEarned':
      return `/users/${activity.username}`;
    default:
      return `/users/${activity.username}`;
  }
}

export function ActivityItem({ activity }: ActivityItemProps) {
  const displayName = activity.displayName || activity.username;
  const description = getActivityDescription(activity);
  const link = getActivityLink(activity);
  const icon = getActivityIcon(activity.activityType);

  return (
    <Link
      to={link}
      className="block p-4 rounded-lg border bg-card hover:bg-accent transition-colors"
    >
      <div className="flex items-start gap-3">
        {/* Activity Icon */}
        <div className="flex-shrink-0 mt-1">{icon}</div>

        <div className="flex-1 min-w-0">
          <div className="flex items-center gap-2 mb-1">
            {/* User Avatar */}
            <Avatar src={null} fallbackText={displayName} size="sm" />

            {/* User Name and Action */}
            <div className="flex items-center gap-1 flex-wrap">
              <Link
                to={`/users/${activity.username}`}
                className="font-semibold hover:underline"
                onClick={(e) => e.stopPropagation()}
              >
                {displayName}
              </Link>
              <span className="text-muted-foreground text-sm">{description}</span>
            </div>
          </div>

          {/* Content Preview */}
          {activity.content && (
            <p className="text-sm text-muted-foreground line-clamp-2 mt-1">{activity.content}</p>
          )}

          {/* Timestamp */}
          <time className="text-xs text-muted-foreground mt-2 block">
            {formatDistanceToNow(new Date(activity.createdAt))}
          </time>
        </div>
      </div>
    </Link>
  );
}
