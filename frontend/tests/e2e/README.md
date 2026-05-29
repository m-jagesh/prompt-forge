# Playwright E2E Testing Guide

Welcome to the PromptVault E2E testing documentation. This guide explains how to run, write, and debug Playwright tests for the frontend application.

---

## Table of Contents

1. [Getting Started](#getting-started)
2. [Running Tests](#running-tests)
3. [Writing Tests](#writing-tests)
4. [Project Structure](#project-structure)
5. [Configuration](#configuration)
6. [Troubleshooting](#troubleshooting)
7. [Best Practices](#best-practices)

---

## Getting Started

### Prerequisites

- Node.js 18+ installed
- Frontend and backend servers running locally
- Playwright browsers installed

### Initial Setup

If you're setting up the project for the first time or after a fresh `npm install`, you'll need to install Playwright browsers:

```bash
cd frontend
npx playwright install
```

This will download Chromium, Firefox, and WebKit browsers needed for testing.

### Verify Installation

Check that Playwright is properly installed:

```bash
npm run test:e2e -- --version
```

---

## Running Tests

### All Tests (Headless Mode)

Run all E2E tests in headless mode across all configured browsers:

```bash
npm run test:e2e
```

### Interactive UI Mode

Run tests with Playwright's interactive UI for debugging:

```bash
npm run test:e2e:ui
```

This opens a GUI where you can:

- Select specific tests to run
- See test execution in real-time
- Inspect DOM snapshots at each step
- Time-travel through test execution

### Headed Mode (Browser Visible)

Run tests with the browser visible:

```bash
npm run test:e2e:headed
```

Useful for:

- Seeing what the test is doing
- Debugging UI interactions
- Verifying test behavior visually

### Debug Mode

Run tests in debug mode with Playwright Inspector:

```bash
npm run test:e2e:debug
```

Features:

- Step through tests line by line
- Inspect page state at any point
- See console logs and network activity
- Modify and re-run test steps

### View Test Report

After running tests, view the HTML report:

```bash
npm run test:e2e:report
```

This shows:

- Test results and timing
- Screenshots of failures
- Video recordings (if configured)
- Detailed error traces

### Run Specific Test File

Run a single test file:

```bash
npx playwright test smoke.spec.ts
```

### Run Specific Browser

Run tests in only one browser:

```bash
# Chromium only
npx playwright test --project=chromium

# Firefox only
npx playwright test --project=firefox

# WebKit only
npx playwright test --project=webkit
```

---

## Writing Tests

### Basic Test Structure

```typescript
import { test, expect } from '@playwright/test';
import { waitForPageLoad } from './utils/test-helpers';

test.describe('Feature Name', () => {
  test.beforeEach(async ({ page }) => {
    // Setup before each test
    await page.goto('/feature-page');
  });

  test('should do something', async ({ page }) => {
    // Arrange
    await waitForPageLoad(page);

    // Act
    await page.click('button.submit');

    // Assert
    await expect(page.locator('.success-message')).toBeVisible();
  });
});
```

### Using Helper Functions

The project includes helper functions in `tests/e2e/utils/test-helpers.ts`:

```typescript
import {
  waitForPageLoad,
  clickAndWait,
  fillField,
  getElementText,
  clearBrowserState,
} from './utils/test-helpers';

test('example test with helpers', async ({ page }) => {
  await page.goto('/');
  await waitForPageLoad(page);

  await fillField(page, '#email', 'test@example.com');
  await clickAndWait(page, 'button[type="submit"]');

  const successText = await getElementText(page, '.success-message');
  expect(successText).toContain('Success');
});
```

### Page Object Model

For complex features, use Page Object Models in `tests/e2e/page-objects/`:

```typescript
// page-objects/LoginPage.ts
import { Page } from '@playwright/test';

export class LoginPage {
  constructor(private page: Page) {}

  async goto() {
    await this.page.goto('/login');
  }

  async login(email: string, password: string) {
    await this.page.fill('#email', email);
    await this.page.fill('#password', password);
    await this.page.click('button[type="submit"]');
  }

  async getErrorMessage() {
    return await this.page.locator('.error-message').textContent();
  }
}

// Usage in test
import { LoginPage } from './page-objects/LoginPage';

test('should show error on invalid login', async ({ page }) => {
  const loginPage = new LoginPage(page);
  await loginPage.goto();
  await loginPage.login('invalid@example.com', 'wrongpassword');

  const error = await loginPage.getErrorMessage();
  expect(error).toContain('Invalid credentials');
});
```

---

## Project Structure

```
frontend/tests/e2e/
├── fixtures/           # Test data and fixtures
├── page-objects/       # Page Object Models
├── utils/             # Helper functions
│   └── test-helpers.ts # Common test utilities
├── smoke.spec.ts      # Smoke tests
└── README.md          # This file
```

### File Naming Convention

- Test files: `*.spec.ts` or `*.test.ts`
- Page objects: `*Page.ts` or `*.page.ts`
- Helpers: `*.helpers.ts` or `*-helpers.ts`

---

## Configuration

Configuration is in `playwright.config.ts` at the frontend root.

### Key Settings

- **Base URL**: `http://localhost:8080` (frontend dev server)
- **Test Directory**: `./tests/e2e`
- **Timeout**: 30 seconds per test
- **Workers**: 4 parallel workers (1 on CI)
- **Retries**: 0 locally, 2 on CI
- **Browsers**: Chromium, Firefox, WebKit

### Environment Variables

You can override default settings with environment variables:

```bash
# Change base URL
PLAYWRIGHT_BASE_URL=http://localhost:3000 npm run test:e2e

# Change API base URL
API_BASE_URL=http://localhost:5000/api/v2 npm run test:e2e
```

### Screenshot & Video Capture

- **Screenshots**: Captured on test failure only
- **Videos**: Recorded on first retry only
- **Location**: `test-results/` directory

---

## Troubleshooting

### Browsers Not Installed

**Error**: `Executable doesn't exist at...`

**Solution**:

```bash
npx playwright install
```

### Dev Server Not Running

**Error**: `net::ERR_CONNECTION_REFUSED`

**Solution**: Start the frontend dev server:

```bash
npm run dev
```

The dev server must be running on `http://localhost:8080` before running E2E tests.

### Backend API Not Available

**Error**: API calls fail with 500 or connection errors

**Solution**: Start the backend server:

```bash
cd ../backend/PromptVault.Api
dotnet run
```

The backend must be running on `http://localhost:5118` for full functionality.

### Port Already in Use

**Error**: `EADDRINUSE: address already in use`

**Solution**: Kill existing process or change port:

```bash
# Kill process on port 8080 (Windows)
netstat -ano | findstr :8080
taskkill /PID <PID> /F

# Or change port in .env files
```

### Tests Timing Out

**Error**: `Test timeout of 30000ms exceeded`

**Solutions**:

1. Increase timeout in specific test:

   ```typescript
   test('slow test', async ({ page }) => {
     test.setTimeout(60000); // 60 seconds
     // ... test code
   });
   ```

2. Increase global timeout in `playwright.config.ts`:
   ```typescript
   timeout: 60 * 1000,
   ```

### Flaky Tests

If tests fail inconsistently:

1. **Add explicit waits**:

   ```typescript
   await page.waitForLoadState('networkidle');
   await page.locator('.element').waitFor({ state: 'visible' });
   ```

2. **Use test retries** (already configured):

   ```typescript
   // In playwright.config.ts
   retries: 2,
   ```

3. **Improve test isolation**:
   ```typescript
   test.beforeEach(async ({ page }) => {
     await clearBrowserState(page);
   });
   ```

### Debugging Failed Tests

1. **View screenshot**: Check `test-results/` directory for screenshots
2. **View video**: Check `test-results/` for video recordings
3. **Run in headed mode**: `npm run test:e2e:headed`
4. **Use debug mode**: `npm run test:e2e:debug`
5. **Check HTML report**: `npm run test:e2e:report`

---

## Best Practices

### 1. Use Descriptive Test Names

✅ Good:

```typescript
test('should display error message when login fails with invalid credentials', ...)
```

❌ Bad:

```typescript
test('test login', ...)
```

### 2. Follow AAA Pattern

Structure tests with Arrange, Act, Assert:

```typescript
test('example', async ({ page }) => {
  // Arrange - Set up test conditions
  await page.goto('/');
  await fillField(page, '#username', 'testuser');

  // Act - Perform the action being tested
  await page.click('button.submit');

  // Assert - Verify the expected outcome
  await expect(page.locator('.welcome')).toBeVisible();
});
```

### 3. Use Helper Functions

Don't repeat common patterns - use helpers from `test-helpers.ts`:

```typescript
// Instead of:
await page.goto('/');
await page.waitForLoadState('networkidle');
await page.waitForLoadState('domcontentloaded');

// Use:
await page.goto('/');
await waitForPageLoad(page);
```

### 4. Keep Tests Independent

Each test should be able to run in isolation:

```typescript
test.beforeEach(async ({ page, context }) => {
  // Clear state before each test
  await clearBrowserState(page);
});
```

### 5. Use Meaningful Selectors

Prefer data attributes over CSS classes:

✅ Good:

```typescript
await page.click('[data-testid="submit-button"]');
await page.click('button[aria-label="Submit form"]');
```

❌ Bad:

```typescript
await page.click('.btn-primary.btn-lg.mt-2');
```

### 6. Wait for Actions to Complete

Always wait for async actions:

```typescript
// Wait for navigation
await Promise.all([page.waitForNavigation(), page.click('a.link')]);

// Wait for API response
await page.waitForResponse((resp) => resp.url().includes('/api/prompts'));

// Wait for element state
await page.locator('.spinner').waitFor({ state: 'hidden' });
```

### 7. Handle Dynamic Content

Use appropriate waiting strategies:

```typescript
// Wait for specific content
await page.locator('.prompt-card').first().waitFor();

// Wait for count
await expect(page.locator('.prompt-card')).toHaveCount(20);

// Poll for condition
await page.waitForFunction(() => {
  return document.querySelectorAll('.prompt-card').length >= 20;
});
```

---

## Additional Resources

- [Playwright Documentation](https://playwright.dev/docs/intro)
- [Best Practices Guide](https://playwright.dev/docs/best-practices)
- [API Reference](https://playwright.dev/docs/api/class-playwright)
- [Debugging Guide](https://playwright.dev/docs/debug)

---

## Getting Help

If you encounter issues:

1. Check this README's [Troubleshooting](#troubleshooting) section
2. Review test output and error messages
3. Use debug mode: `npm run test:e2e:debug`
4. Check Playwright documentation
5. Ask the team on Slack/Teams

---

**Happy Testing! 🎭**
