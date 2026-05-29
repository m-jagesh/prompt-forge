import { defineConfig, devices } from '@playwright/test';
import path from 'path';
import { fileURLToPath } from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

/**
 * Playwright E2E Test Configuration
 *
 * Environment Variables:
 * - PLAYWRIGHT_BASE_URL: Override default base URL (default: http://localhost:8080)
 * - API_BASE_URL: Override API base URL (default: http://localhost:5118/api/v2)
 * - CI: Set to 'true' in CI environment for different retry/parallelization behavior
 */

export default defineConfig({
  // Test directory
  testDir: './tests/e2e',

  // Global setup script - runs once before all tests to create auth states
  globalSetup: path.resolve(__dirname, './tests/e2e/global-setup.ts'),

  // Maximum time one test can run (30 seconds)
  timeout: 30 * 1000,

  // Test execution settings
  fullyParallel: true,
  forbidOnly: !!process.env.CI,

  // Retry logic: 2 retries on CI, 0 locally
  retries: process.env.CI ? 2 : 0,

  // Parallel workers: 4 workers for faster execution
  workers: process.env.CI ? 1 : 4,

  // Reporter configuration
  reporter: [['html', { outputFolder: 'playwright-report' }], ['list']],

  // Shared settings for all projects
  use: {
    // Base URL for navigation
    baseURL: process.env.PLAYWRIGHT_BASE_URL || 'http://localhost:8080',

    // API base URL (can be used in tests via testInfo.project.use.extraHTTPHeaders)
    extraHTTPHeaders: {
      'X-API-BASE-URL': process.env.API_BASE_URL || 'http://localhost:5118/api/v2',
    },

    // Collect trace on first retry
    trace: 'on-first-retry',

    // Screenshot on failure only
    screenshot: 'only-on-failure',

    // Video on first retry only
    video: 'retain-on-failure',

    // Viewport size
    viewport: { width: 1280, height: 720 },
  },

  // Browser projects to test against
  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },

    {
      name: 'firefox',
      use: { ...devices['Desktop Firefox'] },
    },

    {
      name: 'webkit',
      use: { ...devices['Desktop Safari'] },
    },

    // Mobile viewports (optional - can be enabled as needed)
    // {
    //   name: 'Mobile Chrome',
    //   use: { ...devices['Pixel 5'] },
    // },
    // {
    //   name: 'Mobile Safari',
    //   use: { ...devices['iPhone 12'] },
    // },
  ],

  // Web server configuration (optional - uncomment if you want Playwright to start the dev server)
  // webServer: {
  //   command: 'npm run dev',
  //   url: 'http://localhost:8080',
  //   reuseExistingServer: !process.env.CI,
  //   timeout: 120 * 1000,
  // },
});
