/**
 * Comment Item Component Object
 */

import { Locator, Page } from '@playwright/test';
import { Selectors } from '../../utils/selectors';

export class CommentItem {
  constructor(
    private page: Page,
    private commentLocator: Locator
  ) {}

  get upvoteButton() {
    return this.commentLocator.locator(Selectors.comments.upvoteButton);
  }

  get downvoteButton() {
    return this.commentLocator.locator(Selectors.comments.downvoteButton);
  }

  get voteCount() {
    return this.commentLocator.locator(Selectors.comments.voteCount);
  }

  get replyButton() {
    return this.commentLocator.locator(Selectors.comments.replyButton);
  }

  get editButton() {
    return this.commentLocator.locator(Selectors.comments.editButton);
  }

  get deleteButton() {
    return this.commentLocator.locator(Selectors.comments.deleteButton);
  }

  async upvote(): Promise<void> {
    await this.upvoteButton.click();
    await this.page.waitForTimeout(500);
  }

  async downvote(): Promise<void> {
    await this.downvoteButton.click();
    await this.page.waitForTimeout(500);
  }

  async reply(): Promise<void> {
    await this.replyButton.click();
    await this.page.waitForTimeout(500);
  }

  async edit(): Promise<void> {
    await this.editButton.click();
    await this.page.waitForTimeout(500);
  }

  async delete(): Promise<void> {
    await this.deleteButton.click();
    // Confirm deletion in modal
    await this.page.locator('[data-testid="modal-confirm"]').click();
    await this.page.waitForTimeout(1000);
  }

  async getVoteCount(): Promise<string> {
    return (await this.voteCount.textContent()) || '0';
  }
}
