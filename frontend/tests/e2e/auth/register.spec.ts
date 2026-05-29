/**
 * Registration Flow E2E Tests
 *
 * Tests the user registration flow including validation and success cases.
 */

import { expect, test } from '@playwright/test';
import { RegisterPage } from '../page-objects/auth/RegisterPage';
import { TestDataFactory } from '../utils/test-data-factory';

test.describe('User Registration', () => {
  let registerPage: RegisterPage;

  test.beforeEach(async ({ page }) => {
    registerPage = new RegisterPage(page);
    await registerPage.goto();
  });

  test('should register with valid credentials', async ({ page }) => {
    const userData = TestDataFactory.createUser();

    await registerPage.register(userData);

    // Should redirect to verification or login page
    await expect(page).toHaveURL(/\/(login|verify-email|home)/);
  });

  test('should show error for invalid email format', async ({ page }) => {
    const userData = TestDataFactory.createUser({
      email: 'invalid-email-format',
    });

    await registerPage.register(userData);

    const error = await registerPage.getErrorMessage();
    expect(error.toLowerCase()).toContain('email');
  });

  test('should show error for weak password', async ({ page }) => {
    const userData = TestDataFactory.createUser({
      password: '123', // Weak password
    });

    await registerPage.register(userData);

    const error = await registerPage.getErrorMessage();
    expect(error.toLowerCase()).toMatch(/password|weak|strong/);
  });

  test('should show error for empty display name', async ({ page }) => {
    const userData = TestDataFactory.createUser({
      displayName: '',
    });

    await registerPage.emailInput.fill(userData.email);
    await registerPage.passwordInput.fill(userData.password);
    await registerPage.displayNameInput.fill(userData.displayName);
    await registerPage.registerButton.click();

    const error = await registerPage.getErrorMessage();
    expect(error.toLowerCase()).toMatch(/name|required/);
  });

  test('should show error for duplicate email', async ({ page }) => {
    // Using well-known test user email
    const userData = TestDataFactory.createUser({
      email: 'user@example.com', // Already exists
    });

    await registerPage.register(userData);

    const error = await registerPage.getErrorMessage();
    expect(error.toLowerCase()).toMatch(/exists|already|taken/);
  });
});
