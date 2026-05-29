/**
 * Authentication Fixture
 *
 * Provides pre-authenticated browser contexts for different user roles.
 * Uses storage state files created during global setup.
 */

import { test as base } from '@playwright/test';
import path from 'path';

type AuthFixtures = {
  authenticatedUser: any;
  authenticatedAdmin: any;
  authenticatedModerator: any;
};

export const test = base.extend<AuthFixtures>({
  /**
   * Authenticated regular user context
   */
  authenticatedUser: async ({ browser }, use) => {
    const storageStatePath = path.join(__dirname, '../.auth/user.json');

    try {
      const context = await browser.newContext({
        storageState: storageStatePath,
      });
      const page = await context.newPage();
      await use(page);
      await context.close();
    } catch (error) {
      console.warn('Failed to load user storage state. Run global setup first:', error);
      // Fallback to unauthenticated context
      const context = await browser.newContext();
      const page = await context.newPage();
      await use(page);
      await context.close();
    }
  },

  /**
   * Authenticated admin context
   */
  authenticatedAdmin: async ({ browser }, use) => {
    const storageStatePath = path.join(__dirname, '../.auth/admin.json');

    try {
      const context = await browser.newContext({
        storageState: storageStatePath,
      });
      const page = await context.newPage();
      await use(page);
      await context.close();
    } catch (error) {
      console.warn('Failed to load admin storage state. Run global setup first:', error);
      const context = await browser.newContext();
      const page = await context.newPage();
      await use(page);
      await context.close();
    }
  },

  /**
   * Authenticated moderator context
   */
  authenticatedModerator: async ({ browser }, use) => {
    const storageStatePath = path.join(__dirname, '../.auth/moderator.json');

    try {
      const context = await browser.newContext({
        storageState: storageStatePath,
      });
      const page = await context.newPage();
      await use(page);
      await context.close();
    } catch (error) {
      console.warn('Failed to load moderator storage state. Run global setup first:', error);
      const context = await browser.newContext();
      const page = await context.newPage();
      await use(page);
      await context.close();
    }
  },
});

export { expect } from '@playwright/test';
