/**
 * Home Page Object
 *
 * Page object for the home page with prompt listing and search functionality.
 */

import { Locator, Page, expect } from '@playwright/test';
import { Selectors } from '../../utils/selectors';
import { BasePage } from '../BasePage';

export class HomePage extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  /**
   * Navigate to the home page
   */
  async goto(): Promise<void> {
    await super.goto('/');
  }

  /**
   * Get search input locator
   */
  get searchInput() {
    return this.locator(Selectors.prompts.searchInput);
  }

  /**
   * Get search button locator
   */
  get searchButton() {
    return this.locator(Selectors.prompts.searchButton);
  }

  /**
   * Get filter button locator
   */
  get filterButton() {
    return this.locator(Selectors.prompts.filterButton);
  }

  /**
   * Get sort dropdown locator
   */
  get sortDropdown() {
    return this.locator(Selectors.prompts.sortDropdown);
  }

  /**
   * Get all prompt cards
   */
  get promptCards() {
    return this.locator(Selectors.prompts.promptCard);
  }

  /**
   * Search for prompts
   *
   * @param query - Search query
   */
  async search(query: string): Promise<void> {
    await this.searchInput.fill(query);
    await this.searchButton.click();
    await this.waitForPageLoad();
  }

  /**
   * Search using keyboard (press Enter)
   *
   * @param query - Search query
   */
  async searchWithKeyboard(query: string): Promise<void> {
    await this.searchInput.fill(query);
    await this.page.keyboard.press('Enter');
    await this.waitForPageLoad();
  }

  /**
   * Get a specific prompt card by index
   *
   * @param index - Zero-based index
   * @returns Locator for the prompt card
   */
  getPromptCard(index: number): Locator {
    return this.promptCards.nth(index);
  }

  /**
   * Click on a prompt card to view details
   *
   * @param index - Zero-based index of the card
   */
  async clickPrompt(index: number): Promise<void> {
    await this.getPromptCard(index).click();
    await this.waitForNavigation();
  }

  /**
   * Get the count of displayed prompt cards
   *
   * @returns Number of prompt cards
   */
  async getPromptCount(): Promise<number> {
    return await this.promptCards.count();
  }

  /**
   * Get title of a specific prompt card
   *
   * @param index - Zero-based index
   * @returns Prompt title text
   */
  async getPromptTitle(index: number): Promise<string> {
    const card = this.getPromptCard(index);
    const title = card.locator(Selectors.prompts.promptTitle);
    return (await title.textContent()) || '';
  }

  /**
   * Open filters panel
   */
  async openFilters(): Promise<void> {
    await this.filterButton.click();
    await this.page.waitForTimeout(500); // Wait for filter panel animation
  }

  /**
   * Sort prompts by a specific option
   *
   * @param sortOption - Sort option value (e.g., 'newest', 'popular', 'trending')
   */
  async sortBy(sortOption: string): Promise<void> {
    await this.sortDropdown.selectOption(sortOption);
    await this.waitForPageLoad();
  }

  /**
   * Wait for prompts to load
   *
   * @param minCount - Minimum number of prompts expected
   */
  async waitForPrompts(minCount = 1): Promise<void> {
    await expect(this.promptCards).toHaveCount(minCount, { timeout: 10000 });
  }

  /**
   * Verify home page is displayed
   */
  async verifyPageLoaded(): Promise<void> {
    await expect(this.searchInput).toBeVisible();
    // At least header should be visible
    await expect(this.page.locator('header')).toBeVisible();
  }

  /**
   * Check if no results message is displayed
   *
   * @returns True if no results found
   */
  async hasNoResults(): Promise<boolean> {
    const count = await this.getPromptCount();
    return count === 0;
  }

  /**
   * Clear search input
   */
  async clearSearch(): Promise<void> {
    await this.searchInput.clear();
  }
}
