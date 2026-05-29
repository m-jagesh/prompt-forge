/**
 * Moderation Page Object
 */

import { Page, expect } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class ModerationPage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  async goto(): Promise<void> {
    await super.goto('/admin/moderation');
  }

  get moderationQueue() {
    return this.locator(Selectors.admin.moderationQueue);
  }

  get moderationItems() {
    return this.locator(Selectors.admin.moderationItem);
  }

  async getItemCount(): Promise<number> {
    return await this.moderationItems.count();
  }

  getModerationItem(index: number) {
    return this.moderationItems.nth(index);
  }

  async approveItem(index: number): Promise<void> {
    const item = this.getModerationItem(index);
    await item.locator(Selectors.admin.approveButton).click();
    await this.page.waitForTimeout(1000);
  }

  async rejectItem(index: number): Promise<void> {
    const item = this.getModerationItem(index);
    await item.locator(Selectors.admin.rejectButton).click();
    await this.page.waitForTimeout(1000);
  }

  async banUser(index: number): Promise<void> {
    const item = this.getModerationItem(index);
    await item.locator(Selectors.admin.banButton).click();
    // Confirm in modal
    await this.page.locator(Selectors.shared.modalConfirm).click();
    await this.page.waitForTimeout(1000);
  }

  async verifyPageLoaded(): Promise<void> {
    await expect(this.moderationQueue).toBeVisible();
  }
}
