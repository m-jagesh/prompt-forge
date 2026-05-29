/**
 * Prompt Edit E2E Tests
 *
 * Tests prompt editing functionality and permissions.
 */

import { expect, test } from '../fixtures/auth.fixture';
import { EditPromptPage } from '../page-objects/prompts/EditPromptPage';
import { APIHelper } from '../utils/api-helper';
import { TestDataFactory } from '../utils/test-data-factory';

test.describe('Prompt Edit', () => {
  test('owner can edit their prompt', async ({ authenticatedUser, request }) => {
    // Create a prompt via API first
    const apiHelper = new APIHelper(request);
    const userData = { email: 'user@example.com', password: 'User123!@#' };
    const loginResponse = await apiHelper.loginUser(userData);

    const promptData = TestDataFactory.createPrompt();
    const createdPrompt = await apiHelper.createPrompt(promptData, loginResponse.token);

    // Edit the prompt
    const editPage = new EditPromptPage(authenticatedUser);
    await editPage.gotoEdit(createdPrompt.id);

    const updatedData = {
      title: 'Updated Title ' + Date.now(),
    };

    await editPage.updatePrompt(updatedData);

    // Should redirect to detail page
    await expect(authenticatedUser).toHaveURL(/\/prompts\//);

    // Cleanup
    await apiHelper.deletePrompt(createdPrompt.id, loginResponse.token);
  });

  test('owner can save changes to prompt', async ({ authenticatedUser, request }) => {
    const apiHelper = new APIHelper(request);
    const userData = { email: 'user@example.com', password: 'User123!@#' };
    const loginResponse = await apiHelper.loginUser(userData);

    const promptData = TestDataFactory.createPrompt();
    const createdPrompt = await apiHelper.createPrompt(promptData, loginResponse.token);

    const editPage = new EditPromptPage(authenticatedUser);
    await editPage.gotoEdit(createdPrompt.id);

    const newTitle = 'Edited Title ' + Date.now();
    await editPage.titleInput.clear();
    await editPage.titleInput.fill(newTitle);
    await editPage.saveButton.click();

    await authenticatedUser.waitForTimeout(1000);

    // Verify we're redirected
    const url = authenticatedUser.url();
    expect(url).toContain('/prompts/');

    await apiHelper.deletePrompt(createdPrompt.id, loginResponse.token);
  });

  test('edit page displays current prompt data', async ({ authenticatedUser, request }) => {
    const apiHelper = new APIHelper(request);
    const userData = { email: 'user@example.com', password: 'User123!@#' };
    const loginResponse = await apiHelper.loginUser(userData);

    const promptData = TestDataFactory.createPrompt();
    const createdPrompt = await apiHelper.createPrompt(promptData, loginResponse.token);

    const editPage = new EditPromptPage(authenticatedUser);
    await editPage.gotoEdit(createdPrompt.id);

    // Verify form is populated
    await editPage.verifyPageLoaded();

    const titleValue = await editPage.titleInput.inputValue();
    expect(titleValue).toBe(promptData.title);

    await apiHelper.deletePrompt(createdPrompt.id, loginResponse.token);
  });
});
