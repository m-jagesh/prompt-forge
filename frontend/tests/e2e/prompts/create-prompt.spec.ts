/**
 * Prompt Creation E2E Tests
 *
 * Tests the prompt submission and creation flow.
 */

import { expect, test } from '../fixtures/auth.fixture';
import { HomePage } from '../page-objects/prompts/HomePage';
import { SubmitPromptPage } from '../page-objects/prompts/SubmitPromptPage';
import { TestDataFactory } from '../utils/test-data-factory';

test.describe('Prompt Creation', () => {
  test('authenticated user can submit new prompt', async ({ authenticatedUser }) => {
    const submitPage = new SubmitPromptPage(authenticatedUser);
    const promptData = TestDataFactory.createPrompt();

    await submitPage.goto();
    await submitPage.verifyPageLoaded();
    await submitPage.submitPrompt(promptData);

    // Should redirect to prompt detail or list
    await expect(authenticatedUser).toHaveURL(/\/(prompts|home)/);
  });

  test('should show validation error for empty title', async ({ authenticatedUser }) => {
    const submitPage = new SubmitPromptPage(authenticatedUser);
    const promptData = TestDataFactory.createPrompt({
      title: '',
    });

    await submitPage.goto();
    await submitPage.titleInput.fill(promptData.title);
    await submitPage.descriptionInput.fill(promptData.description);
    await submitPage.promptTextInput.fill(promptData.promptText);
    await submitPage.submitButton.click();

    // Should show validation error
    await authenticatedUser.waitForTimeout(1000);

    // Either inline error or still on same page
    const currentUrl = authenticatedUser.url();
    expect(currentUrl).toContain('/submit');
  });

  test('should show validation error for empty prompt text', async ({ authenticatedUser }) => {
    const submitPage = new SubmitPromptPage(authenticatedUser);
    const promptData = TestDataFactory.createPrompt({
      promptText: '',
    });

    await submitPage.goto();
    await submitPage.titleInput.fill(promptData.title);
    await submitPage.descriptionInput.fill(promptData.description);
    await submitPage.promptTextInput.fill(promptData.promptText);
    await submitPage.submitButton.click();

    await authenticatedUser.waitForTimeout(1000);

    const currentUrl = authenticatedUser.url();
    expect(currentUrl).toContain('/submit');
  });

  test('prompt appears in list after submission', async ({ authenticatedUser }) => {
    const submitPage = new SubmitPromptPage(authenticatedUser);
    const homePage = new HomePage(authenticatedUser);
    const promptData = TestDataFactory.createPrompt();

    await submitPage.goto();
    await submitPage.submitPrompt(promptData);

    // Navigate to homepage
    await homePage.goto();
    await homePage.waitForPrompts(1);

    // Search for the new prompt
    await homePage.search(promptData.title);
    await authenticatedUser.waitForTimeout(1000);

    const promptCount = await homePage.getPromptCount();
    expect(promptCount).toBeGreaterThan(0);
  });

  test('unauthenticated user cannot access submit page', async ({ page }) => {
    await page.goto('/submit');

    // Should redirect to login
    await expect(page).toHaveURL(/\/auth\/login/);
  });
});
