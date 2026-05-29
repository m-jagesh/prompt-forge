/**
 * Logout Flow E2E Tests
 *
 * Tests the user logout functionality and session clearing.
 */

import { expect, test } from '@playwright/test';
import { LoginPage } from '../page-objects/auth/LoginPage';
import { logout } from '../utils/helpers';

test.describe('User Logout', () => {
  test.beforeEach(async ({ page }) => {
    // Login first
    const loginPage = new LoginPage(page);
    await loginPage.goto();
    await loginPage.loginAndWaitForUrl('user@example.com', 'User123!@#');
  });

  test('should logout successfully', async ({ page }) => {
    await logout(page);

    // Should redirect to login or homepage
    await expect(page).toHaveURL(/\/(auth\/login|home)?$/);
  });

  test('should clear session after logout', async ({ page }) => {
    await logout(page);

    // Try to access a protected route
    await page.goto('/prompts/submit');

    // Should redirect to login
    await expect(page).toHaveURL(/\/auth\/login/);
  });

  test('should not show user profile after logout', async ({ page }) => {
    await logout(page);

    await page.goto('/');

    // Profile button should not be visible
    const profileButton = page.locator('[data-testid="profile-button"]');
    await expect(profileButton).not.toBeVisible();

    // Login link should be visible
    const loginLink = page.locator('[data-testid="login-link"]');
    await expect(loginLink).toBeVisible();
  });

  test('should be able to login again after logout', async ({ page }) => {
    await logout(page);

    const loginPage = new LoginPage(page);
    await loginPage.goto();
    await loginPage.loginAndWaitForUrl('user@example.com', 'User123!@#');

    await expect(page).toHaveURL(/\/(home)?$/);
  });
});
