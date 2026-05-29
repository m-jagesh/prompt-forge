/**
 * Comments Components Module
 * Centralized exports for comment UI components
 */

export { CommentForm } from './CommentForm';
export { CommentItem } from './CommentItem';
export { CommentList } from './CommentList';
export { ReactionBar } from './ReactionBar';
export { ReactionButton, getReactionType, getReactionValue } from './ReactionButton';

// Export existing CommentThread for backward compatibility
export { CommentThread } from './CommentThread';
