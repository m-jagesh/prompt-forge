import type { ActivityFeedItem } from '@core/api/activity-feed';
import { Badge } from '@shared/ui/badge';
import { Card, CardContent } from '@shared/ui/card';
import { formatDistanceToNow } from 'date-fns';
import { Award, Edit, FileText, MessageSquare, ThumbsUp, UserPlus } from '@shared/icons';
import { Link } from 'react-router-dom';

interface ActivityItemProps {
  activity: ActivityFeedItem;
}

/**
 * Single activity item in the feed
 * FEATURE_026: Activity feed
 */
export function ActivityItem({ activity }: ActivityItemProps) {
  const icon = getActivityIcon(activity.activityType);
  const { message, link } = getActivityMessage(activity);
  const displayName = activity.displayName || activity.username;

  return (
    <Card>
      <CardContent className="pt-6">
        <div className="flex items-start gap-3">
          <div className="flex-shrink-0">
            <div className="h-10 w-10 rounded-full bg-primary/10 flex items-center justify-center">
              {icon}
            </div>
          </div>

          <div className="flex-1 min-w-0">
            <div className="flex items-center gap-2 mb-1">
              <Link to={`/users/${activity.username}`} className="font-semibold hover:underline">
                {displayName}
              </Link>
              <Badge variant="secondary" className="text-xs">
                {getActivityTypeLabel(activity.activityType)}
              </Badge>
            </div>

            <p className="text-sm text-muted-foreground mb-2">{message}</p>

            {link && (
              <Link
                to={link}
                className="text-sm text-primary hover:underline inline-flex items-center gap-1"
              >
                View →
              </Link>
            )}

            <div className="text-xs text-muted-foreground mt-2">
              {formatDistanceToNow(new Date(activity.createdAt), { addSuffix: true })}
            </div>
          </div>
        </div>
      </CardContent>
    </Card>
  );
}

function getActivityIcon(activityType: string) {
  const iconClass = 'h-5 w-5 text-primary';

  switch (activityType) {
    case 'PromptCreated':
    case 'PromptEdited':
      return <FileText className={iconClass} />;
    case 'CommentPosted':
    case 'CommentEdited':
      return <MessageSquare className={iconClass} />;
    case 'BadgeEarned':
      return <Award className={iconClass} />;
    case 'PromptUpvoted':
    case 'CommentUpvoted':
      return <ThumbsUp className={iconClass} />;
    case 'UserFollowed':
      return <UserPlus className={iconClass} />;
    default:
      return <Edit className={iconClass} />;
  }
}

function getActivityTypeLabel(activityType: string): string {
  switch (activityType) {
    case 'PromptCreated':
      return 'Created Prompt';
    case 'CommentPosted':
      return 'Posted Comment';
    case 'BadgeEarned':
      return 'Earned Badge';
    case 'PromptUpvoted':
      return 'Upvoted Prompt';
    case 'CommentUpvoted':
      return 'Upvoted Comment';
    case 'UserFollowed':
      return 'Followed User';
    case 'PromptEdited':
      return 'Edited Prompt';
    case 'CommentEdited':
      return 'Edited Comment';
    default:
      return activityType;
  }
}

function getActivityMessage(activity: ActivityFeedItem): { message: string; link?: string } {
  let content: any = {};
  try {
    if (activity.content) {
      content = JSON.parse(activity.content);
    }
  } catch {
    // Ignore parse errors
  }

  switch (activity.activityType) {
    case 'PromptCreated':
      return {
        message: `created a new prompt: "${content.title || 'Untitled'}"`,
        link: activity.targetId ? `/prompts/${activity.targetId}` : undefined,
      };
    case 'CommentPosted':
      return {
        message: `posted a comment on a prompt`,
        link: activity.targetId ? `/prompts/${content.promptId || activity.targetId}` : undefined,
      };
    case 'BadgeEarned':
      return {
        message: `earned the "${content.badgeName || 'Achievement'}" badge`,
        link: `/users/${activity.username}`,
      };
    case 'PromptUpvoted':
      return {
        message: `upvoted a prompt`,
        link: activity.targetId ? `/prompts/${activity.targetId}` : undefined,
      };
    case 'UserFollowed':
      return {
        message: `started following ${content.followedUsername || 'a user'}`,
        link: content.followedUsername ? `/users/${content.followedUsername}` : undefined,
      };
    default:
      return {
        message: `performed an activity`,
      };
  }
}
