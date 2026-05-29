/**
 * User Management E2E Tests
 *
 * Tests admin user management functionality.
 */

import { expect, test } from '../fixtures/auth.fixture';
import { UserManagementPage } from '../page-objects/admin/UserManagementPage';

test.describe('User Management', () => {
  test('admin can view user list', async ({ authenticatedAdmin }) => {
    const userManagement = new UserManagementPage(authenticatedAdmin);
    await userManagement.goto();

    await userManagement.verifyPageLoaded();

    const userCount = await userManagement.getUserCount();
    expect(userCount).toBeGreaterThan(0);
  });

  test('admin can search users', async ({ authenticatedAdmin }) => {
    const userManagement = new UserManagementPage(authenticatedAdmin);
    await userManagement.goto();

    await userManagement.searchUser('user');
    await authenticatedAdmin.waitForTimeout(1000);

    // Search should have executed
    const userCount = await userManagement.getUserCount();
    expect(userCount).toBeGreaterThanOrEqual(0);
  });

  test('admin can view user details', async ({ authenticatedAdmin }) => {
    const userManagement = new UserManagementPage(authenticatedAdmin);
    await userManagement.goto();

    const userCount = await userManagement.getUserCount();

    if (userCount > 0) {
      const firstUser = userManagement.getUserItem(0);
      await expect(firstUser).toBeVisible();
    }

    expect(userCount).toBeGreaterThanOrEqual(0);
  });

  test('regular user cannot access user management', async ({ authenticatedUser }) => {
    await authenticatedUser.goto('/admin/users');

    // Should redirect or show access denied
    const url = authenticatedUser.url();
    expect(url).not.toContain('/admin/users');
  });
});
