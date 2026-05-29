/**
 * Submit Prompt Page Object
 */

import { Page, expect } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class SubmitPromptPage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  async goto(): Promise<void> {
    await super.goto('/submit');
  }

  get titleInput() {
    return this.locator(Selectors.prompts.titleInput);
  }

  get descriptionInput() {
    return this.locator(Selectors.prompts.descriptionInput);
  }

  get promptTextInput() {
    return this.locator(Selectors.prompts.promptTextInput);
  }

  get typeSelect() {
    return this.locator(Selectors.prompts.typeSelect);
  }

  get tagsInput() {
    return this.locator(Selectors.prompts.tagsInput);
  }

  get submitButton() {
    return this.locator(Selectors.prompts.submitButton);
  }

  get cancelButton() {
    return this.locator(Selectors.prompts.cancelButton);
  }

  async submitPrompt(promptData: {
    title: string;
    description: string;
    promptText: string;
    promptType?: string;
    tags?: string[];
  }): Promise<void> {
    await this.titleInput.fill(promptData.title);
    await this.descriptionInput.fill(promptData.description);
    await this.promptTextInput.fill(promptData.promptText);

    if (promptData.promptType) {
      await this.typeSelect.selectOption(promptData.promptType);
    }

    if (promptData.tags) {
      await this.tagsInput.fill(promptData.tags.join(', '));
    }

    await this.submitButton.click();
    await this.waitForNavigation();
  }

  async cancel(): Promise<void> {
    await this.cancelButton.click();
    await this.waitForNavigation();
  }

  async verifyPageLoaded(): Promise<void> {
    await expect(this.titleInput).toBeVisible();
    await expect(this.promptTextInput).toBeVisible();
    await expect(this.submitButton).toBeVisible();
  }
}
