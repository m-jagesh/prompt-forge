/**
 * Prompt Delete E2E Tests
 *
 * Tests prompt deletion functionality and permissions.
 */

import { expect, test } from '../fixtures/auth.fixture';
import { HomePage } from '../page-objects/prompts/HomePage';
import { PromptDetailPage } from '../page-objects/prompts/PromptDetailPage';
import { APIHelper } from '../utils/api-helper';
import { TestDataFactory } from '../utils/test-data-factory';

test.describe('Prompt Delete', () => {
  test('owner can delete their prompt', async ({ authenticatedUser, request }) => {
    const apiHelper = new APIHelper(request);
    const userData = { email: 'user@example.com', password: 'User123!@#' };
    const loginResponse = await apiHelper.loginUser(userData);

    const promptData = TestDataFactory.createPrompt();
    const createdPrompt = await apiHelper.createPrompt(promptData, loginResponse.token);

    // Navigate to prompt detail
    const detailPage = new PromptDetailPage(authenticatedUser);
    await detailPage.gotoPrompt(createdPrompt.id);

    // Delete the prompt
    await detailPage.deletePrompt();

    // Should redirect to homepage or list
    await expect(authenticatedUser).toHaveURL(/\/(home|prompts)?$/);
  });

  test('delete shows confirmation dialog', async ({ authenticatedUser, request }) => {
    const apiHelper = new APIHelper(request);
    const userData = { email: 'user@example.com', password: 'User123!@#' };
    const loginResponse = await apiHelper.loginUser(userData);

    const promptData = TestDataFactory.createPrompt();
    const createdPrompt = await apiHelper.createPrompt(promptData, loginResponse.token);

    const detailPage = new PromptDetailPage(authenticatedUser);
    await detailPage.gotoPrompt(createdPrompt.id);

    // Click delete button
    await detailPage.deleteButton.click();

    // Modal should appear
    const modal = authenticatedUser.locator('[data-testid="modal"]');
    await expect(modal).toBeVisible();

    // Cancel deletion
    const cancelButton = authenticatedUser.locator('[data-testid="modal-cancel"]');
    await cancelButton.click();

    // Should still be on detail page
    await expect(authenticatedUser).toHaveURL(new RegExp(createdPrompt.id));

    await apiHelper.deletePrompt(createdPrompt.id, loginResponse.token);
  });

  test('prompt removed from list after deletion', async ({ authenticatedUser, request }) => {
    const apiHelper = new APIHelper(request);
    const userData = { email: 'user@example.com', password: 'User123!@#' };
    const loginResponse = await apiHelper.loginUser(userData);

    const promptData = TestDataFactory.createPrompt({
      title: 'Unique Delete Test ' + Date.now(),
    });
    const createdPrompt = await apiHelper.createPrompt(promptData, loginResponse.token);

    // Delete via UI
    const detailPage = new PromptDetailPage(authenticatedUser);
    await detailPage.gotoPrompt(createdPrompt.id);
    await detailPage.deletePrompt();

    // Search for the prompt
    const homePage = new HomePage(authenticatedUser);
    await homePage.goto();
    await homePage.search(promptData.title);
    await authenticatedUser.waitForTimeout(1000);

    // Should not find it
    const hasNoResults = await homePage.hasNoResults();
    expect(hasNoResults).toBe(true);
  });
});
