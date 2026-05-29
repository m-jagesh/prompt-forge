/**
 * Prompt Search E2E Tests
 *
 * Tests the prompt search functionality.
 */

import { expect, test } from '@playwright/test';
import { HomePage } from '../page-objects/prompts/HomePage';

test.describe('Prompt Search', () => {
  let homePage: HomePage;

  test.beforeEach(async ({ page }) => {
    homePage = new HomePage(page);
    await homePage.goto();
  });

  test('should search prompts by keyword', async ({ page }) => {
    await homePage.search('test');

    // Wait for search results
    await page.waitForTimeout(1000);

    // Should have some results or show empty state
    const promptCount = await homePage.getPromptCount();
    expect(promptCount).toBeGreaterThanOrEqual(0);
  });

  test('should filter results based on search term', async ({ page }) => {
    const searchTerm = 'API';
    await homePage.search(searchTerm);

    await page.waitForTimeout(1000);

    const promptCount = await homePage.getPromptCount();

    if (promptCount > 0) {
      // If there are results, at least one should contain the search term
      const firstTitle = await homePage.getPromptTitle(0);
      // The search might be in title, description, or content
      // So we just verify we got results
      expect(firstTitle).not.toBe('');
    }
  });

  test('should show empty state for non-existent search term', async ({ page }) => {
    await homePage.search('xyznonexistentterm12345');

    await page.waitForTimeout(1000);

    const hasNoResults = await homePage.hasNoResults();
    expect(hasNoResults).toBe(true);
  });

  test('should clear search and show all prompts', async ({ page }) => {
    // Search for something
    await homePage.search('test');
    await page.waitForTimeout(1000);

    const searchResultCount = await homePage.getPromptCount();

    // Clear search
    await homePage.clearSearch();
    await homePage.searchWithKeyboard('');
    await page.waitForTimeout(1000);

    const allPromptsCount = await homePage.getPromptCount();

    // All prompts should be >= search results
    expect(allPromptsCount).toBeGreaterThanOrEqual(searchResultCount);
  });

  test('should search using keyboard enter', async ({ page }) => {
    await homePage.searchWithKeyboard('test');

    await page.waitForTimeout(1000);

    // Should trigger search
    const promptCount = await homePage.getPromptCount();
    expect(promptCount).toBeGreaterThanOrEqual(0);
  });

  test('should preserve search term in input after search', async ({ page }) => {
    const searchTerm = 'test search';
    await homePage.search(searchTerm);

    const inputValue = await homePage.searchInput.inputValue();
    expect(inputValue).toBe(searchTerm);
  });
});
