/**
 * Password Reset Page Object
 *
 * Page object for the password reset flow.
 */

import { Page, expect } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class PasswordResetPage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  /**
   * Navigate to the password reset page
   */
  async goto(): Promise<void> {
    await super.goto('/auth/request-password-reset');
  }

  /**
   * Get email input locator
   */
  get emailInput() {
    return this.locator(Selectors.auth.emailInput);
  }

  /**
   * Get reset button locator
   */
  get resetButton() {
    return this.locator(Selectors.auth.resetPasswordButton);
  }

  /**
   * Get error message locator
   */
  get errorMessage() {
    return this.locator(Selectors.auth.errorMessage);
  }

  /**
   * Get success message locator
   */
  get successMessage() {
    return this.locator(Selectors.auth.successMessage);
  }

  /**
   * Request password reset for an email
   *
   * @param email - User email
   */
  async requestReset(email: string): Promise<void> {
    await this.emailInput.fill(email);
    await this.resetButton.click();
    await this.waitForNavigation();
  }

  /**
   * Get error message text
   *
   * @returns Error message text or empty string
   */
  async getErrorMessage(): Promise<string> {
    try {
      await this.errorMessage.waitFor({ state: 'visible', timeout: 5000 });
      return await this.getText(Selectors.auth.errorMessage);
    } catch {
      return '';
    }
  }

  /**
   * Get success message text
   *
   * @returns Success message text or empty string
   */
  async getSuccessMessage(): Promise<string> {
    try {
      await this.successMessage.waitFor({ state: 'visible', timeout: 5000 });
      return await this.getText(Selectors.auth.successMessage);
    } catch {
      return '';
    }
  }

  /**
   * Verify password reset page is displayed
   */
  async verifyPageLoaded(): Promise<void> {
    await expect(this.emailInput).toBeVisible();
    await expect(this.resetButton).toBeVisible();
  }
}
