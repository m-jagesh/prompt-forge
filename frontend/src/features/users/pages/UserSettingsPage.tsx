import type { UpdateUserSettingsRequest } from '@core/api/user-settings';
import { useAuth } from '@core/contexts/AuthContext';
import { Lock, Settings, User } from '@shared/icons';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { Skeleton } from '@shared/ui/skeleton';
import { Switch } from '@shared/ui/switch';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@shared/ui/tabs';
import { Textarea } from '@shared/ui/textarea';
import { useEffect, useState } from 'react';
import { AvatarUpload } from '../components/AvatarUpload';
import { DeleteAccountModal } from '../components/DeleteAccountModal';
import { useDeleteAvatar, useUploadAvatar } from '../hooks/useUserProfile';
import { useUpdateUserSettings, useUserSettings } from '../hooks/useUserSettings';

/**
 * User settings page with profile, privacy, and notification preferences
 * FEATURE_026: Public user profiles - Settings management
 */
export function UserSettingsPage() {
  const { data: settings, isLoading, error } = useUserSettings();
  const updateMutation = useUpdateUserSettings();
  const [hasUnsavedChanges, setHasUnsavedChanges] = useState(false);
  const [showDeleteModal, setShowDeleteModal] = useState(false);

  // Warn user before leaving with unsaved changes
  useEffect(() => {
    const handleBeforeUnload = (e: BeforeUnloadEvent) => {
      if (hasUnsavedChanges) {
        e.preventDefault();
        e.returnValue = '';
      }
    };

    window.addEventListener('beforeunload', handleBeforeUnload);
    return () => window.removeEventListener('beforeunload', handleBeforeUnload);
  }, [hasUnsavedChanges]);

  if (isLoading) {
    return <SettingsSkeleton />;
  }

  if (error || !settings) {
    return (
      <div className="container max-w-4xl py-8">
        <Alert variant="destructive">
          <AlertDescription>Failed to load settings. Please try again later.</AlertDescription>
        </Alert>
      </div>
    );
  }

  return (
    <div className="container max-w-4xl py-8">
      <div className="mb-6">
        <h1 className="text-3xl font-bold mb-2">Settings</h1>
        <p className="text-muted-foreground">Manage your account settings and preferences</p>
      </div>

      <Tabs defaultValue="profile" className="space-y-6">
        <TabsList className="grid w-full grid-cols-3">
          <TabsTrigger value="profile" className="gap-2">
            <User className="h-4 w-4" />
            Profile
          </TabsTrigger>
          <TabsTrigger value="privacy" className="gap-2">
            <Lock className="h-4 w-4" />
            Privacy
          </TabsTrigger>
          <TabsTrigger value="display" className="gap-2">
            <Settings className="h-4 w-4" />
            Display
          </TabsTrigger>
        </TabsList>

        <TabsContent value="profile">
          <ProfileSettingsForm
            settings={settings}
            onUpdate={updateMutation.mutate}
            isLoading={updateMutation.isPending}
            onDirtyChange={setHasUnsavedChanges}
          />
        </TabsContent>

        <TabsContent value="privacy">
          <PrivacySettingsForm
            settings={settings}
            onUpdate={updateMutation.mutate}
            isLoading={updateMutation.isPending}
            onDirtyChange={setHasUnsavedChanges}
          />
        </TabsContent>

        <TabsContent value="display">
          <DisplaySettingsForm
            settings={settings}
            onUpdate={updateMutation.mutate}
            isLoading={updateMutation.isPending}
            onDirtyChange={setHasUnsavedChanges}
          />
        </TabsContent>
      </Tabs>

      {/* Delete Account Section */}
      <Card className="border-destructive">
        <CardHeader>
          <CardTitle className="text-destructive">Delete Account</CardTitle>
          <CardDescription>
            Permanently delete your account and all associated data. This action can be reversed
            within 30 days.
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <Alert>
            <AlertDescription>
              <p className="font-semibold mb-2">What happens when you delete your account:</p>
              <ul className="list-disc list-inside space-y-1 text-sm">
                <li>Your profile, email, and personal information will be removed</li>
                <li>Your prompts and comments will remain, but shown as "Deleted User"</li>
                <li>You'll be signed out from all devices</li>
                <li>You have 30 days to restore your account by logging back in</li>
                <li>After 30 days, your account will be permanently anonymized</li>
              </ul>
            </AlertDescription>
          </Alert>

          <Button variant="destructive" onClick={() => setShowDeleteModal(true)}>
            Delete My Account
          </Button>
        </CardContent>
      </Card>

      {/* Delete Account Modal */}
      <DeleteAccountModal open={showDeleteModal} onOpenChange={setShowDeleteModal} />
    </div>
  );
}

interface FormProps {
  settings: any;
  onUpdate: (data: UpdateUserSettingsRequest) => void;
  isLoading: boolean;
  onDirtyChange: (isDirty: boolean) => void;
}

function ProfileSettingsForm({ settings, onUpdate, isLoading, onDirtyChange }: FormProps) {
  const [displayName, setDisplayName] = useState('');
  const [bio, setBio] = useState('');
  const { user } = useAuth();
  const uploadAvatarMutation = useUploadAvatar();
  const deleteAvatarMutation = useDeleteAvatar();

  useEffect(() => {
    onDirtyChange(displayName !== '' || bio !== '');
  }, [displayName, bio, onDirtyChange]);

  const handleSave = () => {
    // Note: Profile updates (displayName, bio, isPublic) go through
    // the /api/v2/users/me/profile endpoint, not the settings endpoint
    // This form is a placeholder for now
    onDirtyChange(false);
  };

  const handleAvatarUpload = (file: File) => {
    uploadAvatarMutation.mutate(file);
  };

  const handleAvatarDelete = () => {
    deleteAvatarMutation.mutate();
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle>Profile Settings</CardTitle>
        <CardDescription>Update your avatar, display name and bio.</CardDescription>
      </CardHeader>
      <CardContent className="space-y-6">
        {/* Avatar Upload Section */}
        <div className="space-y-2">
          <Label>Profile Picture</Label>
          <AvatarUpload
            currentAvatarUrl={user?.avatarUrl}
            onUpload={handleAvatarUpload}
            onDelete={handleAvatarDelete}
            isUploading={uploadAvatarMutation.isPending}
            isDeleting={deleteAvatarMutation.isPending}
          />
          <p className="text-xs text-muted-foreground">
            Recommended: Square image, at least 128x128 pixels. Max 5 MB.
          </p>
        </div>

        <Alert>
          <AlertDescription>
            Display name and bio editing will be available soon. Use the other tabs to manage
            privacy, notifications, and display preferences.
          </AlertDescription>
        </Alert>

        <div className="space-y-2">
          <Label htmlFor="displayName">Display Name</Label>
          <Input
            id="displayName"
            value={displayName}
            onChange={(e) => setDisplayName(e.target.value)}
            maxLength={100}
            placeholder="Your display name"
            disabled
          />
          <p className="text-xs text-muted-foreground">Coming soon</p>
        </div>

        <div className="space-y-2">
          <Label htmlFor="bio">Bio</Label>
          <Textarea
            id="bio"
            value={bio}
            onChange={(e) => setBio(e.target.value)}
            maxLength={500}
            placeholder="Tell others about yourself"
            rows={4}
            disabled
          />
          <p className="text-xs text-muted-foreground">Coming soon</p>
        </div>
      </CardContent>
    </Card>
  );
}

function PrivacySettingsForm({ settings, onUpdate, isLoading, onDirtyChange }: FormProps) {
  const privacy = settings.privacy || {};
  const [showEmail, setShowEmail] = useState(privacy.showEmail ?? false);
  const [showActivity, setShowActivity] = useState(privacy.showActivity ?? true);
  const [showStats, setShowStats] = useState(privacy.showStats ?? true);
  const [allowFollowers, setAllowFollowers] = useState(privacy.allowFollowers ?? true);

  useEffect(() => {
    onDirtyChange(true);
  }, [showEmail, showActivity, showStats, allowFollowers, onDirtyChange]);

  const handleSave = () => {
    onUpdate({
      privacy: {
        showEmail,
        showActivity,
        showStats,
        allowFollowers,
      },
    });
    onDirtyChange(false);
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle>Privacy Settings</CardTitle>
        <CardDescription>Control what information others can see on your profile</CardDescription>
      </CardHeader>
      <CardContent className="space-y-4">
        <PrivacyToggle
          id="showEmail"
          label="Show Email Address"
          description="Display your email address on your public profile"
          checked={showEmail}
          onCheckedChange={setShowEmail}
          disabled={isLoading}
        />

        <PrivacyToggle
          id="showActivity"
          label="Show Activity"
          description="Display your recent prompts and comments on your profile"
          checked={showActivity}
          onCheckedChange={setShowActivity}
          disabled={isLoading}
        />

        <PrivacyToggle
          id="showStats"
          label="Show Statistics"
          description="Display your reputation score and other statistics"
          checked={showStats}
          onCheckedChange={setShowStats}
          disabled={isLoading}
        />

        <PrivacyToggle
          id="allowFollowers"
          label="Allow Followers"
          description="Let other users follow you and see your activity"
          checked={allowFollowers}
          onCheckedChange={setAllowFollowers}
          disabled={isLoading}
        />

        <Button onClick={handleSave} disabled={isLoading}>
          {isLoading ? 'Saving...' : 'Save Privacy Settings'}
        </Button>
      </CardContent>
    </Card>
  );
}

function NotificationSettingsForm({ settings, onUpdate, isLoading, onDirtyChange }: FormProps) {
  const notifications = settings.notifications || {};
  const [emailOnCommentReply, setEmailOnCommentReply] = useState(
    notifications.emailOnCommentReply ?? true
  );
  const [emailOnMention, setEmailOnMention] = useState(notifications.emailOnMention ?? true);
  const [emailOnNewFollower, setEmailOnNewFollower] = useState(
    notifications.emailOnNewFollower ?? true
  );
  const [emailOnPromptUpdate, setEmailOnPromptUpdate] = useState(
    notifications.emailOnPromptUpdate ?? false
  );
  const [inAppNotifications, setInAppNotifications] = useState(
    notifications.inAppNotifications ?? true
  );

  useEffect(() => {
    onDirtyChange(true);
  }, [
    emailOnCommentReply,
    emailOnMention,
    emailOnNewFollower,
    emailOnPromptUpdate,
    inAppNotifications,
    onDirtyChange,
  ]);

  const handleSave = () => {
    onUpdate({
      notifications: {
        emailOnCommentReply,
        emailOnMention,
        emailOnNewFollower,
        emailOnPromptUpdate,
        inAppNotifications,
      },
    });
    onDirtyChange(false);
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle>Notification Preferences</CardTitle>
        <CardDescription>Choose how you want to be notified about activity</CardDescription>
      </CardHeader>
      <CardContent className="space-y-6">
        <div className="space-y-4">
          <h3 className="text-sm font-semibold">Email Notifications</h3>

          <NotificationToggle
            id="emailOnCommentReply"
            label="Comment Replies"
            description="When someone replies to your comment"
            checked={emailOnCommentReply}
            onCheckedChange={setEmailOnCommentReply}
            disabled={isLoading}
          />

          <NotificationToggle
            id="emailOnMention"
            label="Mentions"
            description="When someone mentions you in a comment"
            checked={emailOnMention}
            onCheckedChange={setEmailOnMention}
            disabled={isLoading}
          />

          <NotificationToggle
            id="emailOnNewFollower"
            label="New Followers"
            description="When someone follows you"
            checked={emailOnNewFollower}
            onCheckedChange={setEmailOnNewFollower}
            disabled={isLoading}
          />

          <NotificationToggle
            id="emailOnPromptUpdate"
            label="Prompt Updates"
            description="When a prompt you follow receives updates"
            checked={emailOnPromptUpdate}
            onCheckedChange={setEmailOnPromptUpdate}
            disabled={isLoading}
          />
        </div>

        <div className="space-y-4 border-t pt-4">
          <h3 className="text-sm font-semibold">App Notifications</h3>

          <NotificationToggle
            id="inAppNotifications"
            label="In-App Notifications"
            description="Show notification badges and alerts while browsing"
            checked={inAppNotifications}
            onCheckedChange={setInAppNotifications}
            disabled={isLoading}
          />
        </div>

        <Button onClick={handleSave} disabled={isLoading}>
          {isLoading ? 'Saving...' : 'Save Notification Settings'}
        </Button>
      </CardContent>
    </Card>
  );
}

function DisplaySettingsForm({ settings, onUpdate, isLoading, onDirtyChange }: FormProps) {
  const [theme, setTheme] = useState(settings.display?.theme ?? 'system');

  useEffect(() => {
    onDirtyChange(true);
  }, [theme, onDirtyChange]);

  const handleSave = () => {
    onUpdate({
      display: { theme },
    });
    onDirtyChange(false);
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle>Display Settings</CardTitle>
        <CardDescription>Customize how Prompt Connect looks</CardDescription>
      </CardHeader>
      <CardContent className="space-y-4">
        <div className="space-y-2">
          <Label>Theme</Label>
          <div className="grid grid-cols-3 gap-4">
            <ThemeOption
              label="Light"
              value="light"
              selected={theme === 'light'}
              onClick={() => setTheme('light')}
            />
            <ThemeOption
              label="Dark"
              value="dark"
              selected={theme === 'dark'}
              onClick={() => setTheme('dark')}
            />
            <ThemeOption
              label="System"
              value="system"
              selected={theme === 'system'}
              onClick={() => setTheme('system')}
            />
          </div>
        </div>

        <Button onClick={handleSave} disabled={isLoading}>
          {isLoading ? 'Saving...' : 'Save Display Settings'}
        </Button>
      </CardContent>
    </Card>
  );
}

function PrivacyToggle({
  id,
  label,
  description,
  checked,
  onCheckedChange,
  disabled,
}: {
  id: string;
  label: string;
  description: string;
  checked: boolean;
  onCheckedChange: (checked: boolean) => void;
  disabled: boolean;
}) {
  return (
    <div className="flex items-center justify-between rounded-lg border p-4">
      <div className="space-y-0.5">
        <Label htmlFor={id}>{label}</Label>
        <p className="text-sm text-muted-foreground">{description}</p>
      </div>
      <Switch id={id} checked={checked} onCheckedChange={onCheckedChange} disabled={disabled} />
    </div>
  );
}

function NotificationToggle({
  id,
  label,
  description,
  checked,
  onCheckedChange,
  disabled,
}: {
  id: string;
  label: string;
  description: string;
  checked: boolean;
  onCheckedChange: (checked: boolean) => void;
  disabled: boolean;
}) {
  return (
    <div className="flex items-center justify-between space-x-4">
      <div className="flex-1 space-y-1">
        <Label htmlFor={id} className="cursor-pointer">
          {label}
        </Label>
        <p className="text-sm text-muted-foreground">{description}</p>
      </div>
      <Switch id={id} checked={checked} onCheckedChange={onCheckedChange} disabled={disabled} />
    </div>
  );
}

function ThemeOption({
  label,
  value,
  selected,
  onClick,
}: {
  label: string;
  value: string;
  selected: boolean;
  onClick: () => void;
}) {
  return (
    <button
      onClick={onClick}
      className={`rounded-lg border-2 p-4 text-center transition-colors ${
        selected ? 'border-primary bg-primary/10' : 'border-border hover:border-primary/50'
      }`}
    >
      <p className="font-medium">{label}</p>
    </button>
  );
}

function SettingsSkeleton() {
  return (
    <div className="container max-w-4xl py-8 space-y-6">
      <div>
        <Skeleton className="h-10 w-48 mb-2" />
        <Skeleton className="h-4 w-96" />
      </div>
      <Card>
        <CardHeader>
          <Skeleton className="h-6 w-32" />
          <Skeleton className="h-4 w-64" />
        </CardHeader>
        <CardContent className="space-y-4">
          {[1, 2, 3].map((i) => (
            <Skeleton key={i} className="h-20 w-full" />
          ))}
        </CardContent>
      </Card>
    </div>
  );
}
