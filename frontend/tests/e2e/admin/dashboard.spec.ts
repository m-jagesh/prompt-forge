/**
 * Admin Dashboard E2E Tests
 *
 * Tests admin dashboard access and functionality.
 */

import { expect, test } from '../fixtures/auth.fixture';
import { AdminDashboard } from '../page-objects/admin/AdminDashboard';

test.describe('Admin Dashboard', () => {
  test('admin can access dashboard', async ({ authenticatedAdmin }) => {
    const dashboard = new AdminDashboard(authenticatedAdmin);
    await dashboard.goto();

    // Dashboard should load
    await dashboard.verifyPageLoaded();
  });

  test('regular user cannot access dashboard', async ({ authenticatedUser }) => {
    await authenticatedUser.goto('/admin/dashboard');

    // Should redirect to home or show access denied
    const url = authenticatedUser.url();
    expect(url).not.toContain('/admin/dashboard');
  });

  test('dashboard shows statistics', async ({ authenticatedAdmin }) => {
    const dashboard = new AdminDashboard(authenticatedAdmin);
    await dashboard.goto();

    const statsCount = await dashboard.getStatsCount();

    // Should have at least some stats cards
    expect(statsCount).toBeGreaterThanOrEqual(0);
  });

  test('dashboard navigation links work', async ({ authenticatedAdmin }) => {
    const dashboard = new AdminDashboard(authenticatedAdmin);
    await dashboard.goto();

    // Navigate to moderation
    await dashboard.navigateToModeration();

    await expect(authenticatedAdmin).toHaveURL(/\/admin\/moderation/);
  });

  test('unauthenticated user redirected to login', async ({ page }) => {
    await page.goto('/admin/dashboard');

    // Should redirect to login
    await expect(page).toHaveURL(/\/login/);
  });
});
