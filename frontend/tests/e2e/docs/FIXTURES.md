# Authentication Fixtures Guide

This guide explains how to use authentication fixtures in E2E tests.

---

## Overview

Authentication fixtures provide pre-authenticated browser contexts for different user roles, eliminating the need to log in before each test. This significantly speeds up test execution and reduces flakiness.

## How It Works

1. **Global Setup**: Before any tests run, the `global-setup.ts` script logs in as different users and saves their authentication state to JSON files in the `.auth/` directory.

2. **Fixtures**: The `auth.fixture.ts` file provides Playwright fixtures that load these saved states, giving you instantly authenticated browser contexts.

3. **Tests**: Your tests import and use these fixtures instead of the standard `page` fixture.

---

## Available Fixtures

### `authenticatedUser`

Regular user with no special permissions.

**Credentials** (used in global setup):

- Email: `user@example.com`
- Password: `User123!@#`

**Usage**:

```typescript
import { test, expect } from '../fixtures/auth.fixture';

test('regular user can view prompts', async ({ authenticatedUser }) => {
  await authenticatedUser.goto('/prompts');
  await expect(authenticatedUser).toHaveURL('/prompts');
});
```

### `authenticatedAdmin`

Admin user with full system access.

**Credentials** (used in global setup):

- Email: `admin@example.com`
- Password: `Admin123!@#`

**Usage**:

```typescript
import { test, expect } from '../fixtures/auth.fixture';

test('admin can access dashboard', async ({ authenticatedAdmin }) => {
  await authenticatedAdmin.goto('/admin/dashboard');
  await expect(authenticatedAdmin.locator('[data-testid="admin-dashboard"]')).toBeVisible();
});
```

### `authenticatedModerator`

Moderator user with content moderation permissions.

**Credentials** (used in global setup):

- Email: `moderator@example.com`
- Password: `Mod123!@#`

**Usage**:

```typescript
import { test, expect } from '../fixtures/auth.fixture';

test('moderator can access moderation queue', async ({ authenticatedModerator }) => {
  await authenticatedModerator.goto('/admin/moderation');
  await expect(authenticatedModerator.locator('[data-testid="moderation-queue"]')).toBeVisible();
});
```

---

## Setup Instructions

### Prerequisites

Before using authentication fixtures, you must:

1. **Create Test Users**: Ensure these users exist in your database:
   - `user@example.com` with password `User123!@#`
   - `admin@example.com` with password `Admin123!@#` (admin role)
   - `moderator@example.com` with password `Mod123!@#` (moderator role)

2. **Run Global Setup**: The global setup runs automatically before tests, but you can run it manually:
   ```bash
   npx playwright test --global-setup
   ```

### Verifying Setup

After running global setup, you should see three JSON files in `tests/e2e/.auth/`:

- `user.json`
- `admin.json`
- `moderator.json`

These files contain authentication tokens and cookies. **Do not commit these files to version control** (they're git-ignored).

---

## Writing Tests with Auth Fixtures

### Basic Example

```typescript
import { test, expect } from '../fixtures/auth.fixture';
import { HomePage } from '../page-objects/prompts/HomePage';

test.describe('Authenticated User Tests', () => {
  test('user can search prompts', async ({ authenticatedUser }) => {
    const homePage = new HomePage(authenticatedUser);

    await homePage.goto();
    await homePage.search('API');

    const promptCount = await homePage.getPromptCount();
    expect(promptCount).toBeGreaterThan(0);
  });
});
```

### Testing Without Authentication

For tests that don't require authentication (like testing the login page itself), use the standard `page` fixture:

```typescript
import { test, expect } from '@playwright/test';
import { LoginPage } from '../page-objects/auth/LoginPage';

test('user can see login form', async ({ page }) => {
  const loginPage = new LoginPage(page);

  await loginPage.goto();
  await loginPage.verifyPageLoaded();
});
```

### Testing Login Flow

To test the actual login process, use the standard `page` fixture and the LoginPage object:

```typescript
import { test, expect } from '@playwright/test';
import { LoginPage } from '../page-objects/auth/LoginPage';

test('user can login with valid credentials', async ({ page }) => {
  const loginPage = new LoginPage(page);

  await loginPage.goto();
  await loginPage.login('user@example.com', 'User123!@#');

  await expect(page).toHaveURL('/');
});
```

---

## Troubleshooting

### "Failed to load storage state" Error

**Cause**: Storage state files don't exist or are invalid.

**Solution**:

1. Run global setup: `npx playwright test --global-setup`
2. Verify test users exist in the database
3. Verify frontend and backend servers are running
4. Check that `.auth/` directory contains JSON files

### Authentication State Expired

**Cause**: Storage state files are old and sessions have expired.

**Solution**:

1. Delete old storage state files: `rm tests/e2e/.auth/*.json`
2. Re-run global setup

### Tests Fail with "Not Authorized"

**Cause**: The fixture loaded but doesn't have proper permissions.

**Solution**:

1. Verify user has correct role in database
2. Re-create storage states with global setup
3. Check backend API authorization logic

---

## Best Practices

### 1. Use Fixtures for Speed

✅ **Good** - Uses fixture:

```typescript
test('fast test', async ({ authenticatedUser }) => {
  await authenticatedUser.goto('/prompts');
  // Test continues immediately
});
```

❌ **Bad** - Logs in every test:

```typescript
test('slow test', async ({ page }) => {
  await page.goto('/login');
  await page.fill('[data-testid="email-input"]', 'user@example.com');
  await page.fill('[data-testid="password-input"]', 'User123!@#');
  await page.click('[data-testid="login-button"]');
  await page.goto('/prompts');
  // Test wastes time logging in
});
```

### 2. Use Appropriate Fixture

Use the fixture that matches your test's requirements:

- `authenticatedUser` - Most tests
- `authenticatedAdmin` - Admin-only features
- `authenticatedModerator` - Moderation features
- `page` - Unauthenticated flows (login, register, public pages)

### 3. Keep Storage States Fresh

Re-run global setup after:

- Database resets
- User credential changes
- Session expiry (if sessions are short-lived)

### 4. Don't Modify Auth State in Tests

Each test should use the authentication state as-is. Don't:

- Log out during test (use `page` fixture instead)
- Change user permissions
- Delete the authenticated user

---

## Advanced Usage

### Custom Authentication Setup

If you need a user with specific data, create it via API helper and log in manually:

```typescript
import { test } from '@playwright/test';
import { APIHelper } from '../utils/api-helper';
import { TestDataFactory } from '../utils/test-data-factory';
import { LoginPage } from '../page-objects/auth/LoginPage';

test('custom user test', async ({ page }) => {
  const apiHelper = await APIHelper.create();
  const userData = TestDataFactory.createUser();

  // Create user via API
  await apiHelper.registerUser(userData);

  // Login
  const loginPage = new LoginPage(page);
  await loginPage.goto();
  await loginPage.login(userData.email, userData.password);

  // Your test logic

  // Cleanup
  await apiHelper.dispose();
});
```

### Parallel Execution

Authentication fixtures are safe for parallel execution because each test gets its own browser context. The storage state is read-only.

---

## See Also

- [Page Objects Guide](./PAGE_OBJECTS.md)
- [Test Data Guide](./TEST_DATA.md)
- [Helpers Guide](./HELPERS.md)
