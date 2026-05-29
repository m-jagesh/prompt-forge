/**
 * Test Data Factory
 *
 * Generates consistent, realistic test data for E2E tests.
 * Uses faker.js for randomization to ensure unique data across test runs.
 */

import { faker } from '@faker-js/faker';

/**
 * Test User Data Structure
 */
export interface TestUser {
  email: string;
  password: string;
  displayName: string;
}

/**
 * Test Prompt Data Structure
 */
export interface TestPrompt {
  title: string;
  description: string;
  promptText: string;
  promptType: string;
  tags: string[];
}

/**
 * Test Comment Data Structure
 */
export interface TestComment {
  commentText: string;
  authorName?: string;
}

/**
 * Test Data Factory Class
 *
 * Provides static methods for generating test data with sensible defaults
 * and the ability to override specific fields.
 */
export class TestDataFactory {
  /**
   * Create a test user with random data
   *
   * @param overrides - Optional fields to override defaults
   * @returns TestUser object
   *
   * @example
   * const user = TestDataFactory.createUser({ email: 'specific@example.com' });
   */
  static createUser(overrides?: Partial<TestUser>): TestUser {
    return {
      email: faker.internet.email().toLowerCase(),
      password: 'Test123!@#',
      displayName: faker.person.fullName(),
      ...overrides,
    };
  }

  /**
   * Create a test prompt with random data
   *
   * @param overrides - Optional fields to override defaults
   * @returns TestPrompt object
   *
   * @example
   * const prompt = TestDataFactory.createPrompt({ title: 'My Custom Title' });
   */
  static createPrompt(overrides?: Partial<TestPrompt>): TestPrompt {
    return {
      title: faker.lorem.sentence({ min: 3, max: 8 }),
      description: faker.lorem.paragraph({ min: 1, max: 3 }),
      promptText: faker.lorem.paragraphs(3, '\n\n'),
      promptType: 'chatgpt',
      tags: [faker.word.noun(), faker.word.adjective()],
      ...overrides,
    };
  }

  /**
   * Create a test comment with random data
   *
   * @param overrides - Optional fields to override defaults
   * @returns TestComment object
   *
   * @example
   * const comment = TestDataFactory.createComment({ commentText: 'Great prompt!' });
   */
  static createComment(overrides?: Partial<TestComment>): TestComment {
    return {
      commentText: faker.lorem.sentence({ min: 5, max: 15 }),
      authorName: faker.person.fullName(),
      ...overrides,
    };
  }

  /**
   * Generate a unique email address for testing
   *
   * @returns Unique email string
   */
  static generateUniqueEmail(): string {
    const timestamp = Date.now();
    return `test.${timestamp}@example.com`;
  }

  /**
   * Generate a random tag
   *
   * @returns Random tag string
   */
  static generateTag(): string {
    return faker.word.noun();
  }

  /**
   * Generate multiple random tags
   *
   * @param count - Number of tags to generate
   * @returns Array of tag strings
   */
  static generateTags(count: number): string[] {
    return Array.from({ length: count }, () => this.generateTag());
  }

  /**
   * Generate a test admin user
   *
   * @returns TestUser with admin credentials
   */
  static createAdminUser(): TestUser {
    return {
      email: 'admin@example.com',
      password: 'Admin123!@#',
      displayName: 'Test Admin',
    };
  }

  /**
   * Generate a test moderator user
   *
   * @returns TestUser with moderator credentials
   */
  static createModeratorUser(): TestUser {
    return {
      email: 'moderator@example.com',
      password: 'Mod123!@#',
      displayName: 'Test Moderator',
    };
  }

  /**
   * Generate multiple test prompts
   *
   * @param count - Number of prompts to generate
   * @returns Array of TestPrompt objects
   */
  static createPrompts(count: number): TestPrompt[] {
    return Array.from({ length: count }, () => this.createPrompt());
  }

  /**
   * Generate multiple test comments
   *
   * @param count - Number of comments to generate
   * @returns Array of TestComment objects
   */
  static createComments(count: number): TestComment[] {
    return Array.from({ length: count }, () => this.createComment());
  }

  /**
   * Create test data for a complete prompt with metadata
   *
   * @returns Object with prompt and related data
   */
  static createCompletePrompt() {
    return {
      prompt: this.createPrompt(),
      author: this.createUser(),
      comments: this.createComments(faker.number.int({ min: 0, max: 10 })),
      rating: faker.number.float({ min: 1, max: 5, precision: 0.1 }),
      viewCount: faker.number.int({ min: 0, max: 1000 }),
      copyCount: faker.number.int({ min: 0, max: 500 }),
    };
  }
}

/**
 * Database Seed Utilities
 *
 * Helper functions for seeding the database with test data.
 * These should be used in global setup or test setup phases.
 */
export class DatabaseSeed {
  /**
   * Generate seed data for a test database
   *
   * @param config - Configuration for seed data generation
   * @returns Object with arrays of test data
   */
  static generateSeedData(config?: {
    userCount?: number;
    promptCount?: number;
    commentCount?: number;
  }) {
    const userCount = config?.userCount || 10;
    const promptCount = config?.promptCount || 20;
    const commentCount = config?.commentCount || 50;

    return {
      users: Array.from({ length: userCount }, () => TestDataFactory.createUser()),
      prompts: Array.from({ length: promptCount }, () => TestDataFactory.createPrompt()),
      comments: Array.from({ length: commentCount }, () => TestDataFactory.createComment()),
    };
  }

  /**
   * Get well-known test user credentials
   *
   * @returns Object with predefined test users
   */
  static getWellKnownUsers() {
    return {
      regularUser: {
        email: 'user@example.com',
        password: 'User123!@#',
        displayName: 'Test User',
      },
      admin: TestDataFactory.createAdminUser(),
      moderator: TestDataFactory.createModeratorUser(),
    };
  }
}
