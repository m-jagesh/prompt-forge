/**
 * Base Page Object Class
 *
 * All page objects should extend this base class to inherit common functionality
 * and maintain consistency across the test suite.
 */

import { Locator, Page } from '@playwright/test';

export abstract class BasePage {
  constructor(protected page: Page) {}

  /**
   * Navigate to a specific path and wait for page load
   *
   * @param path - The path to navigate to (e.g., '/login', '/prompts')
   */
  async goto(path: string): Promise<void> {
    await this.page.goto(path);
    await this.waitForPageLoad();
  }

  /**
   * Wait for the page to fully load including network activity
   */
  async waitForPageLoad(): Promise<void> {
    await this.page.waitForLoadState('networkidle');
    await this.page.waitForLoadState('domcontentloaded');
  }

  /**
   * Get a locator for a selector
   *
   * @param selector - CSS selector or data-testid
   * @returns Playwright Locator
   */
  protected locator(selector: string): Locator {
    return this.page.locator(selector);
  }

  /**
   * Fill a form field with a value
   *
   * @param selector - CSS selector or data-testid
   * @param value - Value to fill
   */
  protected async fill(selector: string, value: string): Promise<void> {
    await this.locator(selector).fill(value);
  }

  /**
   * Click an element
   *
   * @param selector - CSS selector or data-testid
   */
  protected async click(selector: string): Promise<void> {
    await this.locator(selector).click();
  }

  /**
   * Get text content of an element
   *
   * @param selector - CSS selector or data-testid
   * @returns Text content or empty string if not found
   */
  protected async getText(selector: string): Promise<string> {
    const text = await this.locator(selector).textContent();
    return text?.trim() || '';
  }

  /**
   * Check if an element is visible
   *
   * @param selector - CSS selector or data-testid
   * @returns True if visible, false otherwise
   */
  protected async isVisible(selector: string): Promise<boolean> {
    try {
      await this.locator(selector).waitFor({ state: 'visible', timeout: 5000 });
      return true;
    } catch {
      return false;
    }
  }

  /**
   * Wait for an element to be visible
   *
   * @param selector - CSS selector or data-testid
   * @param timeout - Maximum time to wait in milliseconds
   */
  protected async waitForElement(selector: string, timeout = 10000): Promise<void> {
    await this.locator(selector).waitFor({ state: 'visible', timeout });
  }

  /**
   * Wait for navigation to complete
   */
  protected async waitForNavigation(): Promise<void> {
    await this.page.waitForLoadState('networkidle');
  }
}
