/**
 * Helper Functions for E2E Tests
 *
 * Common helper functions for test actions and navigation.
 * These complement the test-helpers.ts utilities with higher-level actions.
 */

import { Page } from '@playwright/test';

/**
 * Navigate to a specific page and wait for it to load
 *
 * @param page - Playwright page object
 * @param url - URL or path to navigate to
 *
 * @example
 * await navigateToPage(page, '/login');
 */
export async function navigateToPage(page: Page, url: string): Promise<void> {
  await page.goto(url);
  await page.waitForLoadState('networkidle');
  await page.waitForLoadState('domcontentloaded');
}

/**
 * Fill a form with multiple fields
 *
 * @param page - Playwright page object
 * @param formData - Object with selector keys and value values
 *
 * @example
 * await fillForm(page, {
 *   '[data-testid="email-input"]': 'test@example.com',
 *   '[data-testid="password-input"]': 'password123'
 * });
 */
export async function fillForm(page: Page, formData: Record<string, string>): Promise<void> {
  for (const [selector, value] of Object.entries(formData)) {
    await page.locator(selector).fill(value);
  }
}

/**
 * Click an element and wait for navigation to complete
 *
 * @param page - Playwright page object
 * @param selector - CSS selector or data-testid
 * @param waitForUrl - Optional URL pattern to wait for
 *
 * @example
 * await clickAndNavigate(page, '[data-testid="login-button"]', '/dashboard');
 */
export async function clickAndNavigate(
  page: Page,
  selector: string,
  waitForUrl?: string | RegExp
): Promise<void> {
  if (waitForUrl) {
    await Promise.all([page.waitForURL(waitForUrl), page.locator(selector).click()]);
  } else {
    await page.locator(selector).click();
    await page.waitForLoadState('networkidle');
  }
}

/**
 * Wait for a specific API response
 *
 * @param page - Playwright page object
 * @param endpoint - API endpoint to wait for (string or RegExp)
 * @param timeout - Maximum time to wait in milliseconds
 * @returns The response object
 *
 * @example
 * const response = await waitForApiResponse(page, '/api/v2/prompts');
 */
export async function waitForApiResponse(page: Page, endpoint: string | RegExp, timeout = 10000) {
  return await page.waitForResponse(
    (response) => {
      const url = response.url();
      if (typeof endpoint === 'string') {
        return url.includes(endpoint);
      }
      return endpoint.test(url);
    },
    { timeout }
  );
}

/**
 * Login helper - performs login via UI
 *
 * @param page - Playwright page object
 * @param email - User email
 * @param password - User password
 *
 * @example
 * await login(page, 'user@example.com', 'password123');
 */
export async function login(page: Page, email: string, password: string): Promise<void> {
  await navigateToPage(page, '/login');

  await page.locator('[data-testid="email-input"]').fill(email);
  await page.locator('[data-testid="password-input"]').fill(password);

  await Promise.all([
    page.waitForURL(/\/(home|dashboard)?$/),
    page.locator('[data-testid="login-button"]').click(),
  ]);
}

/**
 * Logout helper - performs logout via UI
 *
 * @param page - Playwright page object
 *
 * @example
 * await logout(page);
 */
export async function logout(page: Page): Promise<void> {
  // Click profile/menu button if needed
  const profileButton = page.locator('[data-testid="profile-button"]');
  if (await profileButton.isVisible()) {
    await profileButton.click();
  }

  // Click logout
  await page.locator('[data-testid="logout-button"]').click();
  await page.waitForURL('/login');
}

/**
 * Wait for a toast message to appear and optionally verify its content
 *
 * @param page - Playwright page object
 * @param expectedMessage - Optional message text to verify
 * @returns The toast message text
 *
 * @example
 * const message = await waitForToast(page, 'Login successful');
 */
export async function waitForToast(page: Page, expectedMessage?: string): Promise<string> {
  const toast = page.locator('[data-testid="toast"]');
  await toast.waitFor({ state: 'visible', timeout: 5000 });

  const messageElement = page.locator('[data-testid="toast-message"]');
  const message = await messageElement.textContent();
  const messageText = message?.trim() || '';

  if (expectedMessage && !messageText.includes(expectedMessage)) {
    throw new Error(
      `Expected toast message to contain "${expectedMessage}", but got "${messageText}"`
    );
  }

  return messageText;
}

/**
 * Wait for a modal to appear
 *
 * @param page - Playwright page object
 * @param timeout - Maximum time to wait in milliseconds
 *
 * @example
 * await waitForModal(page);
 */
export async function waitForModal(page: Page, timeout = 5000): Promise<void> {
  await page.locator('[data-testid="modal"]').waitFor({ state: 'visible', timeout });
}

/**
 * Close a modal by clicking the close button
 *
 * @param page - Playwright page object
 *
 * @example
 * await closeModal(page);
 */
export async function closeModal(page: Page): Promise<void> {
  await page.locator('[data-testid="modal-close"]').click();
  await page.locator('[data-testid="modal"]').waitFor({ state: 'hidden' });
}

/**
 * Wait for loading spinner to disappear
 *
 * @param page - Playwright page object
 * @param timeout - Maximum time to wait in milliseconds
 *
 * @example
 * await waitForLoadingToComplete(page);
 */
export async function waitForLoadingToComplete(page: Page, timeout = 30000): Promise<void> {
  const spinner = page.locator('[data-testid="loading-spinner"]');

  // First check if spinner exists
  try {
    await spinner.waitFor({ state: 'attached', timeout: 1000 });
    // If it exists, wait for it to disappear
    await spinner.waitFor({ state: 'hidden', timeout });
  } catch {
    // Spinner never appeared or already gone - this is fine
  }
}

/**
 * Scroll element into view
 *
 * @param page - Playwright page object
 * @param selector - CSS selector or data-testid
 *
 * @example
 * await scrollIntoView(page, '[data-testid="footer"]');
 */
export async function scrollIntoView(page: Page, selector: string): Promise<void> {
  await page.locator(selector).scrollIntoViewIfNeeded();
}

/**
 * Take a screenshot with automatic naming
 *
 * @param page - Playwright page object
 * @param name - Name for the screenshot
 *
 * @example
 * await takeScreenshot(page, 'login-page');
 */
export async function takeScreenshot(page: Page, name: string): Promise<void> {
  await page.screenshot({
    path: `test-results/screenshots/${name}-${Date.now()}.png`,
    fullPage: true,
  });
}
