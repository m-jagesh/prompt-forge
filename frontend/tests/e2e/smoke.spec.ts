/**
 * Smoke Tests - Homepage Basic Functionality
 *
 * These tests verify that the most critical functionality of the homepage works correctly.
 * They should run quickly and catch major issues.
 */

import { expect, test } from '@playwright/test';
import { waitForPageLoad } from './utils/test-helpers';

test.describe('Homepage Smoke Tests', () => {
  test.beforeEach(async ({ page }) => {
    // Navigate to the homepage before each test
    await page.goto('/');
  });

  test('should load homepage successfully', async ({ page }) => {
    // Wait for page to fully load
    await waitForPageLoad(page);

    // Verify the page title contains "PromptVault" or similar
    await expect(page).toHaveTitle(/PromptVault|Prompt/i);
  });

  test('should display main navigation header', async ({ page }) => {
    // Wait for page to load
    await waitForPageLoad(page);

    // Verify header is visible
    const header = page.locator('header');
    await expect(header).toBeVisible();

    // Verify key navigation elements exist (adjust selectors based on actual implementation)
    // These are common navigation items - adjust if needed
    const nav = page.locator('nav');
    await expect(nav).toBeVisible();
  });

  test('should not have console errors on page load', async ({ page }) => {
    const errors: string[] = [];
    const warnings: string[] = [];

    // Capture console messages
    page.on('console', (msg) => {
      if (msg.type() === 'error') {
        errors.push(msg.text());
      }
      if (msg.type() === 'warning') {
        warnings.push(msg.text());
      }
    });

    // Navigate and wait for page load
    await page.goto('/');
    await waitForPageLoad(page);

    // Verify no console errors occurred
    expect(errors, `Console errors found: ${errors.join(', ')}`).toHaveLength(0);
  });

  test('should have responsive viewport', async ({ page }) => {
    // Wait for page to load
    await waitForPageLoad(page);

    // Verify page renders at desktop size
    const viewportSize = page.viewportSize();
    expect(viewportSize?.width).toBeGreaterThanOrEqual(1280);
    expect(viewportSize?.height).toBeGreaterThanOrEqual(720);
  });

  test('should load without network failures', async ({ page }) => {
    const failedRequests: string[] = [];

    // Track failed requests
    page.on('requestfailed', (request) => {
      failedRequests.push(`${request.method()} ${request.url()}`);
    });

    // Navigate and wait
    await page.goto('/');
    await waitForPageLoad(page);

    // Verify no critical requests failed
    // Allow for optional resources (like analytics, ads, etc.) to fail
    const criticalFailures = failedRequests.filter(
      (req) => req.includes('/api/') || req.includes('.js') || req.includes('.css')
    );

    expect(
      criticalFailures,
      `Critical requests failed: ${criticalFailures.join(', ')}`
    ).toHaveLength(0);
  });
});
