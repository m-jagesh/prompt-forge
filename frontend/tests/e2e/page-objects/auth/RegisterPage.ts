/**
 * Register Page Object
 *
 * Page object for the registration page with all registration-related interactions.
 */

import { Page, expect } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class RegisterPage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  /**
   * Navigate to the register page
   */
  async goto(): Promise<void> {
    await super.goto('/auth/register');
  }

  /**
   * Get email input locator
   */
  get emailInput() {
    return this.locator(Selectors.auth.emailInput);
  }

  /**
   * Get password input locator
   */
  get passwordInput() {
    return this.locator(Selectors.auth.passwordInput);
  }

  /**
   * Get display name input locator
   */
  get displayNameInput() {
    return this.locator(Selectors.auth.displayNameInput);
  }

  /**
   * Get register button locator
   */
  get registerButton() {
    return this.locator(Selectors.auth.registerButton);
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
   * Get login link locator
   */
  get loginLink() {
    return this.locator(Selectors.shared.loginLink);
  }

  /**
   * Perform registration with user data
   *
   * @param userData - User registration data
   */
  async register(userData: {
    email: string;
    password: string;
    displayName: string;
  }): Promise<void> {
    await this.emailInput.fill(userData.email);
    await this.passwordInput.fill(userData.password);
    await this.displayNameInput.fill(userData.displayName);
    await this.registerButton.click();
    await this.waitForNavigation();
  }

  /**
   * Register and wait for specific URL
   *
   * @param userData - User registration data
   * @param expectedUrl - URL pattern to wait for
   */
  async registerAndWaitForUrl(
    userData: {
      email: string;
      password: string;
      displayName: string;
    },
    expectedUrl: string | RegExp = /\/(login|verify-email)?$/
  ): Promise<void> {
    await this.emailInput.fill(userData.email);
    await this.passwordInput.fill(userData.password);
    await this.displayNameInput.fill(userData.displayName);

    await Promise.all([this.page.waitForURL(expectedUrl), this.registerButton.click()]);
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
   * Check if error message is displayed
   *
   * @returns True if error message is visible
   */
  async hasError(): Promise<boolean> {
    return await this.isVisible(Selectors.auth.errorMessage);
  }

  /**
   * Navigate to login page via link
   */
  async goToLogin(): Promise<void> {
    await this.loginLink.click();
    await this.waitForNavigation();
  }

  /**
   * Verify register page is displayed
   */
  async verifyPageLoaded(): Promise<void> {
    await expect(this.emailInput).toBeVisible();
    await expect(this.passwordInput).toBeVisible();
    await expect(this.displayNameInput).toBeVisible();
    await expect(this.registerButton).toBeVisible();
  }
}
