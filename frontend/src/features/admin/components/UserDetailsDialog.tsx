/**
 * UserDetailsDialog Component
 * Dialog showing detailed user information and activity history
 */

import { adminApiV2 } from '@core/api/admin-v2';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@shared/ui/dialog';
import { Skeleton } from '@shared/ui/skeleton';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@shared/ui/tabs';
import { useQuery } from '@tanstack/react-query';
import { format } from 'date-fns';
import {
  AlertCircle,
  Ban,
  Calendar,
  CheckCircle,
  Clock,
  FileText,
  Mail,
  MessageSquare,
  Shield,
  ThumbsUp,
  Unlock,
  User,
} from '@shared/icons';

export interface UserDetailsDialogProps {
  /** Whether the dialog is open */
  open: boolean;
  /** Callback when open state changes */
  onOpenChange: (open: boolean) => void;
  /** User ID to show details for */
  userId: string;
  /** Current user ID (to prevent self-suspension) */
  currentUserId?: string;
  /** Callback to suspend user */
  onSuspend?: () => void;
  /** Callback to unsuspend user */
  onUnsuspend?: () => void;
}

/**
 * UserDetailsDialog - Modal showing user profile and activity
 */
export function UserDetailsDialog({
  open,
  onOpenChange,
  userId,
  currentUserId,
  onSuspend,
  onUnsuspend,
}: UserDetailsDialogProps) {
  // Fetch user details
  const {
    data: user,
    isLoading: isLoadingUser,
    error: userError,
  } = useQuery({
    queryKey: ['admin', 'users', userId],
    queryFn: () => adminApiV2.getUserDetails(userId),
    enabled: open && !!userId,
  });

  // Fetch user activity
  const {
    data: activity,
    isLoading: isLoadingActivity,
    error: activityError,
  } = useQuery({
    queryKey: ['admin', 'users', userId, 'activity'],
    queryFn: () => adminApiV2.getUserActivity(userId),
    enabled: open && !!userId,
  });

  const isLoading = isLoadingUser || isLoadingActivity;
  const error = userError || activityError;

  const isSelf = userId === currentUserId;
  const canSuspend = !isSelf && user && !user.isSuspended;
  const canUnsuspend = !isSelf && user && user.isSuspended;

  const formatDate = (date: string) => format(new Date(date), 'MMM dd, yyyy h:mm a');

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-[700px] max-h-[90vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>User Details</DialogTitle>
          <DialogDescription>
            View user profile, activity history, and moderation status
          </DialogDescription>
        </DialogHeader>

        {/* Loading State */}
        {isLoading && (
          <div className="space-y-4 py-4">
            <Skeleton className="h-20 w-full" />
            <Skeleton className="h-32 w-full" />
            <Skeleton className="h-48 w-full" />
          </div>
        )}

        {/* Error State */}
        {error && (
          <Alert variant="destructive">
            <AlertCircle className="h-4 w-4" />
            <AlertDescription>Failed to load user details. Please try again.</AlertDescription>
          </Alert>
        )}

        {/* Content */}
        {!isLoading && !error && user && (
          <div className="space-y-6">
            {/* User Header */}
            <div className="flex items-start justify-between">
              <div className="flex items-start gap-4">
                <div className="h-16 w-16 rounded-full bg-primary/10 flex items-center justify-center">
                  <User className="h-8 w-8 text-primary" />
                </div>
                <div>
                  <div className="flex items-center gap-2">
                    <h3 className="text-lg font-semibold">{user.userName || 'Unknown'}</h3>
                    {user.emailConfirmed && <CheckCircle className="h-4 w-4 text-green-600" />}
                  </div>
                  <div className="flex items-center gap-2 text-sm text-muted-foreground">
                    <Mail className="h-3 w-3" />
                    {user.email}
                  </div>
                  <div className="flex items-center gap-2 mt-2">
                    {user.roles.map((role) => (
                      <Badge
                        key={role}
                        variant={
                          role === 'Admin'
                            ? 'destructive'
                            : role === 'Moderator'
                              ? 'default'
                              : 'secondary'
                        }
                      >
                        <Shield className="h-3 w-3 mr-1" />
                        {role}
                      </Badge>
                    ))}
                    {user.isSuspended ? (
                      <Badge variant="outline" className="bg-red-500/10 border-red-500/20">
                        <Ban className="h-3 w-3 mr-1" />
                        Suspended
                      </Badge>
                    ) : (
                      <Badge variant="outline" className="bg-green-500/10 border-green-500/20">
                        <CheckCircle className="h-3 w-3 mr-1" />
                        Active
                      </Badge>
                    )}
                  </div>
                </div>
              </div>

              {/* Action Buttons */}
              <div className="flex gap-2">
                {canSuspend && onSuspend && (
                  <Button variant="destructive" size="sm" onClick={onSuspend}>
                    <Ban className="h-4 w-4 mr-1" />
                    Suspend
                  </Button>
                )}
                {canUnsuspend && onUnsuspend && (
                  <Button variant="outline" size="sm" onClick={onUnsuspend}>
                    <Unlock className="h-4 w-4 mr-1" />
                    Unsuspend
                  </Button>
                )}
              </div>
            </div>

            {/* Suspension Info */}
            {user.isSuspended && user.suspensionReason && (
              <Alert variant="destructive">
                <Ban className="h-4 w-4" />
                <AlertDescription>
                  <div className="font-medium">Suspended</div>
                  <div className="text-sm mt-1">
                    <strong>Reason:</strong> {user.suspensionReason}
                  </div>
                  {user.suspendedAt && (
                    <div className="text-sm mt-1">
                      <strong>Suspended On:</strong> {formatDate(user.suspendedAt)}
                    </div>
                  )}
                </AlertDescription>
              </Alert>
            )}

            {/* Tabs */}
            <Tabs defaultValue="overview">
              <TabsList className="grid w-full grid-cols-2">
                <TabsTrigger value="overview">Overview</TabsTrigger>
                <TabsTrigger value="activity">Activity</TabsTrigger>
              </TabsList>

              {/* Overview Tab */}
              <TabsContent value="overview" className="space-y-4">
                <div className="grid grid-cols-2 gap-4">
                  {/* Account Info */}
                  <Card>
                    <CardHeader className="pb-3">
                      <CardTitle className="text-sm flex items-center gap-2">
                        <Calendar className="h-4 w-4" />
                        Account Info
                      </CardTitle>
                    </CardHeader>
                    <CardContent className="space-y-2 text-sm">
                      <div>
                        <div className="text-muted-foreground">Joined</div>
                        <div className="font-medium">{formatDate(user.createdAt)}</div>
                      </div>
                      {user.lastLoginAt && (
                        <div>
                          <div className="text-muted-foreground">Last Login</div>
                          <div className="font-medium">{formatDate(user.lastLoginAt)}</div>
                        </div>
                      )}
                    </CardContent>
                  </Card>

                  {/* Stats */}
                  <Card>
                    <CardHeader className="pb-3">
                      <CardTitle className="text-sm flex items-center gap-2">
                        <FileText className="h-4 w-4" />
                        Statistics
                      </CardTitle>
                    </CardHeader>
                    <CardContent className="space-y-2 text-sm">
                      <div className="flex justify-between">
                        <span className="text-muted-foreground">Prompts</span>
                        <span className="font-medium">{activity?.prompts.length ?? 0}</span>
                      </div>
                      <div className="flex justify-between">
                        <span className="text-muted-foreground">Comments</span>
                        <span className="font-medium">{activity?.comments.length ?? 0}</span>
                      </div>
                      <div className="flex justify-between">
                        <span className="text-muted-foreground">Votes Cast</span>
                        <span className="font-medium">{activity?.votes.length ?? 0}</span>
                      </div>
                    </CardContent>
                  </Card>
                </div>
              </TabsContent>

              {/* Activity Tab */}
              <TabsContent value="activity" className="space-y-4">
                {activity && (
                  <>
                    {/* Recent Prompts */}
                    <Card>
                      <CardHeader>
                        <CardTitle className="text-sm flex items-center gap-2">
                          <FileText className="h-4 w-4" />
                          Recent Prompts ({activity.prompts.length})
                        </CardTitle>
                        <CardDescription>Latest prompts created by this user</CardDescription>
                      </CardHeader>
                      <CardContent>
                        {activity.prompts.length === 0 ? (
                          <p className="text-sm text-muted-foreground">No prompts yet</p>
                        ) : (
                          <div className="space-y-2">
                            {activity.prompts.slice(0, 5).map((prompt) => (
                              <div
                                key={prompt.promptId}
                                className="flex items-start justify-between p-2 rounded border"
                              >
                                <div className="flex-1">
                                  <div className="font-medium text-sm">{prompt.title}</div>
                                  <div className="text-xs text-muted-foreground flex items-center gap-2 mt-1">
                                    <Clock className="h-3 w-3" />
                                    {formatDate(prompt.createdAt)}
                                  </div>
                                </div>
                                <div className="flex items-center gap-4 text-xs text-muted-foreground">
                                  <span className="flex items-center gap-1">
                                    <ThumbsUp className="h-3 w-3" />
                                    {prompt.upvotes - prompt.downvotes}
                                  </span>
                                  <span className="flex items-center gap-1">
                                    <MessageSquare className="h-3 w-3" />
                                    {prompt.commentCount}
                                  </span>
                                </div>
                              </div>
                            ))}
                          </div>
                        )}
                      </CardContent>
                    </Card>

                    {/* Recent Comments */}
                    <Card>
                      <CardHeader>
                        <CardTitle className="text-sm flex items-center gap-2">
                          <MessageSquare className="h-4 w-4" />
                          Recent Comments ({activity.comments.length})
                        </CardTitle>
                        <CardDescription>Latest comments by this user</CardDescription>
                      </CardHeader>
                      <CardContent>
                        {activity.comments.length === 0 ? (
                          <p className="text-sm text-muted-foreground">No comments yet</p>
                        ) : (
                          <div className="space-y-2">
                            {activity.comments.slice(0, 5).map((comment) => (
                              <div key={comment.commentId} className="p-2 rounded border space-y-1">
                                <div className="text-sm">{comment.commentText}</div>
                                <div className="text-xs text-muted-foreground flex items-center gap-2">
                                  <Clock className="h-3 w-3" />
                                  {formatDate(comment.createdAt)}
                                  <span className="flex items-center gap-1">
                                    <ThumbsUp className="h-3 w-3" />
                                    {comment.upvotes - comment.downvotes}
                                  </span>
                                </div>
                              </div>
                            ))}
                          </div>
                        )}
                      </CardContent>
                    </Card>
                  </>
                )}
              </TabsContent>
            </Tabs>
          </div>
        )}
      </DialogContent>
    </Dialog>
  );
}
