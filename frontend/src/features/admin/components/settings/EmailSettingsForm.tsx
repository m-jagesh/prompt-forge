import { zodResolver } from '@hookform/resolvers/zod';
import { Button } from '@shared/ui/button';
import { Checkbox } from '@shared/ui/checkbox';
import { Input } from '@shared/ui/input';
import { Label } from '@shared/ui/label';
import { Skeleton } from '@shared/ui/skeleton';
import { Loader2, Mail, Send } from 'lucide-react';
import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { z } from 'zod';
import {
  useEmailConfiguration,
  useTestEmailConfiguration,
  useUpdateEmailConfiguration,
} from '../../hooks/useEmailConfiguration';

/**
 * Email configuration form validation schema
 */
const emailConfigSchema = z.object({
  smtpHost: z.string().min(1, 'SMTP Host is required').max(255),
  smtpPort: z.number().min(1, 'Port must be at least 1').max(65535, 'Port must be at most 65535'),
  smtpUsername: z.string().min(1, 'SMTP Username is required').max(255),
  smtpPassword: z.string().max(500).optional(),
  fromAddress: z.string().email('Must be a valid email address').max(255),
  fromName: z.string().min(1, 'From Name is required').max(255),
  enableSsl: z.boolean(),
  enableTls: z.boolean(),
});

type EmailConfigFormData = z.infer<typeof emailConfigSchema>;

/**
 * Email Settings Form Component
 * Allows admins to configure email/SMTP settings with test functionality
 */
export function EmailSettingsForm() {
  const { data: config, isLoading, error } = useEmailConfiguration();
  const updateMutation = useUpdateEmailConfiguration();
  const testMutation = useTestEmailConfiguration();
  const [testEmail, setTestEmail] = useState('');

  const {
    register,
    handleSubmit,
    formState: { errors, isDirty },
    reset,
    setValue,
    watch,
  } = useForm<EmailConfigFormData>({
    resolver: zodResolver(emailConfigSchema),
    defaultValues: {
      smtpHost: '',
      smtpPort: 587,
      smtpUsername: '',
      smtpPassword: '',
      fromAddress: '',
      fromName: '',
      enableSsl: true,
      enableTls: true,
    },
  });

  // Update form when config is loaded
  useEffect(() => {
    if (config) {
      reset({
        smtpHost: config.smtpHost,
        smtpPort: config.smtpPort,
        smtpUsername: config.smtpUsername,
        smtpPassword: '', // Never populate password from server
        fromAddress: config.fromAddress,
        fromName: config.fromName,
        enableSsl: config.enableSsl,
        enableTls: config.enableTls,
      });
    }
  }, [config, reset]);

  const onSubmit = async (data: EmailConfigFormData) => {
    // Prepare update data with all required fields
    const updateData = {
      smtpHost: data.smtpHost,
      smtpPort: data.smtpPort,
      smtpUsername: data.smtpUsername,
      fromAddress: data.fromAddress,
      fromName: data.fromName,
      enableSsl: data.enableSsl,
      enableTls: data.enableTls,
      // Only include password if it was changed
      smtpPassword: data.smtpPassword || undefined,
    };
    await updateMutation.mutateAsync(updateData);
  };

  const handleTestEmail = async () => {
    if (!testEmail) {
      return;
    }
    await testMutation.mutateAsync(testEmail);
  };

  if (isLoading) {
    return (
      <div className="space-y-6">
        <Skeleton className="h-64 w-full" />
        <Skeleton className="h-32 w-full" />
      </div>
    );
  }

  if (error) {
    return (
      <div className="border border-destructive/50 rounded-lg p-6 bg-destructive/5">
        <h3 className="text-lg font-semibold text-destructive mb-2">Error Loading Configuration</h3>
        <p className="text-sm text-muted-foreground">
          {error instanceof Error ? error.message : 'Failed to load email configuration'}
        </p>
      </div>
    );
  }

  const enableSsl = watch('enableSsl');
  const enableTls = watch('enableTls');

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-8">
      {/* SMTP Server Configuration Section */}
      <div className="space-y-6 p-6 bg-muted/20 border border-border/50 rounded-lg">
        <div className="flex items-center gap-2 pb-4 border-b border-border/50">
          <Mail className="h-5 w-5 text-primary" />
          <div>
            <h2 className="text-lg font-semibold">SMTP Server Configuration</h2>
            <p className="text-sm text-muted-foreground">
              Configure your email server settings. Changes are cached for 5 minutes.
            </p>
          </div>
        </div>

        <div className="space-y-4 max-w-4xl">
          <div className="grid gap-4 md:grid-cols-[2fr_200px]">
            <div className="space-y-2">
              <Label htmlFor="smtpHost">
                SMTP Host <span className="text-destructive">*</span>
              </Label>
              <Input
                id="smtpHost"
                placeholder="smtp.gmail.com"
                {...register('smtpHost')}
                className={errors.smtpHost ? 'border-destructive' : ''}
              />
              {errors.smtpHost && (
                <p className="text-sm text-destructive">{errors.smtpHost.message}</p>
              )}
            </div>

            <div className="space-y-2">
              <Label htmlFor="smtpPort">
                SMTP Port <span className="text-destructive">*</span>
              </Label>
              <Input
                id="smtpPort"
                type="number"
                placeholder="587"
                {...register('smtpPort', { valueAsNumber: true })}
                className={errors.smtpPort ? 'border-destructive' : ''}
              />
              {errors.smtpPort && (
                <p className="text-sm text-destructive">{errors.smtpPort.message}</p>
              )}
            </div>
          </div>

          <div className="space-y-2">
            <Label htmlFor="smtpUsername">
              SMTP Username <span className="text-destructive">*</span>
            </Label>
            <Input
              id="smtpUsername"
              placeholder="username@example.com"
              {...register('smtpUsername')}
              className={errors.smtpUsername ? 'border-destructive' : ''}
            />
            {errors.smtpUsername && (
              <p className="text-sm text-destructive">{errors.smtpUsername.message}</p>
            )}
          </div>

          <div className="space-y-2">
            <Label htmlFor="smtpPassword">SMTP Password</Label>
            <Input
              id="smtpPassword"
              type="password"
              placeholder={config?.hasPassword ? '••••••••' : 'Enter password'}
              {...register('smtpPassword')}
              className={errors.smtpPassword ? 'border-destructive' : ''}
            />
            <p className="text-xs text-muted-foreground">
              {config?.hasPassword
                ? 'Leave empty to keep existing password'
                : 'Password is required for new configuration'}
            </p>
            {errors.smtpPassword && (
              <p className="text-sm text-destructive">{errors.smtpPassword.message}</p>
            )}
          </div>

          <div className="grid gap-4 md:grid-cols-2">
            <div className="space-y-2">
              <Label htmlFor="fromAddress">
                From Email Address <span className="text-destructive">*</span>
              </Label>
              <Input
                id="fromAddress"
                type="email"
                placeholder="noreply@example.com"
                {...register('fromAddress')}
                className={errors.fromAddress ? 'border-destructive' : ''}
              />
              {errors.fromAddress && (
                <p className="text-sm text-destructive">{errors.fromAddress.message}</p>
              )}
            </div>

            <div className="space-y-2">
              <Label htmlFor="fromName">
                From Name <span className="text-destructive">*</span>
              </Label>
              <Input
                id="fromName"
                placeholder="PromptVault"
                {...register('fromName')}
                className={errors.fromName ? 'border-destructive' : ''}
              />
              {errors.fromName && (
                <p className="text-sm text-destructive">{errors.fromName.message}</p>
              )}
            </div>
          </div>

          <div className="space-y-3 pt-2">
            <Label>Security Options</Label>
            <div className="flex items-center space-x-2">
              <Checkbox
                id="enableSsl"
                checked={enableSsl}
                onCheckedChange={(checked) => setValue('enableSsl', !!checked)}
              />
              <Label htmlFor="enableSsl" className="font-normal cursor-pointer">
                Enable SSL (Port 465)
              </Label>
            </div>
            <div className="flex items-center space-x-2">
              <Checkbox
                id="enableTls"
                checked={enableTls}
                onCheckedChange={(checked) => setValue('enableTls', !!checked)}
              />
              <Label htmlFor="enableTls" className="font-normal cursor-pointer">
                Enable TLS/STARTTLS (Port 587)
              </Label>
            </div>
          </div>

          {config && (
            <div className="rounded-md bg-muted/10 border border-border/30 p-2.5 mt-4">
              <p className="text-xs text-muted-foreground">
                Last updated: {new Date(config.updatedAt).toLocaleString()} by{' '}
                {config.updatedByUserEmail}
              </p>
            </div>
          )}
        </div>
      </div>

      {/* Test Email Section */}
      <div className="space-y-4 p-6 bg-muted/20 border border-border/50 rounded-lg">
        <div className="flex items-center gap-2 pb-4 border-b border-border/50">
          <Send className="h-5 w-5 text-primary" />
          <div>
            <h2 className="text-lg font-semibold">Test Email Configuration</h2>
            <p className="text-sm text-muted-foreground">
              Send a test email to verify your configuration is working correctly.
            </p>
          </div>
        </div>

        <div className="flex gap-2 max-w-4xl">
          <Input
            type="email"
            placeholder="test@example.com"
            value={testEmail}
            onChange={(e) => setTestEmail(e.target.value)}
            className="flex-1"
          />
          <Button
            type="button"
            onClick={handleTestEmail}
            disabled={!testEmail || testMutation.isPending}
            variant="outline"
          >
            {testMutation.isPending ? (
              <>
                <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                Sending...
              </>
            ) : (
              <>
                <Send className="mr-2 h-4 w-4" />
                Send Test
              </>
            )}
          </Button>
        </div>
      </div>

      {/* Action Buttons */}
      <div className="flex justify-end gap-3 pt-2">
        <Button
          type="button"
          variant="outline"
          onClick={() => reset()}
          disabled={!isDirty || updateMutation.isPending}
        >
          Reset
        </Button>
        <Button type="submit" disabled={!isDirty || updateMutation.isPending}>
          {updateMutation.isPending ? (
            <>
              <Loader2 className="mr-2 h-4 w-4 animate-spin" />
              Saving...
            </>
          ) : (
            'Save Settings'
          )}
        </Button>
      </div>
    </form>
  );
}
