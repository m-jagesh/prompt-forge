# Helper Functions Guide

Helper functions provide common operations used across E2E tests.

## Available Helpers

### Navigation Helpers

#### `navigateToPage(page, url)`

Navigate and wait for page to load:

```typescript
import { navigateToPage } from '../utils/helpers';

await navigateToPage(page, '/prompts');
```

#### `clickAndNavigate(page, selector, waitForUrl?)`

Click and wait for navigation:

```typescript
import { clickAndNavigate } from '../utils/helpers';

await clickAndNavigate(page, '[data-testid="login-button"]', '/dashboard');
```

### Form Helpers

#### `fillForm(page, formData)`

Fill multiple form fields:

```typescript
import { fillForm } from '../utils/helpers';

await fillForm(page, {
  '[data-testid="email-input"]': 'test@example.com',
  '[data-testid="password-input"]': 'password123',
});
```

### Auth Helpers

#### `login(page, email, password)`

Perform login via UI:

```typescript
import { login } from '../utils/helpers';

await login(page, 'user@example.com', 'User123!@#');
```

#### `logout(page)`

Perform logout:

```typescript
import { logout } from '../utils/helpers';

await logout(page);
```

### API Helpers

#### `waitForApiResponse(page, endpoint, timeout?)`

Wait for specific API call:

```typescript
import { waitForApiResponse } from '../utils/helpers';

const response = await waitForApiResponse(page, '/api/v2/prompts');
```

### UI Helpers

#### `waitForToast(page, expectedMessage?)`

Wait for toast notification:

```typescript
import { waitForToast } from '../utils/helpers';

const message = await waitForToast(page, 'Login successful');
```

#### `waitForModal(page, timeout?)`

Wait for modal to appear:

```typescript
import { waitForModal } from '../utils/helpers';

await waitForModal(page);
```

#### `closeModal(page)`

Close modal:

```typescript
import { closeModal } from '../utils/helpers';

await closeModal(page);
```

#### `waitForLoadingToComplete(page, timeout?)`

Wait for loading spinner to disappear:

```typescript
import { waitForLoadingToComplete } from '../utils/helpers';

await waitForLoadingToComplete(page);
```

## API Helper Class

For backend API interactions during test setup:

```typescript
import { APIHelper } from '../utils/api-helper';

test('test with API setup', async ({ page }) => {
  const apiHelper = await APIHelper.create();

  // Register user
  const user = await apiHelper.registerUser({
    email: 'test@example.com',
    password: 'Test123!@#',
    displayName: 'Test User',
  });

  // Login to get token
  const loginResponse = await apiHelper.loginUser({
    email: 'test@example.com',
    password: 'Test123!@#',
  });

  // Create prompt
  const prompt = await apiHelper.createPrompt(
    {
      title: 'Test Prompt',
      description: 'Test Description',
      promptText: 'Test prompt text',
      promptType: 'chatgpt',
    },
    loginResponse.token
  );

  // Cleanup
  await apiHelper.deletePrompt(prompt.id, loginResponse.token);
  await apiHelper.dispose();
});
```

## Best Practices

1. **Use helpers for common operations** instead of repeating code
2. **Use API helper for test setup** - faster than UI
3. **Always cleanup test data** created via API
4. **Wait for async operations** to complete
5. **Use appropriate timeouts** for slow operations

## See Also

- [Test Data Guide](./TEST_DATA.md)
- [Page Objects Guide](./PAGE_OBJECTS.md)
- [Fixtures Guide](./FIXTURES.md)
