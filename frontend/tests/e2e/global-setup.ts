/**
 * Global Setup for Playwright E2E Tests
 *
 * This script runs once before all tests to create authenticated storage states
 * for different user roles. These storage states are then reused across tests
 * to avoid repeated login actions.
 *
 * IMPORTANT: This requires test users to exist in the database:
 * - user@example.com (regular user)
 * - admin@example.com (admin)
 * - moderator@example.com (moderator)
 *
 * Create these users manually or via a database seed script before running tests.
 */

import { chromium, FullConfig } from '@playwright/test';
import fs from 'fs';
import path from 'path';
import { fileURLToPath } from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

async function globalSetup(config: FullConfig) {
  const baseURL = config.use?.baseURL || 'http://localhost:8080';
  const browser = await chromium.launch();
  const authDir = path.join(__dirname, '.auth');

  // Ensure .auth directory exists
  if (!fs.existsSync(authDir)) {
    fs.mkdirSync(authDir, { recursive: true });
  }

  console.log('🔐 Setting up authenticated storage states...');

  // Setup regular user
  try {
    console.log('  → Creating regular user session...');
    const context = await browser.newContext();
    const page = await context.newPage();

    await page.goto(`${baseURL}/auth/login`);
    await page.locator('[data-testid="email-input"]').fill('user@example.com');
    await page.locator('[data-testid="password-input"]').fill('User123!@#');
    await page.locator('[data-testid="login-button"]').click();

    // Wait for navigation after login
    await page.waitForURL(/\/(home|dashboard)?$/, { timeout: 10000 });

    // Save storage state
    await context.storageState({ path: path.join(authDir, 'user.json') });
    await context.close();
    console.log('  ✓ Regular user session created');
  } catch (error) {
    console.warn('  ⚠ Failed to create regular user session:', error);
  }

  // Setup admin user
  try {
    console.log('  → Creating admin session...');
    const context = await browser.newContext();
    const page = await context.newPage();

    await page.goto(`${baseURL}/auth/login`);
    await page.locator('[data-testid="email-input"]').fill('admin@example.com');
    await page.locator('[data-testid="password-input"]').fill('Admin123!@#');
    await page.locator('[data-testid="login-button"]').click();

    await page.waitForURL(/\/(home|dashboard|admin)?$/, { timeout: 10000 });

    await context.storageState({ path: path.join(authDir, 'admin.json') });
    await context.close();
    console.log('  ✓ Admin session created');
  } catch (error) {
    console.warn('  ⚠ Failed to create admin session:', error);
  }

  // Setup moderator user
  try {
    console.log('  → Creating moderator session...');
    const context = await browser.newContext();
    const page = await context.newPage();

    await page.goto(`${baseURL}/auth/login`);
    await page.locator('[data-testid="email-input"]').fill('moderator@example.com');
    await page.locator('[data-testid="password-input"]').fill('Mod123!@#');
    await page.locator('[data-testid="login-button"]').click();

    await page.waitForURL(/\/(home|dashboard)?$/, { timeout: 10000 });

    await context.storageState({ path: path.join(authDir, 'moderator.json') });
    await context.close();
    console.log('  ✓ Moderator session created');
  } catch (error) {
    console.warn('  ⚠ Failed to create moderator session:', error);
  }

  await browser.close();
  console.log('✅ Global setup complete!\n');
}

export default globalSetup;
