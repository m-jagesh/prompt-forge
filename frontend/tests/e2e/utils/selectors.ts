/**
 * Shared Selectors for E2E Tests
 *
 * Centralized selectors using data-testid attributes.
 * When adding new selectors, follow the naming convention:
 * - Components: component-name
 * - Actions: action-name-button (e.g., login-button, submit-button)
 * - Inputs: field-name-input (e.g., email-input, password-input)
 * - Lists: item-name-list (e.g., prompt-list, comment-list)
 * - Items: item-name (e.g., prompt-card, comment-item)
 */

export const Selectors = {
  /**
   * Authentication related selectors
   */
  auth: {
    emailInput: '#email',
    passwordInput: '#password',
    displayNameInput: '#displayName',
    loginButton: 'button[type="submit"]',
    registerButton: 'button[type="submit"]',
    logoutButton: '[data-testid="logout-button"]',
    resetPasswordButton: 'button[type="submit"]',
    errorMessage: '[role="alert"]',
    successMessage: '[role="status"]',
    loginForm: 'form',
    registerForm: 'form',
  },

  /**
   * Prompt related selectors
   */
  prompts: {
    searchInput: '[data-testid="search-input"]',
    searchButton: '[data-testid="search-button"]',
    filterButton: '[data-testid="filter-button"]',
    sortDropdown: '[data-testid="sort-dropdown"]',
    submitButton: '[data-testid="submit-prompt-button"]',
    editButton: '[data-testid="edit-prompt-button"]',
    deleteButton: '[data-testid="delete-prompt-button"]',
    saveButton: '[data-testid="save-prompt-button"]',
    cancelButton: '[data-testid="cancel-button"]',

    promptCard: '[data-testid="prompt-card"]',
    promptList: '[data-testid="prompt-list"]',
    promptTitle: '[data-testid="prompt-title"]',
    promptDescription: '[data-testid="prompt-description"]',
    promptText: '[data-testid="prompt-text"]',
    promptType: '[data-testid="prompt-type"]',
    promptTags: '[data-testid="prompt-tags"]',

    titleInput: '[data-testid="title-input"]',
    descriptionInput: '[data-testid="description-input"]',
    promptTextInput: '[data-testid="prompt-text-input"]',
    typeSelect: '[data-testid="type-select"]',
    tagsInput: '[data-testid="tags-input"]',

    ratingDisplay: '[data-testid="rating-display"]',
    starButton: '[data-testid="star-button"]',
    copyButton: '[data-testid="copy-button"]',
    shareButton: '[data-testid="share-button"]',
  },

  /**
   * Comment related selectors
   */
  comments: {
    commentForm: '[data-testid="comment-form"]',
    commentInput: '[data-testid="comment-input"]',
    submitButton: '[data-testid="comment-submit-button"]',
    cancelButton: '[data-testid="comment-cancel-button"]',

    commentList: '[data-testid="comment-list"]',
    commentItem: '[data-testid="comment-item"]',
    commentText: '[data-testid="comment-text"]',
    commentAuthor: '[data-testid="comment-author"]',
    commentDate: '[data-testid="comment-date"]',

    upvoteButton: '[data-testid="comment-upvote-button"]',
    downvoteButton: '[data-testid="comment-downvote-button"]',
    voteCount: '[data-testid="vote-count"]',

    replyButton: '[data-testid="reply-button"]',
    editButton: '[data-testid="edit-comment-button"]',
    deleteButton: '[data-testid="delete-comment-button"]',

    sortSelect: '[data-testid="comment-sort-select"]',
    loadMoreButton: '[data-testid="load-more-comments-button"]',
  },

  /**
   * Admin related selectors
   */
  admin: {
    dashboard: '[data-testid="admin-dashboard"]',
    statsCard: '[data-testid="stats-card"]',

    moderationQueue: '[data-testid="moderation-queue"]',
    moderationItem: '[data-testid="moderation-item"]',
    approveButton: '[data-testid="approve-button"]',
    rejectButton: '[data-testid="reject-button"]',
    banButton: '[data-testid="ban-button"]',

    userList: '[data-testid="user-list"]',
    userItem: '[data-testid="user-item"]',
    roleSelect: '[data-testid="role-select"]',
    assignRoleButton: '[data-testid="assign-role-button"]',
    removeRoleButton: '[data-testid="remove-role-button"]',

    searchInput: '[data-testid="admin-search-input"]',
    filterDropdown: '[data-testid="admin-filter-dropdown"]',
  },

  /**
   * Shared UI component selectors
   */
  shared: {
    header: 'header',
    footer: 'footer',
    nav: 'nav',
    logo: '[data-testid="logo"]',

    menuButton: '[data-testid="menu-button"]',
    profileButton: '[data-testid="profile-button"]',
    notificationButton: '[data-testid="notification-button"]',

    modal: '[data-testid="modal"]',
    modalClose: '[data-testid="modal-close"]',
    modalConfirm: '[data-testid="modal-confirm"]',
    modalCancel: '[data-testid="modal-cancel"]',

    toast: '[data-testid="toast"]',
    toastMessage: '[data-testid="toast-message"]',
    toastClose: '[data-testid="toast-close"]',

    loadingSpinner: '[data-testid="loading-spinner"]',
    errorBanner: '[data-testid="error-banner"]',

    homeLink: '[data-testid="home-link"]',
    loginLink: '[data-testid="login-link"]',
    registerLink: '[data-testid="register-link"]',
    profileLink: '[data-testid="profile-link"]',
  },
};

/**
 * Helper function to build a data-testid selector
 *
 * @param testId - The test ID value
 * @returns CSS selector string
 */
export function testId(testId: string): string {
  return `[data-testid="${testId}"]`;
}

/**
 * Helper function to build a data-testid selector with an index
 *
 * @param testId - The test ID value
 * @param index - The nth element (0-based)
 * @returns CSS selector string
 */
export function testIdNth(testId: string, index: number): string {
  return `[data-testid="${testId}"]:nth-of-type(${index + 1})`;
}
