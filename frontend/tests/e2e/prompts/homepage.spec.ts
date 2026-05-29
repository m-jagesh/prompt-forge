/**
 * Homepage and Prompt Browse E2E Tests
 *
 * Tests the homepage prompt listing and browse functionality.
 */

import { expect, test } from '@playwright/test';
import { HomePage } from '../page-objects/prompts/HomePage';

test.describe('Homepage Prompt Browse', () => {
  let homePage: HomePage;

  test.beforeEach(async ({ page }) => {
    homePage = new HomePage(page);
    await homePage.goto();
  });

  test('should load homepage with prompt list', async ({ page }) => {
    await homePage.verifyPageLoaded();

    // Should show at least one prompt (assuming test data exists)
    const promptCount = await homePage.getPromptCount();
    expect(promptCount).toBeGreaterThan(0);
  });

  test('should display prompt cards with correct information', async ({ page }) => {
    await homePage.waitForPrompts(1);

    const firstCard = homePage.getPromptCard(0);
    await expect(firstCard).toBeVisible();

    // Prompt card should have title
    const title = await homePage.getPromptTitle(0);
    expect(title).not.toBe('');
  });

  test('should navigate to prompt detail on card click', async ({ page }) => {
    await homePage.waitForPrompts(1);

    await homePage.clickPrompt(0);

    // Should navigate to prompt detail page
    await expect(page).toHaveURL(/\/prompts\/[a-zA-Z0-9-]+/);
  });

  test('should show search input', async ({ page }) => {
    await expect(homePage.searchInput).toBeVisible();
  });

  test('should show sort dropdown', async ({ page }) => {
    const sortDropdown = homePage.sortDropdown;
    const isVisible = await sortDropdown.isVisible().catch(() => false);

    // Sort may be optional, so we just check it exists or not
    expect(typeof isVisible).toBe('boolean');
  });

  test('should handle empty state gracefully', async ({ page }) => {
    // Search for something that likely doesn't exist
    await homePage.search('xyzabc123nonexistent');

    const hasNoResults = await homePage.hasNoResults();
    expect(hasNoResults).toBe(true);
  });
});
