# Page Objects Guide

Page Objects provide a clean, maintainable interface for interacting with UI elements.

## Structure

All page objects extend `BasePage` and are organized by feature:

```
page-objects/
├── BasePage.ts          # Base class with common methods
├── auth/                # Authentication pages
│   ├── LoginPage.ts
│   ├── RegisterPage.ts
│   └── PasswordResetPage.ts
├── prompts/             # Prompt-related pages
│   ├── HomePage.ts
│   ├── PromptDetailPage.ts
│   ├── SubmitPromptPage.ts
│   └── EditPromptPage.ts
├── comments/            # Comment components
│   ├── CommentList.ts
│   ├── CommentForm.ts
│   └── CommentItem.ts
└── admin/               # Admin pages
    ├── AdminDashboard.ts
    ├── ModerationPage.ts
    └── UserManagementPage.ts
```

## Usage Example

```typescript
import { test, expect } from '../fixtures/auth.fixture';
import { HomePage } from '../page-objects/prompts/HomePage';
import { PromptDetailPage } from '../page-objects/prompts/PromptDetailPage';

test('user can view prompt details', async ({ authenticatedUser }) => {
  const homePage = new HomePage(authenticatedUser);
  const detailPage = new PromptDetailPage(authenticatedUser);

  await homePage.goto();
  await homePage.clickPrompt(0);

  await detailPage.verifyPageLoaded();
  const promptText = await detailPage.getPromptText();
  expect(promptText).not.toBe('');
});
```

## Creating Page Objects

### Basic Structure

```typescript
import { Page, expect } from '@playwright/test';
import { BasePage } from '../BasePage';
import { Selectors } from '../../utils/selectors';

export class MyPage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  // Locators as getters
  get myButton() {
    return this.locator(Selectors.myFeature.myButton);
  }

  // Actions as methods
  async clickMyButton(): Promise<void> {
    await this.myButton.click();
    await this.waitForNavigation();
  }

  // Verification methods
  async verifyPageLoaded(): Promise<void> {
    await expect(this.myButton).toBeVisible();
  }
}
```

## Best Practices

1. **Use Selectors**: Always use `Selectors` from `utils/selectors.ts`
2. **Extend BasePage**: All page objects should extend `BasePage`
3. **Locators as Getters**: Define locators as getter methods
4. **Actions as Methods**: Wrap actions in descriptive methods
5. **Return Promises**: All async methods should return `Promise<void>` or specific type
6. **Wait for Navigation**: Use `waitForNavigation()` after actions that cause navigation
7. **Verification Methods**: Include `verifyPageLoaded()` method

## See Also

- [Fixtures Guide](./FIXTURES.md)
- [Selectors Guide](../utils/selectors.ts)
