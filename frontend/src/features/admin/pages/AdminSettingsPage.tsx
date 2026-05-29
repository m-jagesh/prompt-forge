import * as settingsApi from '@core/api/settings';
import { useToast } from '@shared/hooks/use-toast';
import { AlertCircle, Check, Save, Settings as SettingsIcon, X } from '@shared/icons';
import { Alert, AlertDescription } from '@shared/ui/alert';
import { Badge } from '@shared/ui/badge';
import { Button } from '@shared/ui/button';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { Skeleton } from '@shared/ui/skeleton';
import { Switch } from '@shared/ui/switch';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@shared/ui/tabs';
import { Textarea } from '@shared/ui/textarea';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { EmailSettingsForm } from '../components/settings/EmailSettingsForm';

export function AdminSettingsPage() {
  const { toast } = useToast();
  const queryClient = useQueryClient();
  const [activeTab, setActiveTab] = useState('general');

  // Fetch all settings
  const { data: settingsData, isLoading: settingsLoading } = useQuery({
    queryKey: ['admin', 'settings'],
    queryFn: () => settingsApi.getSettings(),
  });

  // Fetch feature flags
  const { data: flagsData, isLoading: flagsLoading } = useQuery({
    queryKey: ['admin', 'feature-flags'],
    queryFn: () => settingsApi.getFeatureFlags(),
  });

  // Mutation for updating settings
  const updateSettingMutation = useMutation({
    mutationFn: ({ key, value }: { key: string; value: string }) =>
      settingsApi.updateSetting(key, { value }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'settings'] });
      toast({
        title: 'Success',
        description: 'Setting updated successfully',
      });
    },
    onError: (error: any) => {
      toast({
        title: 'Error',
        description: error.response?.data?.error || 'Failed to update setting',
        variant: 'destructive',
      });
    },
  });

  // Mutation for toggling feature flags
  const updateFlagMutation = useMutation({
    mutationFn: ({ key, isEnabled }: { key: string; isEnabled: boolean }) =>
      settingsApi.updateFeatureFlag(key, { isEnabled }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin', 'feature-flags'] });
      toast({
        title: 'Success',
        description: 'Feature flag toggled successfully',
      });
    },
    onError: (error: any) => {
      toast({
        title: 'Error',
        description: error.response?.data?.error || 'Failed to toggle feature flag',
        variant: 'destructive',
      });
    },
  });

  const getSettingsByCategory = (category: string) => {
    return settingsData?.settings.filter((s) => s.category === category) || [];
  };

  if (settingsLoading || flagsLoading) {
    return <LoadingSkeleton />;
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center gap-3">
        <div className="h-10 w-10 rounded-lg bg-primary/10 flex items-center justify-center">
          <SettingsIcon className="h-6 w-6 text-primary" />
        </div>
        <div>
          <h1 className="text-2xl font-bold">Site Settings</h1>
          <p className="text-sm text-muted-foreground">
            Configure site-wide settings and feature flags
          </p>
        </div>
      </div>

      {/* Settings Tabs */}
      <Tabs value={activeTab} onValueChange={setActiveTab} className="space-y-6">
        <TabsList className="grid w-full grid-cols-5 lg:w-auto">
          <TabsTrigger value="general">General</TabsTrigger>
          <TabsTrigger value="email">Email</TabsTrigger>
          <TabsTrigger value="maintenance">Maintenance</TabsTrigger>
          <TabsTrigger value="content_policy">Content Policy</TabsTrigger>
          <TabsTrigger value="features">Features</TabsTrigger>
        </TabsList>

        {/* General Settings */}
        <TabsContent value="general" className="space-y-4">
          <SettingsSection
            title="General Settings"
            description="Basic site configuration and branding"
            settings={getSettingsByCategory('general')}
            onUpdate={(key, value) => updateSettingMutation.mutate({ key, value })}
            isUpdating={updateSettingMutation.isPending}
          />
        </TabsContent>

        {/* Email Settings */}
        <TabsContent value="email" className="space-y-4">
          <div className="space-y-4">
            <div>
              <h2 className="text-2xl font-semibold">Email Configuration</h2>
              <p className="text-sm text-muted-foreground">
                Configure SMTP server settings and test email delivery
              </p>
            </div>
            <EmailSettingsForm />
          </div>
        </TabsContent>

        {/* Maintenance Settings */}
        <TabsContent value="maintenance" className="space-y-4">
          <SettingsSection
            title="Maintenance Mode"
            description="Control site availability and maintenance messages"
            settings={getSettingsByCategory('maintenance')}
            onUpdate={(key, value) => updateSettingMutation.mutate({ key, value })}
            isUpdating={updateSettingMutation.isPending}
          />
        </TabsContent>

        {/* Content Policy Settings */}
        <TabsContent value="content_policy" className="space-y-4">
          <SettingsSection
            title="Content Policy"
            description="Rules and guidelines for content moderation"
            settings={getSettingsByCategory('content_policy')}
            onUpdate={(key, value) => updateSettingMutation.mutate({ key, value })}
            isUpdating={updateSettingMutation.isPending}
          />
        </TabsContent>

        {/* Feature Flags */}
        <TabsContent value="features" className="space-y-4">
          <div className="space-y-4">
            <div>
              <h2 className="text-2xl font-semibold">Feature Flags</h2>
              <p className="text-sm text-muted-foreground">
                Enable or disable features without code deployment
              </p>
              <div className="flex items-center gap-4 pt-2">
                <Badge variant="outline">Total: {flagsData?.totalCount || 0}</Badge>
                <Badge
                  variant="outline"
                  className="bg-green-500/10 text-green-700 border-green-200"
                >
                  <Check className="h-3 w-3 mr-1" />
                  Enabled: {flagsData?.enabledCount || 0}
                </Badge>
                <Badge variant="outline" className="bg-gray-500/10 text-gray-700 border-gray-200">
                  <X className="h-3 w-3 mr-1" />
                  Disabled: {(flagsData?.totalCount || 0) - (flagsData?.enabledCount || 0)}
                </Badge>
              </div>
            </div>
            <div className="border border-border/50 rounded-lg p-6 space-y-4 bg-muted/10">
              {flagsData?.flags.length === 0 ? (
                <Alert>
                  <AlertCircle className="h-4 w-4" />
                  <AlertDescription>
                    No feature flags configured yet. Feature flags will appear here once created in
                    the database.
                  </AlertDescription>
                </Alert>
              ) : (
                flagsData?.flags.map((flag) => (
                  <FeatureFlagItem
                    key={flag.id}
                    flag={flag}
                    onToggle={(isEnabled) =>
                      updateFlagMutation.mutate({ key: flag.key, isEnabled })
                    }
                    isUpdating={updateFlagMutation.isPending}
                  />
                ))
              )}
            </div>
          </div>
        </TabsContent>
      </Tabs>
    </div>
  );
}

// ============================================================================
// Settings Section Component
// ============================================================================

interface SettingsSectionProps {
  title: string;
  description: string;
  settings: settingsApi.SiteSettingResponse[];
  onUpdate: (key: string, value: string) => void;
  isUpdating: boolean;
}

function SettingsSection({
  title,
  description,
  settings,
  onUpdate,
  isUpdating,
}: SettingsSectionProps) {
  const [editedValues, setEditedValues] = useState<Record<string, string>>({});

  const handleSave = (key: string) => {
    const value = editedValues[key];
    if (value !== undefined) {
      onUpdate(key, value);
      // Clear edited state after save
      setEditedValues((prev) => {
        const next = { ...prev };
        delete next[key];
        return next;
      });
    }
  };

  const handleChange = (key: string, value: string) => {
    setEditedValues((prev) => ({ ...prev, [key]: value }));
  };

  const hasChanges = (key: string) => {
    return editedValues[key] !== undefined;
  };

  if (settings.length === 0) {
    return (
      <div className="space-y-4">
        <div>
          <h2 className="text-2xl font-semibold">{title}</h2>
          <p className="text-sm text-muted-foreground">{description}</p>
        </div>
        <Alert>
          <AlertCircle className="h-4 w-4" />
          <AlertDescription>
            No settings configured for this category yet. Settings will appear here once created.
          </AlertDescription>
        </Alert>
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div>
        <h2 className="text-2xl font-semibold">{title}</h2>
        <p className="text-sm text-muted-foreground">{description}</p>
      </div>
      <div className="border border-border/50 rounded-lg p-6 space-y-6 bg-muted/10">
        {settings.map((setting) => {
          const currentValue = editedValues[setting.key] ?? setting.value;
          const isModified = hasChanges(setting.key);

          return (
            <div key={setting.id} className="space-y-2 pb-6 border-b last:border-0 last:pb-0">
              <div className="flex items-start justify-between">
                <div className="flex-1">
                  <div className="flex items-center gap-2">
                    <Label htmlFor={setting.key} className="font-medium">
                      {setting.key}
                    </Label>
                    <Badge variant="outline" className="text-xs">
                      {setting.valueType}
                    </Badge>
                    {setting.isSensitive && (
                      <Badge
                        variant="outline"
                        className="text-xs bg-red-500/10 text-red-700 border-red-200"
                      >
                        Sensitive
                      </Badge>
                    )}
                  </div>
                  {setting.description && (
                    <p className="text-sm text-muted-foreground mt-1">{setting.description}</p>
                  )}
                </div>
              </div>

              <div className="flex items-end gap-2">
                <div className="flex-1">
                  {setting.valueType === 'bool' ? (
                    <div className="flex items-center gap-2 h-10">
                      <Switch
                        id={setting.key}
                        checked={currentValue === 'true'}
                        onCheckedChange={(checked) => handleChange(setting.key, checked.toString())}
                      />
                      <span className="text-sm text-muted-foreground">
                        {currentValue === 'true' ? 'Enabled' : 'Disabled'}
                      </span>
                    </div>
                  ) : setting.valueType === 'json' ? (
                    <Textarea
                      id={setting.key}
                      value={currentValue}
                      onChange={(e) => handleChange(setting.key, e.target.value)}
                      placeholder="Enter JSON value"
                      className="font-mono text-sm"
                      rows={4}
                    />
                  ) : (
                    <Input
                      id={setting.key}
                      type={setting.valueType === 'int' ? 'number' : 'text'}
                      value={currentValue}
                      onChange={(e) => handleChange(setting.key, e.target.value)}
                      placeholder={`Enter ${setting.valueType} value`}
                    />
                  )}
                </div>
                <Button
                  size="sm"
                  onClick={() => handleSave(setting.key)}
                  disabled={!isModified || isUpdating}
                >
                  <Save className="h-4 w-4 mr-2" />
                  Save
                </Button>
              </div>

              {setting.updatedByName && (
                <p className="text-xs text-muted-foreground">
                  Last updated by {setting.updatedByName} on{' '}
                  {new Date(setting.updatedAt).toLocaleString()}
                </p>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}

// ============================================================================
// Feature Flag Item Component
// ============================================================================

interface FeatureFlagItemProps {
  flag: settingsApi.FeatureFlagResponse;
  onToggle: (isEnabled: boolean) => void;
  isUpdating: boolean;
}

function FeatureFlagItem({ flag, onToggle, isUpdating }: FeatureFlagItemProps) {
  return (
    <div className="flex items-start justify-between p-4 border rounded-lg hover:bg-muted/50 transition-colors">
      <div className="flex-1 space-y-1">
        <div className="flex items-center gap-2">
          <h4 className="font-medium">{flag.name}</h4>
          <Badge variant={flag.isEnabled ? 'default' : 'secondary'} className="text-xs">
            {flag.isEnabled ? 'Enabled' : 'Disabled'}
          </Badge>
        </div>
        <p className="text-sm text-muted-foreground">{flag.description}</p>
        <p className="text-xs text-muted-foreground">
          Key: <code className="font-mono">{flag.key}</code>
        </p>
        {flag.updatedByName && (
          <p className="text-xs text-muted-foreground">
            Last toggled by {flag.updatedByName} on {new Date(flag.updatedAt).toLocaleString()}
          </p>
        )}
      </div>
      <Switch checked={flag.isEnabled} onCheckedChange={onToggle} disabled={isUpdating} />
    </div>
  );
}

// ============================================================================
// Loading Skeleton
// ============================================================================

function LoadingSkeleton() {
  return (
    <div className="space-y-6">
      <div className="flex items-center gap-3">
        <Skeleton className="h-10 w-10 rounded-lg" />
        <div className="space-y-2">
          <Skeleton className="h-6 w-40" />
          <Skeleton className="h-4 w-64" />
        </div>
      </div>
      <Skeleton className="h-10 w-full" />
      <Skeleton className="h-96 w-full" />
    </div>
  );
}
