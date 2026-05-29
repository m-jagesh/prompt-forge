/**
 * Password Reset Flow E2E Tests
 *
 * Tests the password reset request functionality.
 */

import { expect, test } from '@playwright/test';
import { PasswordResetPage } from '../page-objects/auth/PasswordResetPage';

test.describe('Password Reset', () => {
  let resetPage: PasswordResetPage;

  test.beforeEach(async ({ page }) => {
    resetPage = new PasswordResetPage(page);
    await resetPage.goto();
  });

  test('should request password reset with valid email', async ({ page }) => {
    await resetPage.requestReset('user@example.com');

    const success = await resetPage.getSuccessMessage();
    expect(success.toLowerCase()).toMatch(/email|sent|check|instructions/);
  });

  test('should show error for invalid email format', async ({ page }) => {
    await resetPage.requestReset('invalid-email');

    const error = await resetPage.getErrorMessage();
    expect(error.toLowerCase()).toMatch(/email|invalid|format/);
  });

  test('should show error for empty email', async ({ page }) => {
    await resetPage.resetButton.click();

    const error = await resetPage.getErrorMessage();
    expect(error.toLowerCase()).toMatch(/email|required/);
  });

  test('should handle non-existent email gracefully', async ({ page }) => {
    // For security, most apps show success even for non-existent emails
    await resetPage.requestReset('nonexistent@example.com');

    // Should either show success or error depending on app's security policy
    const success = await resetPage.getSuccessMessage();
    const error = await resetPage.getErrorMessage();

    expect(success || error).toBeTruthy();
  });

  test('should display password reset page correctly', async ({ page }) => {
    await resetPage.verifyPageLoaded();

    await expect(resetPage.emailInput).toBeVisible();
    await expect(resetPage.resetButton).toBeVisible();
  });
});
