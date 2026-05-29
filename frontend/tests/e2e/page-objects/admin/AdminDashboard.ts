/**
 * Admin Dashboard Page Object
 */

import { Page, expect } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class AdminDashboard extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  async goto(): Promise<void> {
    await super.goto('/admin/dashboard');
  }

  get dashboard() {
    return this.locator(Selectors.admin.dashboard);
  }

  get statsCards() {
    return this.locator(Selectors.admin.statsCard);
  }

  async getStatsCount(): Promise<number> {
    return await this.statsCards.count();
  }

  async getStatValue(index: number): Promise<string> {
    const card = this.statsCards.nth(index);
    return (await card.textContent()) || '';
  }

  async navigateToModeration(): Promise<void> {
    await this.page.goto('/admin/moderation');
    await this.waitForPageLoad();
  }

  async navigateToUsers(): Promise<void> {
    await this.page.goto('/admin/users');
    await this.waitForPageLoad();
  }

  async verifyPageLoaded(): Promise<void> {
    await expect(this.dashboard).toBeVisible();
  }
}
