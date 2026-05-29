import { Badge } from '@shared/ui/badge';
import { ModerationAction } from '@shared/lib/api/admin';
import {
  CheckCircle,
  ExternalLink,
  Eye,
  EyeOff,
  MessageSquare,
  MessageSquareOff,
  UserCheck,
  UserX,
} from '@shared/icons';
import { Link } from 'react-router-dom';

interface RecentModerationActionsProps {
  actions: ModerationAction[];
  isLoading?: boolean;
}

const actionConfig = {
  hide_prompt: {
    icon: EyeOff,
    label: 'Hidden Prompt',
    color: 'text-red-600',
    badgeVariant: 'destructive' as const,
  },
  unhide_prompt: {
    icon: Eye,
    label: 'Unhidden Prompt',
    color: 'text-green-600',
    badgeVariant: 'default' as const,
  },
  hide_comment: {
    icon: MessageSquareOff,
    label: 'Hidden Comment',
    color: 'text-orange-600',
    badgeVariant: 'destructive' as const,
  },
  unhide_comment: {
    icon: MessageSquare,
    label: 'Unhidden Comment',
    color: 'text-green-600',
    badgeVariant: 'default' as const,
  },
  suspend_user: {
    icon: UserX,
    label: 'Suspended User',
    color: 'text-red-600',
    badgeVariant: 'destructive' as const,
  },
  unsuspend_user: {
    icon: UserCheck,
    label: 'Unsuspended User',
    color: 'text-green-600',
    badgeVariant: 'default' as const,
  },
  resolve_flag: {
    icon: CheckCircle,
    label: 'Resolved Flag',
    color: 'text-blue-600',
    badgeVariant: 'secondary' as const,
  },
};

export function RecentModerationActions({ actions, isLoading }: RecentModerationActionsProps) {
  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    const now = new Date();
    const diffMs = now.getTime() - date.getTime();
    const diffMins = Math.floor(diffMs / 60000);
    const diffHours = Math.floor(diffMs / 3600000);
    const diffDays = Math.floor(diffMs / 86400000);

    if (diffMins < 1) return 'Just now';
    if (diffMins < 60) return `${diffMins}m ago`;
    if (diffHours < 24) return `${diffHours}h ago`;
    if (diffDays < 7) return `${diffDays}d ago`;

    return date.toLocaleDateString('en-US', { month: 'short', day: 'numeric' });
  };

  if (isLoading) {
    return (
      <div className="space-y-3">
        {[1, 2, 3].map((i) => (
          <div key={i} className="flex items-start gap-3 p-3 border border-border rounded-lg">
            <div className="w-8 h-8 bg-muted rounded-lg animate-pulse" />
            <div className="flex-1 space-y-2">
              <div className="h-4 bg-muted rounded animate-pulse w-1/4" />
              <div className="h-4 bg-muted rounded animate-pulse w-3/4" />
              <div className="h-3 bg-muted rounded animate-pulse w-1/2" />
            </div>
          </div>
        ))}
      </div>
    );
  }

  if (actions.length === 0) {
    return (
      <div className="text-center py-8 border border-border rounded-lg">
        <CheckCircle className="h-12 w-12 text-muted-foreground mx-auto mb-3 opacity-50" />
        <p className="text-sm text-muted-foreground">No recent moderation actions</p>
        <p className="text-xs text-muted-foreground mt-1">
          Your moderation activity will appear here
        </p>
      </div>
    );
  }

  return (
    <div>
      <div className="flex items-center justify-between mb-4">
        <p className="text-sm text-muted-foreground">Your latest moderation activity</p>
        <Link
          to="/admin/audit-logs"
          className="text-sm text-primary hover:underline flex items-center gap-1"
        >
          View All
          <ExternalLink className="h-3 w-3" />
        </Link>
      </div>
      <div className="space-y-3">
        {actions.slice(0, 10).map((action) => {
          const config = actionConfig[action.actionType];
          const Icon = config.icon;

          return (
            <div
              key={action.id}
              className="flex items-start gap-3 p-3 border border-border rounded-lg hover:bg-accent/50 transition-colors"
            >
              <div className={`p-2 rounded-lg bg-accent ${config.color}`}>
                <Icon className="h-4 w-4" />
              </div>
              <div className="flex-1 min-w-0">
                <div className="flex items-start justify-between gap-2">
                  <div className="flex-1 min-w-0">
                    <Badge variant={config.badgeVariant} className="mb-1">
                      {config.label}
                    </Badge>
                    {action.targetTitle && (
                      <p className="text-sm font-medium text-foreground truncate">
                        {action.targetTitle}
                      </p>
                    )}
                    {action.reason && (
                      <p className="text-xs text-muted-foreground mt-1 line-clamp-2">
                        {action.reason}
                      </p>
                    )}
                  </div>
                  <span className="text-xs text-muted-foreground whitespace-nowrap">
                    {formatDate(action.performedAt)}
                  </span>
                </div>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
