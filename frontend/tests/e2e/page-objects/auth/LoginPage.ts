/**
 * Login Page Object
 *
 * Page object for the login page with all login-related interactions.
 */

import { Page, expect } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class LoginPage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  /**
   * Navigate to the login page
   */
  async goto(): Promise<void> {
    await super.goto('/auth/login');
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
   * Get login button locator
   */
  get loginButton() {
    return this.locator(Selectors.auth.loginButton);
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
   * Get register link locator
   */
  get registerLink() {
    return this.locator(Selectors.shared.registerLink);
  }

  /**
   * Perform login with email and password
   *
   * @param email - User email
   * @param password - User password
   */
  async login(email: string, password: string): Promise<void> {
    await this.emailInput.fill(email);
    await this.passwordInput.fill(password);
    await this.loginButton.click();
    await this.waitForNavigation();
  }

  /**
   * Login and wait for specific URL
   *
   * @param email - User email
   * @param password - User password
   * @param expectedUrl - URL pattern to wait for
   */
  async loginAndWaitForUrl(
    email: string,
    password: string,
    expectedUrl: string | RegExp = /\/(home|dashboard)?$/
  ): Promise<void> {
    await this.emailInput.fill(email);
    await this.passwordInput.fill(password);

    await Promise.all([this.page.waitForURL(expectedUrl), this.loginButton.click()]);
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
   * Navigate to register page via link
   */
  async goToRegister(): Promise<void> {
    await this.registerLink.click();
    await this.waitForNavigation();
  }

  /**
   * Verify login page is displayed
   */
  async verifyPageLoaded(): Promise<void> {
    await expect(this.emailInput).toBeVisible();
    await expect(this.passwordInput).toBeVisible();
    await expect(this.loginButton).toBeVisible();
  }
}
