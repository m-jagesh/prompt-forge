/**
 * FeedItem Component
 * Display individual moderation feed items
 */

import type { ModerationFeedItemDto } from '@core/api/moderation-v2';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardHeader } from '@shared/ui/card';
import { Checkbox } from '@shared/ui/checkbox';
import { format } from 'date-fns';
import {
  AlertCircle,
  Ban,
  CheckCircle,
  Clock,
  Eye,
  EyeOff,
  FileText,
  Flag,
  MessageSquare,
  Shield,
  User,
} from '@shared/icons';

export interface FeedItemProps {
  /** Feed item to display */
  item: ModerationFeedItemDto;
  /** Whether item is selected for bulk action */
  isSelected?: boolean;
  /** Callback when item selection changes */
  onSelectionChange?: (itemId: string, selected: boolean) => void;
  /** Callback when viewing item details */
  onViewDetails?: (item: ModerationFeedItemDto) => void;
  /** Callback for resolve action */
  onResolve?: (item: ModerationFeedItemDto) => void;
  /** Callback for dismiss action */
  onDismiss?: (item: ModerationFeedItemDto) => void;
  /** Callback for hide content action */
  onHideContent?: (item: ModerationFeedItemDto) => void;
  /** Whether actions are disabled */
  isLoading?: boolean;
}

/**
 * FeedItem - Display a single moderation feed item
 */
export function FeedItem({
  item,
  isSelected = false,
  onSelectionChange,
  onViewDetails,
  onResolve,
  onDismiss,
  onHideContent,
  isLoading = false,
}: FeedItemProps) {
  // Get type icon
  const getTypeIcon = () => {
    if (item.type === 'flag') return <Flag className="h-4 w-4" />;
    if (item.type === 'hidden_content') return <EyeOff className="h-4 w-4" />;
    if (item.type === 'action') return <Shield className="h-4 w-4" />;
    return <AlertCircle className="h-4 w-4" />;
  };

  // Get status badge variant
  const getStatusVariant = () => {
    if (item.status === 'pending') return 'default';
    if (item.status === 'resolved') return 'secondary';
    if (item.status === 'dismissed') return 'outline';
    if (item.status === 'hidden') return 'destructive';
    return 'secondary';
  };

  // Get status color
  const getStatusColor = () => {
    if (item.status === 'pending') return 'text-yellow-600 bg-yellow-500/10';
    if (item.status === 'resolved') return 'text-green-600 bg-green-500/10';
    if (item.status === 'dismissed') return 'text-gray-600 bg-gray-500/10';
    if (item.status === 'hidden') return 'text-red-600 bg-red-500/10';
    return 'text-gray-600 bg-gray-500/10';
  };

  // Get priority badge
  const getPriorityBadge = () => {
    if (item.priority >= 8) {
      return (
        <Badge variant="destructive" className="gap-1">
          <AlertCircle className="h-3 w-3" />
          Critical
        </Badge>
      );
    }
    if (item.priority >= 6) {
      return (
        <Badge className="bg-orange-500 hover:bg-orange-600 gap-1">
          <AlertCircle className="h-3 w-3" />
          High
        </Badge>
      );
    }
    if (item.priority >= 4) {
      return (
        <Badge variant="default" className="gap-1">
          <AlertCircle className="h-3 w-3" />
          Medium
        </Badge>
      );
    }
    return (
      <Badge variant="secondary" className="gap-1">
        <AlertCircle className="h-3 w-3" />
        Low
      </Badge>
    );
  };

  // Can perform actions (only for flags with pending status)
  const canPerformActions = item.type === 'flag' && item.status === 'pending';

  return (
    <Card className={`transition-colors ${isSelected ? 'border-primary bg-primary/5' : ''}`}>
      <CardHeader className="pb-3">
        <div className="flex items-start gap-3">
          {/* Selection Checkbox */}
          {canPerformActions && onSelectionChange && (
            <Checkbox
              checked={isSelected}
              onCheckedChange={(checked) => onSelectionChange(item.id, checked as boolean)}
              disabled={isLoading}
              className="mt-1"
            />
          )}

          {/* Content */}
          <div className="flex-1 space-y-2">
            {/* Header Row */}
            <div className="flex items-start justify-between gap-4">
              <div className="flex items-center gap-2 flex-wrap">
                {/* Type Badge */}
                <Badge variant="outline" className="gap-1">
                  {getTypeIcon()}
                  {item.type.replace('_', ' ')}
                </Badge>

                {/* Content Type */}
                <Badge variant="outline" className="gap-1">
                  {item.contentType === 'prompt' ? (
                    <FileText className="h-3 w-3" />
                  ) : (
                    <MessageSquare className="h-3 w-3" />
                  )}
                  {item.contentType}
                </Badge>

                {/* Priority */}
                {item.type === 'flag' && getPriorityBadge()}

                {/* Status */}
                <Badge variant={getStatusVariant()} className={getStatusColor()}>
                  {item.status}
                </Badge>
              </div>

              {/* Timestamp */}
              <div className="flex items-center gap-1 text-xs text-muted-foreground whitespace-nowrap">
                <Clock className="h-3 w-3" />
                {format(new Date(item.createdAt), 'MMM dd, yyyy h:mm a')}
              </div>
            </div>

            {/* Content Title */}
            <div>
              <h3 className="font-medium text-sm line-clamp-2">
                {item.contentTitle || 'Untitled Content'}
              </h3>
            </div>

            {/* Reason */}
            {item.reason && (
              <div className="flex items-start gap-2 text-sm">
                <span className="font-medium text-muted-foreground">Reason:</span>
                <span>{item.reason}</span>
              </div>
            )}

            {/* Notes */}
            {item.notes && (
              <div className="flex items-start gap-2 text-sm text-muted-foreground">
                <span className="font-medium">Notes:</span>
                <span className="line-clamp-2">{item.notes}</span>
              </div>
            )}

            {/* Metadata Row */}
            <div className="flex items-center gap-4 text-xs text-muted-foreground">
              {item.submittedByUserId && (
                <div className="flex items-center gap-1">
                  <User className="h-3 w-3" />
                  Reporter: {item.submittedByUserId.slice(0, 8)}...
                </div>
              )}
              {item.moderatorId && (
                <div className="flex items-center gap-1">
                  <Shield className="h-3 w-3" />
                  Moderator: {item.moderatorId.slice(0, 8)}...
                </div>
              )}
              {item.updatedAt && (
                <div className="flex items-center gap-1">
                  <Clock className="h-3 w-3" />
                  Updated: {format(new Date(item.updatedAt), 'MMM dd, h:mm a')}
                </div>
              )}
            </div>
          </div>
        </div>
      </CardHeader>

      {/* Actions */}
      {(canPerformActions || onViewDetails) && (
        <CardContent className="pt-0">
          <div className="flex items-center gap-2">
            {/* View Details */}
            {onViewDetails && (
              <Button
                variant="outline"
                size="sm"
                onClick={() => onViewDetails(item)}
                disabled={isLoading}
                className="gap-1"
              >
                <Eye className="h-4 w-4" />
                View Details
              </Button>
            )}

            {/* Action Buttons (only for pending flags) */}
            {canPerformActions && (
              <>
                {onResolve && (
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => onResolve(item)}
                    disabled={isLoading}
                    className="gap-1"
                  >
                    <CheckCircle className="h-4 w-4" />
                    Resolve
                  </Button>
                )}

                {onDismiss && (
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => onDismiss(item)}
                    disabled={isLoading}
                    className="gap-1"
                  >
                    <Eye className="h-4 w-4" />
                    Dismiss
                  </Button>
                )}

                {onHideContent && (
                  <Button
                    variant="destructive"
                    size="sm"
                    onClick={() => onHideContent(item)}
                    disabled={isLoading}
                    className="gap-1"
                  >
                    <Ban className="h-4 w-4" />
                    Hide Content
                  </Button>
                )}
              </>
            )}
          </div>
        </CardContent>
      )}
    </Card>
  );
}
