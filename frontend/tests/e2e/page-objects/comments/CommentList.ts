/**
 * Comment List Component Object
 */

import { Locator, Page } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class CommentList extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  get commentList() {
    return this.locator(Selectors.comments.commentList);
  }

  get commentItems() {
    return this.locator(Selectors.comments.commentItem);
  }

  get sortSelect() {
    return this.locator(Selectors.comments.sortSelect);
  }

  get loadMoreButton() {
    return this.locator(Selectors.comments.loadMoreButton);
  }

  getCommentItem(index: number): Locator {
    return this.commentItems.nth(index);
  }

  async getCommentCount(): Promise<number> {
    return await this.commentItems.count();
  }

  async sortBy(sortOption: string): Promise<void> {
    await this.sortSelect.selectOption(sortOption);
    await this.waitForPageLoad();
  }

  async loadMore(): Promise<void> {
    await this.loadMoreButton.click();
    await this.page.waitForTimeout(1000);
  }

  async getCommentText(index: number): Promise<string> {
    const comment = this.getCommentItem(index);
    return (await comment.locator(Selectors.comments.commentText).textContent()) || '';
  }
}
