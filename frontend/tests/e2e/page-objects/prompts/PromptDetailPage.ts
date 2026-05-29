/**
 * Prompt Detail Page Object
 */

import { Page, expect } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class PromptDetailPage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  async gotoPrompt(promptId: string): Promise<void> {
    await super.goto(`/prompts/${promptId}`);
  }

  get promptTitle() {
    return this.locator(Selectors.prompts.promptTitle);
  }

  get promptText() {
    return this.locator(Selectors.prompts.promptText);
  }

  get promptDescription() {
    return this.locator(Selectors.prompts.promptDescription);
  }

  get copyButton() {
    return this.locator(Selectors.prompts.copyButton);
  }

  get editButton() {
    return this.locator(Selectors.prompts.editButton);
  }

  get deleteButton() {
    return this.locator(Selectors.prompts.deleteButton);
  }

  get ratingDisplay() {
    return this.locator(Selectors.prompts.ratingDisplay);
  }

  async copyPrompt(): Promise<void> {
    await this.copyButton.click();
    await this.page.waitForTimeout(500);
  }

  async editPrompt(): Promise<void> {
    await this.editButton.click();
    await this.waitForNavigation();
  }

  async deletePrompt(): Promise<void> {
    await this.deleteButton.click();
    // Wait for confirmation modal
    await this.page.locator(Selectors.shared.modalConfirm).click();
    await this.waitForNavigation();
  }

  async getPromptText(): Promise<string> {
    return await this.getText(Selectors.prompts.promptText);
  }

  async getRating(): Promise<string> {
    return await this.getText(Selectors.prompts.ratingDisplay);
  }

  async verifyPageLoaded(): Promise<void> {
    await expect(this.promptTitle).toBeVisible();
    await expect(this.promptText).toBeVisible();
  }
}
