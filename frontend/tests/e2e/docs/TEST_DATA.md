# Test Data Factory Guide

Generate realistic, consistent test data using the `TestDataFactory` class.

## Overview

The Test Data Factory uses `@faker-js/faker` to generate random but realistic test data. This ensures:

- Unique data for each test run
- Realistic data that mimics production
- Consistent data structure across tests

## Available Factories

### `createUser()`

Generate user registration data:

```typescript
import { TestDataFactory } from '../utils/test-data-factory';

const user = TestDataFactory.createUser();
// {
//   email: 'john.doe@example.com',
//   password: 'Test123!@#',
//   displayName: 'John Doe'
// }

// Override specific fields
const customUser = TestDataFactory.createUser({
  email: 'specific@example.com',
});
```

### `createPrompt()`

Generate prompt data:

```typescript
const prompt = TestDataFactory.createPrompt();
// {
//   title: 'How to write effective prompts',
//   description: 'A comprehensive guide...',
//   promptText: 'Act as an expert...',
//   promptType: 'chatgpt',
//   tags: ['ai', 'chatgpt']
// }

const customPrompt = TestDataFactory.createPrompt({
  title: 'My Custom Title',
  tags: ['custom', 'test'],
});
```

### `createComment()`

Generate comment data:

```typescript
const comment = TestDataFactory.createComment();
// {
//   commentText: 'This is a great prompt!',
//   authorName: 'Jane Smith'
// }
```

## Batch Generation

### `createPrompts(count)`

Generate multiple prompts:

```typescript
const prompts = TestDataFactory.createPrompts(5);
// Returns array of 5 unique prompts
```

### `createComments(count)`

Generate multiple comments:

```typescript
const comments = TestDataFactory.createComments(10);
// Returns array of 10 unique comments
```

## Predefined Users

### `createAdminUser()`

Get admin user credentials:

```typescript
const admin = TestDataFactory.createAdminUser();
// {
//   email: 'admin@example.com',
//   password: 'Admin123!@#',
//   displayName: 'Test Admin'
// }
```

### `createModeratorUser()`

Get moderator user credentials:

```typescript
const moderator = TestDataFactory.createModeratorUser();
```

## Utility Methods

### `generateUniqueEmail()`

Generate guaranteed unique email:

```typescript
const email = TestDataFactory.generateUniqueEmail();
// test.1702123456789@example.com
```

### `generateTag()` / `generateTags(count)`

Generate random tags:

```typescript
const tag = TestDataFactory.generateTag();
// 'technology'

const tags = TestDataFactory.generateTags(3);
// ['coding', 'design', 'automation']
```

## Usage in Tests

### Example 1: Create User and Login

```typescript
import { test } from '@playwright/test';
import { TestDataFactory } from '../utils/test-data-factory';
import { APIHelper } from '../utils/api-helper';
import { LoginPage } from '../page-objects/auth/LoginPage';

test('newly registered user can login', async ({ page }) => {
  const apiHelper = await APIHelper.create();
  const userData = TestDataFactory.createUser();

  // Register via API
  await apiHelper.registerUser(userData);

  // Login via UI
  const loginPage = new LoginPage(page);
  await loginPage.goto();
  await loginPage.login(userData.email, userData.password);

  // Verify success
  await page.waitForURL('/');

  await apiHelper.dispose();
});
```

### Example 2: Submit Prompt with Generated Data

```typescript
import { test } from '../fixtures/auth.fixture';
import { TestDataFactory } from '../utils/test-data-factory';
import { SubmitPromptPage } from '../page-objects/prompts/SubmitPromptPage';

test('user can submit prompt', async ({ authenticatedUser }) => {
  const submitPage = new SubmitPromptPage(authenticatedUser);
  const promptData = TestDataFactory.createPrompt();

  await submitPage.goto();
  await submitPage.submitPrompt(promptData);

  await authenticatedUser.waitForURL(/\/prompts\/[a-zA-Z0-9-]+/);
});
```

## Database Seeding

Use `DatabaseSeed` class for generating seed data:

```typescript
import { DatabaseSeed } from '../utils/test-data-factory';

const seedData = DatabaseSeed.generateSeedData({
  userCount: 20,
  promptCount: 50,
  commentCount: 100,
});

// seedData contains:
// {
//   users: [...],
//   prompts: [...],
//   comments: [...]
// }
```

## Best Practices

1. **Always use factory** for test data instead of hardcoding
2. **Override sparingly** - only override what's necessary for the test
3. **Generate unique emails** for registration tests
4. **Clean up data** created during tests
5. **Use predefined users** for authentication fixtures

## See Also

- [API Helper Guide](./HELPERS.md)
- [Fixtures Guide](./FIXTURES.md)
