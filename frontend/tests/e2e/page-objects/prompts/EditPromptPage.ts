/**
 * Edit Prompt Page Object
 */

import { Page } from '@playwright/test';
import { SubmitPromptPage } from './SubmitPromptPage';

export class EditPromptPage extends SubmitPromptPage {
  constructor(page: Page) {
    super(page);
  }

  async gotoEdit(promptId: string): Promise<void> {
    await this.page.goto(`/prompts/${promptId}/edit`);
    await this.waitForPageLoad();
  }

  get saveButton() {
    return this.locator('[data-testid="save-prompt-button"]');
  }

  async updatePrompt(
    promptData: Partial<{
      title: string;
      description: string;
      promptText: string;
      promptType: string;
      tags: string[];
    }>
  ): Promise<void> {
    if (promptData.title) {
      await this.titleInput.clear();
      await this.titleInput.fill(promptData.title);
    }

    if (promptData.description) {
      await this.descriptionInput.clear();
      await this.descriptionInput.fill(promptData.description);
    }

    if (promptData.promptText) {
      await this.promptTextInput.clear();
      await this.promptTextInput.fill(promptData.promptText);
    }

    if (promptData.promptType) {
      await this.typeSelect.selectOption(promptData.promptType);
    }

    if (promptData.tags) {
      await this.tagsInput.clear();
      await this.tagsInput.fill(promptData.tags.join(', '));
    }

    await this.saveButton.click();
    await this.waitForNavigation();
  }
}
