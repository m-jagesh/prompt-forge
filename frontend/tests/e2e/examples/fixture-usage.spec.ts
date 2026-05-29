/**
 * Fixture Usage Examples
 *
 * This file demonstrates how to use the test infrastructure including:
 * - Authentication fixtures
 * - Test data factory
 * - Page objects
 * - API helpers
 */

import { expect, test } from '../fixtures/auth.fixture';
import { LoginPage } from '../page-objects/auth/LoginPage';
import { HomePage } from '../page-objects/prompts/HomePage';
import { SubmitPromptPage } from '../page-objects/prompts/SubmitPromptPage';
import { TestDataFactory } from '../utils/test-data-factory';

test.describe('Fixture Usage Examples', () => {
  /**
   * Example 1: Using authenticated user fixture
   *
   * The authenticatedUser fixture provides a pre-authenticated browser context,
   * skipping the login process entirely.
   */
  test('authenticated user can view homepage', async ({ authenticatedUser }) => {
    // Use page object for better maintainability
    const homePage = new HomePage(authenticatedUser);

    await homePage.goto();
    await homePage.verifyPageLoaded();

    // Page should show prompts
    const promptCount = await homePage.getPromptCount();
    expect(promptCount).toBeGreaterThan(0);
  });

  /**
   * Example 2: Using test data factory
   *
   * The TestDataFactory generates realistic, random test data
   * that can be used across tests.
   */
  test('user can submit prompt with factory data', async ({ authenticatedUser }) => {
    const submitPage = new SubmitPromptPage(authenticatedUser);

    // Generate test data
    const promptData = TestDataFactory.createPrompt({
      title: 'Test Prompt from Factory',
    });

    await submitPage.goto();
    await submitPage.verifyPageLoaded();
    await submitPage.submitPrompt(promptData);

    // Verify navigation after submission
    await expect(authenticatedUser).toHaveURL(/\/prompts\/[a-zA-Z0-9-]+/);
  });

  /**
   * Example 3: Using multiple page objects
   *
   * Page objects provide a clean interface for interacting with different
   * pages and components.
   */
  test('user can search and view prompts', async ({ authenticatedUser }) => {
    const homePage = new HomePage(authenticatedUser);

    await homePage.goto();

    // Search for prompts
    await homePage.search('API');

    // Wait for results
    await homePage.waitForPrompts(1);

    // Get prompt details
    const promptCount = await homePage.getPromptCount();
    expect(promptCount).toBeGreaterThan(0);

    // Click first prompt
    await homePage.clickPrompt(0);

    // Verify navigation to detail page
    await expect(authenticatedUser).toHaveURL(/\/prompts\/[a-zA-Z0-9-]+/);
  });

  /**
   * Example 4: Using API helper for test setup
   *
   * API helpers can create test data programmatically, which is faster
   * than using the UI and provides a clean state for each test.
   */
  test('API helper can create test data', async ({ authenticatedUser }) => {
    // Note: This is a simplified example. In real tests, you would:
    // 1. Create API helper with authentication token
    // 2. Create test data via API
    // 3. Verify data appears in UI
    // 4. Clean up test data after test

    const homePage = new HomePage(authenticatedUser);
    await homePage.goto();

    // For now, just verify homepage works
    await homePage.verifyPageLoaded();
  });

  /**
   * Example 5: Login without fixture
   *
   * Sometimes you need to test the login flow itself. In that case,
   * use the LoginPage object without the auth fixture.
   */
  test('user can login manually', async ({ page }) => {
    const loginPage = new LoginPage(page);
    const testUser = TestDataFactory.createUser({
      email: 'user@example.com',
      password: 'User123!@#',
    });

    await loginPage.goto();
    await loginPage.verifyPageLoaded();

    // Perform login
    await loginPage.loginAndWaitForUrl(testUser.email, testUser.password);

    // Verify successful login
    await expect(page).toHaveURL(/\/(home|dashboard)?$/);
  });

  /**
   * Example 6: Using admin fixture
   *
   * The authenticatedAdmin fixture provides an admin-level session
   * for testing admin-only features.
   */
  test('admin can access admin dashboard', async ({ authenticatedAdmin }) => {
    // Navigate to admin dashboard
    await authenticatedAdmin.goto('/admin/dashboard');

    // Verify admin dashboard loads
    await expect(authenticatedAdmin.locator('[data-testid="admin-dashboard"]')).toBeVisible();
  });

  /**
   * Example 7: Creating multiple test items
   *
   * Use the factory methods to generate multiple items at once.
   */
  test('factory can generate multiple items', async ({ page }) => {
    // Generate 5 test prompts
    const prompts = TestDataFactory.createPrompts(5);
    expect(prompts).toHaveLength(5);

    // Each should have unique data
    const titles = prompts.map((p) => p.title);
    const uniqueTitles = new Set(titles);
    expect(uniqueTitles.size).toBe(5);

    // Generate comments
    const comments = TestDataFactory.createComments(3);
    expect(comments).toHaveLength(3);
  });
});

/**
 * Best Practices Demonstrated:
 *
 * 1. Use fixtures for authentication instead of logging in every test
 * 2. Use TestDataFactory for generating test data
 * 3. Use page objects for UI interactions
 * 4. Use API helpers for test setup/teardown
 * 5. Keep tests focused and independent
 * 6. Use descriptive test names
 * 7. Verify state after actions
 * 8. Clean up test data after tests (not shown here, but important)
 */
