/**
 * User Management Page Object
 */

import { Page, expect } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class UserManagementPage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  async goto(): Promise<void> {
    await super.goto('/admin/users');
  }

  get userList() {
    return this.locator(Selectors.admin.userList);
  }

  get userItems() {
    return this.locator(Selectors.admin.userItem);
  }

  get searchInput() {
    return this.locator(Selectors.admin.searchInput);
  }

  async getUserCount(): Promise<number> {
    return await this.userItems.count();
  }

  getUserItem(index: number) {
    return this.userItems.nth(index);
  }

  async searchUser(query: string): Promise<void> {
    await this.searchInput.fill(query);
    await this.page.keyboard.press('Enter');
    await this.waitForPageLoad();
  }

  async assignRole(userIndex: number, role: string): Promise<void> {
    const user = this.getUserItem(userIndex);
    await user.locator(Selectors.admin.roleSelect).selectOption(role);
    await user.locator(Selectors.admin.assignRoleButton).click();
    await this.page.waitForTimeout(1000);
  }

  async removeRole(userIndex: number): Promise<void> {
    const user = this.getUserItem(userIndex);
    await user.locator(Selectors.admin.removeRoleButton).click();
    await this.page.waitForTimeout(1000);
  }

  async verifyPageLoaded(): Promise<void> {
    await expect(this.userList).toBeVisible();
  }
}
