/**
 * Comment Form Component Object
 */

import { Page, expect } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class CommentForm extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  get commentInput() {
    return this.locator(Selectors.comments.commentInput);
  }

  get submitButton() {
    return this.locator(Selectors.comments.submitButton);
  }

  get cancelButton() {
    return this.locator(Selectors.comments.cancelButton);
  }

  async submitComment(text: string): Promise<void> {
    await this.commentInput.fill(text);
    await this.submitButton.click();
    await this.page.waitForTimeout(1000);
  }

  async cancel(): Promise<void> {
    await this.cancelButton.click();
  }

  async verifyFormVisible(): Promise<void> {
    await expect(this.commentInput).toBeVisible();
    await expect(this.submitButton).toBeVisible();
  }
}
