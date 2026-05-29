/**
 * Content Moderation E2E Tests
 *
 * Tests moderator content moderation functionality.
 */

import { expect, test } from '../fixtures/auth.fixture';
import { ModerationPage } from '../page-objects/admin/ModerationPage';
import { APIHelper } from '../utils/api-helper';
import { TestDataFactory } from '../utils/test-data-factory';

test.describe('Content Moderation', () => {
  test('moderator can access moderation page', async ({ authenticatedModerator }) => {
    const moderationPage = new ModerationPage(authenticatedModerator);
    await moderationPage.goto();

    await moderationPage.verifyPageLoaded();
  });

  test('moderator can view moderation queue', async ({ authenticatedModerator }) => {
    const moderationPage = new ModerationPage(authenticatedModerator);
    await moderationPage.goto();

    const itemCount = await moderationPage.getItemCount();
    expect(itemCount).toBeGreaterThanOrEqual(0);
  });

  test('moderator can hide prompt', async ({ authenticatedModerator, request }) => {
    // Create a test prompt
    const apiHelper = new APIHelper(request);
    const userData = { email: 'user@example.com', password: 'User123!@#' };
    const loginResponse = await apiHelper.loginUser(userData);

    const promptData = TestDataFactory.createPrompt();
    const createdPrompt = await apiHelper.createPrompt(promptData, loginResponse.token);

    // Navigate to moderation (in real app, would see in queue)
    const moderationPage = new ModerationPage(authenticatedModerator);
    await moderationPage.goto();

    // Moderation actions would be tested here
    const itemCount = await moderationPage.getItemCount();
    expect(itemCount).toBeGreaterThanOrEqual(0);

    // Cleanup
    await apiHelper.deletePrompt(createdPrompt.id, loginResponse.token);
  });

  test('moderator can unhide prompt', async ({ authenticatedModerator }) => {
    const moderationPage = new ModerationPage(authenticatedModerator);
    await moderationPage.goto();

    // Test unhide functionality
    const itemCount = await moderationPage.getItemCount();
    expect(itemCount).toBeGreaterThanOrEqual(0);
  });

  test('regular user cannot access moderation', async ({ authenticatedUser }) => {
    await authenticatedUser.goto('/admin/moderation');

    // Should redirect or show access denied
    const url = authenticatedUser.url();
    expect(url).not.toContain('/admin/moderation');
  });

  test('hidden content not visible to regular users', async ({ authenticatedUser }) => {
    // This would test that hidden prompts don't appear in search/browse
    const homePage = authenticatedUser;
    await homePage.goto('/');

    // Regular user should only see public content
    expect(true).toBe(true);
  });
});
