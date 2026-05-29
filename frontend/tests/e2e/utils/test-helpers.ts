/**
 * Base Test Utilities for Playwright E2E Tests
 *
 * This file contains common helper functions that can be used across all E2E tests
 * to reduce code duplication and improve maintainability.
 */

import { Page, expect } from '@playwright/test';

/**
 * Wait for the page to fully load including network activity
 *
 * @param page - Playwright page object
 * @param timeout - Maximum time to wait in milliseconds (default: 10000)
 *
 * @example
 * await waitForPageLoad(page);
 */
export async function waitForPageLoad(page: Page, timeout = 10000): Promise<void> {
  await page.waitForLoadState('networkidle', { timeout });
  await page.waitForLoadState('domcontentloaded', { timeout });
}

/**
 * Clear all browser state including cookies, local storage, and session storage
 *
 * @param page - Playwright page object
 *
 * @example
 * await clearBrowserState(page);
 */
export async function clearBrowserState(page: Page): Promise<void> {
  await page.context().clearCookies();
  await page.evaluate(() => {
    localStorage.clear();
    sessionStorage.clear();
  });
}

/**
 * Take a screenshot with a custom name
 *
 * @param page - Playwright page object
 * @param name - Name for the screenshot file
 * @param path - Optional custom path for the screenshot
 *
 * @example
 * await takeScreenshot(page, 'homepage-error');
 */
export async function takeScreenshot(page: Page, name: string, path?: string): Promise<void> {
  const screenshotPath = path || `screenshots/${name}-${Date.now()}.png`;
  await page.screenshot({ path: screenshotPath, fullPage: true });
}

/**
 * Get element text with automatic retry logic
 *
 * @param page - Playwright page object
 * @param selector - CSS selector or locator string
 * @param timeout - Maximum time to wait in milliseconds (default: 5000)
 * @returns The text content of the element
 *
 * @example
 * const title = await getElementText(page, 'h1.page-title');
 */
export async function getElementText(
  page: Page,
  selector: string,
  timeout = 5000
): Promise<string> {
  const element = page.locator(selector);
  await element.waitFor({ state: 'visible', timeout });
  const text = await element.textContent();
  return text?.trim() || '';
}

/**
 * Click an element and wait for navigation or network idle
 *
 * @param page - Playwright page object
 * @param selector - CSS selector or locator string
 * @param waitForNavigation - Whether to wait for navigation after click (default: false)
 *
 * @example
 * await clickAndWait(page, 'button.submit', true);
 */
export async function clickAndWait(
  page: Page,
  selector: string,
  waitForNavigation = false
): Promise<void> {
  const element = page.locator(selector);
  await element.waitFor({ state: 'visible' });

  if (waitForNavigation) {
    await Promise.all([page.waitForNavigation({ waitUntil: 'networkidle' }), element.click()]);
  } else {
    await element.click();
    await page.waitForLoadState('networkidle');
  }
}

/**
 * Wait for an element to be visible with custom timeout
 *
 * @param page - Playwright page object
 * @param selector - CSS selector or locator string
 * @param timeout - Maximum time to wait in milliseconds (default: 10000)
 *
 * @example
 * await waitForElement(page, '.loading-spinner', 5000);
 */
export async function waitForElement(page: Page, selector: string, timeout = 10000): Promise<void> {
  await page.locator(selector).waitFor({ state: 'visible', timeout });
}

/**
 * Check if an element exists without throwing an error
 *
 * @param page - Playwright page object
 * @param selector - CSS selector or locator string
 * @returns True if element exists, false otherwise
 *
 * @example
 * const hasError = await elementExists(page, '.error-message');
 */
export async function elementExists(page: Page, selector: string): Promise<boolean> {
  try {
    const element = page.locator(selector);
    await element.waitFor({ state: 'attached', timeout: 1000 });
    return true;
  } catch {
    return false;
  }
}

/**
 * Fill a form field with retry logic
 *
 * @param page - Playwright page object
 * @param selector - CSS selector or locator string
 * @param value - Value to fill into the field
 *
 * @example
 * await fillField(page, '#email', 'test@example.com');
 */
export async function fillField(page: Page, selector: string, value: string): Promise<void> {
  const field = page.locator(selector);
  await field.waitFor({ state: 'visible' });
  await field.fill(value);
  await expect(field).toHaveValue(value);
}

/**
 * Wait for API response with specific URL pattern
 *
 * @param page - Playwright page object
 * @param urlPattern - URL pattern to match (string or RegExp)
 * @param timeout - Maximum time to wait in milliseconds (default: 10000)
 * @returns The response object
 *
 * @example
 * const response = await waitForApiResponse(page, '/api/v2/prompts');
 */
export async function waitForApiResponse(page: Page, urlPattern: string | RegExp, timeout = 10000) {
  return await page.waitForResponse(
    (response) => {
      const url = response.url();
      if (typeof urlPattern === 'string') {
        return url.includes(urlPattern);
      }
      return urlPattern.test(url);
    },
    { timeout }
  );
}
