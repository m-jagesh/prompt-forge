/**
 * NotificationPreferencesPanel Component
 * Allows users to configure their email notification settings
 */
import type { UpdateNotificationPreferencesRequest } from '@core/api/notifications';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import { Label } from '@shared/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { Switch } from '@shared/ui/switch';
import { AlertTriangle, Bell, Info, Loader2, Mail, Newspaper } from '@shared/icons';
import { useEffect, useState } from 'react';
import {
  useNotificationPreferences,
  useUpdateNotificationPreferences,
} from '../hooks/useNotificationPreferences';

export function NotificationPreferencesPanel() {
  const { data: preferences, isLoading, error } = useNotificationPreferences();
  const updateMutation = useUpdateNotificationPreferences();

  // Local state for form
  const [formData, setFormData] = useState<Partial<UpdateNotificationPreferencesRequest>>({});

  // Initialize form data when preferences load
  useEffect(() => {
    if (preferences) {
      setFormData({
        commentsEnabled: preferences.commentsEnabled,
        commentsFrequency: preferences.commentsFrequency,
        votesEnabled: preferences.votesEnabled,
        votesFrequency: preferences.votesFrequency,
        digestsEnabled: preferences.digestsEnabled,
        digestsFrequency: preferences.digestsFrequency,
        systemEnabled: preferences.systemEnabled,
        unsubscribedAll: preferences.unsubscribedAll,
        version: preferences.version,
      });
    }
  }, [preferences]);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (formData.version !== undefined) {
      updateMutation.mutate(formData as UpdateNotificationPreferencesRequest);
    }
  };

  const hasChanges =
    preferences &&
    JSON.stringify({
      commentsEnabled: preferences.commentsEnabled,
      commentsFrequency: preferences.commentsFrequency,
      votesEnabled: preferences.votesEnabled,
      votesFrequency: preferences.votesFrequency,
      digestsEnabled: preferences.digestsEnabled,
      digestsFrequency: preferences.digestsFrequency,
      systemEnabled: preferences.systemEnabled,
      unsubscribedAll: preferences.unsubscribedAll,
    }) !==
      JSON.stringify({
        commentsEnabled: formData.commentsEnabled,
        commentsFrequency: formData.commentsFrequency,
        votesEnabled: formData.votesEnabled,
        votesFrequency: formData.votesFrequency,
        digestsEnabled: formData.digestsEnabled,
        digestsFrequency: formData.digestsFrequency,
        systemEnabled: formData.systemEnabled,
        unsubscribedAll: formData.unsubscribedAll,
      });

  if (isLoading) {
    return (
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Bell className="h-5 w-5" />
            Email Notifications
          </CardTitle>
        </CardHeader>
        <CardContent>
          <div className="flex items-center justify-center py-8">
            <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
          </div>
        </CardContent>
      </Card>
    );
  }

  if (error) {
    return (
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Bell className="h-5 w-5" />
            Email Notifications
          </CardTitle>
        </CardHeader>
        <CardContent>
          <Alert variant="destructive">
            <AlertTriangle className="h-4 w-4" />
            <AlertDescription>
              Failed to load notification preferences. Please try again later.
            </AlertDescription>
          </Alert>
        </CardContent>
      </Card>
    );
  }

  return (
    <Card>
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <Bell className="h-5 w-5" />
          Email Notifications
        </CardTitle>
        <CardDescription>
          Control when and how you receive email notifications about activity on your prompts.
        </CardDescription>
      </CardHeader>
      <CardContent>
        <form onSubmit={handleSubmit} className="space-y-6">
          {/* Global Unsubscribe */}
          <div className="flex items-center justify-between rounded-lg border p-4">
            <div className="space-y-0.5">
              <Label className="text-base font-semibold">Unsubscribe from All</Label>
              <p className="text-sm text-muted-foreground">
                Stop all non-critical email notifications (moderation emails will still be sent)
              </p>
            </div>
            <Switch
              checked={formData.unsubscribedAll ?? false}
              onCheckedChange={(checked) => setFormData({ ...formData, unsubscribedAll: checked })}
            />
          </div>

          {/* Comments Notifications */}
          <div className="space-y-3">
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                <Mail className="h-4 w-4 text-muted-foreground" />
                <Label htmlFor="comments-enabled" className="text-base font-semibold">
                  Comment Notifications
                </Label>
              </div>
              <Switch
                id="comments-enabled"
                checked={formData.commentsEnabled ?? false}
                onCheckedChange={(checked) =>
                  setFormData({ ...formData, commentsEnabled: checked })
                }
                disabled={formData.unsubscribedAll}
              />
            </div>
            <p className="text-sm text-muted-foreground">
              Get notified when someone comments on your prompts
            </p>
            {formData.commentsEnabled && !formData.unsubscribedAll && (
              <div className="ml-6 space-y-2">
                <Label htmlFor="comments-frequency" className="text-sm">
                  Frequency
                </Label>
                <Select
                  value={formData.commentsFrequency}
                  onValueChange={(value) => setFormData({ ...formData, commentsFrequency: value })}
                >
                  <SelectTrigger id="comments-frequency" className="w-[200px]">
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="Immediate">Immediately</SelectItem>
                    <SelectItem value="Daily">Daily digest</SelectItem>
                    <SelectItem value="Weekly">Weekly digest</SelectItem>
                    <SelectItem value="Disabled">Disabled</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            )}
          </div>

          {/* Votes Notifications */}
          <div className="space-y-3">
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                <Mail className="h-4 w-4 text-muted-foreground" />
                <Label htmlFor="votes-enabled" className="text-base font-semibold">
                  Vote Milestone Notifications
                </Label>
              </div>
              <Switch
                id="votes-enabled"
                checked={formData.votesEnabled ?? false}
                onCheckedChange={(checked) => setFormData({ ...formData, votesEnabled: checked })}
                disabled={formData.unsubscribedAll}
              />
            </div>
            <p className="text-sm text-muted-foreground">
              Get notified when your prompts reach upvote milestones (5, 25, 100, 500)
            </p>
            {formData.votesEnabled && !formData.unsubscribedAll && (
              <div className="ml-6 space-y-2">
                <Label htmlFor="votes-frequency" className="text-sm">
                  Frequency
                </Label>
                <Select
                  value={formData.votesFrequency}
                  onValueChange={(value) => setFormData({ ...formData, votesFrequency: value })}
                >
                  <SelectTrigger id="votes-frequency" className="w-[200px]">
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="Immediate">Immediately</SelectItem>
                    <SelectItem value="Daily">Daily digest</SelectItem>
                    <SelectItem value="Weekly">Weekly digest</SelectItem>
                    <SelectItem value="Disabled">Disabled</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            )}
          </div>

          {/* Moderation Notifications (Always Enabled) */}
          <div className="space-y-3 rounded-lg border border-orange-200 bg-orange-50 p-4 dark:border-orange-800 dark:bg-orange-950">
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                <AlertTriangle className="h-4 w-4 text-orange-600 dark:text-orange-400" />
                <Label className="text-base font-semibold">Moderation Notifications</Label>
              </div>
              <Switch checked={true} disabled={true} />
            </div>
            <p className="text-sm text-muted-foreground">
              Critical notifications about content moderation (always enabled and sent immediately)
            </p>
          </div>

          {/* Digest Notifications */}
          <div className="space-y-3">
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                <Newspaper className="h-4 w-4 text-muted-foreground" />
                <Label htmlFor="digests-enabled" className="text-base font-semibold">
                  Activity Digests
                </Label>
              </div>
              <Switch
                id="digests-enabled"
                checked={formData.digestsEnabled ?? false}
                onCheckedChange={(checked) => setFormData({ ...formData, digestsEnabled: checked })}
                disabled={formData.unsubscribedAll}
              />
            </div>
            <p className="text-sm text-muted-foreground">
              Periodic summaries of activity across all your prompts
            </p>
            {formData.digestsEnabled && !formData.unsubscribedAll && (
              <div className="ml-6 space-y-2">
                <Label htmlFor="digests-frequency" className="text-sm">
                  Frequency
                </Label>
                <Select
                  value={formData.digestsFrequency}
                  onValueChange={(value) => setFormData({ ...formData, digestsFrequency: value })}
                >
                  <SelectTrigger id="digests-frequency" className="w-[200px]">
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="Daily">Daily</SelectItem>
                    <SelectItem value="Weekly">Weekly</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            )}
          </div>

          {/* System Notifications */}
          <div className="space-y-3">
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                <Info className="h-4 w-4 text-muted-foreground" />
                <Label htmlFor="system-enabled" className="text-base font-semibold">
                  System Announcements
                </Label>
              </div>
              <Switch
                id="system-enabled"
                checked={formData.systemEnabled ?? false}
                onCheckedChange={(checked) => setFormData({ ...formData, systemEnabled: checked })}
                disabled={formData.unsubscribedAll}
              />
            </div>
            <p className="text-sm text-muted-foreground">
              Important updates about the platform and new features
            </p>
          </div>

          {/* Save Button */}
          <div className="flex items-center justify-end gap-3 pt-4">
            <Button type="submit" disabled={!hasChanges || updateMutation.isPending}>
              {updateMutation.isPending && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
              Save Preferences
            </Button>
          </div>
        </form>
      </CardContent>
    </Card>
  );
}
