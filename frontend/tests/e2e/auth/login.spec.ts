/**
 * Login Flow E2E Tests
 *
 * Tests the user login flow including validation, error handling, and successful login.
 */

import { expect, test } from '@playwright/test';
import { LoginPage } from '../page-objects/auth/LoginPage';
import { HomePage } from '../page-objects/prompts/HomePage';

test.describe('User Login', () => {
  let loginPage: LoginPage;

  test.beforeEach(async ({ page }) => {
    loginPage = new LoginPage(page);
    await loginPage.goto();
  });

  test('should login with valid credentials', async ({ page }) => {
    await loginPage.loginAndWaitForUrl('usera@test.com', 'Test@123');

    // Should redirect to homepage
    await expect(page).toHaveURL(/\/(home)?$/);

    // Verify user is logged in - check for profile button or logout button
    const profileButton = page.locator('[data-testid="profile-button"]');
    const logoutButton = page.locator('[data-testid="logout-button"]');

    const isLoggedIn =
      (await profileButton.isVisible().catch(() => false)) ||
      (await logoutButton.isVisible().catch(() => false));
    expect(isLoggedIn).toBe(true);
  });

  test('should show error for invalid email format', async ({ page }) => {
    await loginPage.login('not-an-email', 'password123');

    const error = await loginPage.getErrorMessage();
    expect(error.toLowerCase()).toMatch(/email|invalid/);
  });

  test('should show error for empty email', async ({ page }) => {
    await loginPage.passwordInput.fill('password123');
    await loginPage.loginButton.click();

    const error = await loginPage.getErrorMessage();
    expect(error.toLowerCase()).toMatch(/email|required/);
  });

  test('should show error for empty password', async ({ page }) => {
    await loginPage.emailInput.fill('user@example.com');
    await loginPage.loginButton.click();

    const error = await loginPage.getErrorMessage();
    expect(error.toLowerCase()).toMatch(/password|required/);
  });

  test('should show error for incorrect password', async ({ page }) => {
    await loginPage.login('user@example.com', 'WrongPassword123');

    const error = await loginPage.getErrorMessage();
    expect(error.toLowerCase()).toMatch(/password|incorrect|invalid|credentials/);
  });

  test('should show error for non-existent user', async ({ page }) => {
    await loginPage.login('nonexistent@example.com', 'password123');

    const error = await loginPage.getErrorMessage();
    expect(error.toLowerCase()).toMatch(/user|found|exist|credentials/);
  });

  test('should redirect to homepage after successful login', async ({ page }) => {
    const homePage = new HomePage(page);

    await loginPage.loginAndWaitForUrl('user@example.com', 'User123!@#', /\/(home)?$/);

    // Verify we're on homepage and it loaded correctly
    await homePage.verifyPageLoaded();
  });

  test('should be able to navigate to register page', async ({ page }) => {
    await loginPage.goToRegister();

    await expect(page).toHaveURL(/\/auth\/register/);
  });
});
