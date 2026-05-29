import { apiClient } from '../../client';

export interface EmailConfiguration {
  id: string;
  smtpHost: string;
  smtpPort: number;
  smtpUsername: string;
  hasPassword: boolean;
  fromAddress: string;
  fromName: string;
  enableSsl: boolean;
  enableTls: boolean;
  updatedAt: string;
  updatedByUserEmail: string;
}

export interface UpdateEmailConfigurationRequest {
  smtpHost: string;
  smtpPort: number;
  smtpUsername: string;
  smtpPassword?: string; // Optional - only updated if provided
  fromAddress: string;
  fromName: string;
  enableSsl: boolean;
  enableTls: boolean;
}

export interface TestEmailRequest {
  testEmailAddress: string;
}

/**
 * Email Settings API - Admin endpoints for managing email configuration
 */
export const emailSettingsApi = {
  /**
   * Get current email configuration
   */
  async getConfiguration(): Promise<EmailConfiguration> {
    const response = await apiClient.get<EmailConfiguration>('/admin/settings/email');
    return response.data;
  },

  /**
   * Update email configuration
   */
  async updateConfiguration(config: UpdateEmailConfigurationRequest): Promise<EmailConfiguration> {
    const response = await apiClient.put<EmailConfiguration>('/admin/settings/email', config);
    return response.data;
  },

  /**
   * Test email configuration by sending a test email
   */
  async testConfiguration(request: TestEmailRequest): Promise<{ message: string }> {
    const response = await apiClient.post<{ message: string }>(
      '/admin/settings/email/test',
      request
    );
    return response.data;
  },
};
