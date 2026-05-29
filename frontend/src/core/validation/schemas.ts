/**
 * Form Validation Schemas
 * FEATURE_027: Security Enhancements - Input Validation
 *
 * Centralized validation schemas using Zod
 * Matches backend Data Annotations validation rules
 */

import { z } from 'zod';

// ============================================================================
// Common Validation Rules
// ============================================================================

/**
 * Email validation matching backend [EmailAddress] attribute
 */
export const emailSchema = z
  .string()
  .trim()
  .min(1, 'Email is required')
  .max(255, 'Email cannot exceed 255 characters')
  .email('Invalid email format');

/**
 * Password validation matching backend ASP.NET Identity rules
 */
export const passwordSchema = z
  .string()
  .min(8, 'Password must be at least 8 characters')
  .regex(/[A-Z]/, 'Password must contain an uppercase letter')
  .regex(/[a-z]/, 'Password must contain a lowercase letter')
  .regex(/\d/, 'Password must contain a digit')
  .regex(/[^A-Za-z0-9]/, 'Password must contain a special character');

/**
 * Display name validation
 */
export const displayNameSchema = z
  .string()
  .trim()
  .min(1, 'Display name cannot be empty or only whitespace')
  .max(100, 'Display name cannot exceed 100 characters')
  .optional();

/**
 * URL validation matching backend [Url] attribute
 */
export const urlSchema = z
  .string()
  .trim()
  .max(200, 'URL cannot exceed 200 characters')
  .url('Invalid URL format')
  .optional()
  .or(z.literal(''));

// ============================================================================
// Authentication Schemas
// ============================================================================

/**
 * Login form validation
 * Matches: backend/PromptVault.Contracts/Auth/Requests/LoginRequest.cs
 */
export const loginSchema = z.object({
  email: emailSchema,
  password: z.string().min(1, 'Password is required'),
  rememberMe: z.boolean().optional().default(false),
});

export type LoginFormData = z.infer<typeof loginSchema>;

/**
 * Registration form validation
 * Matches: backend/PromptVault.Contracts/Auth/Requests/RegisterRequest.cs
 */
export const registerSchema = z
  .object({
    email: emailSchema,
    password: passwordSchema,
    confirmPassword: z.string().min(1, 'Please confirm your password'),
    displayName: displayNameSchema,
  })
  .refine((data) => data.password === data.confirmPassword, {
    message: 'Passwords do not match',
    path: ['confirmPassword'],
  });

export type RegisterFormData = z.infer<typeof registerSchema>;

/**
 * Password reset request validation
 */
export const passwordResetRequestSchema = z.object({
  email: emailSchema,
});

export type PasswordResetRequestData = z.infer<typeof passwordResetRequestSchema>;

/**
 * Password reset validation
 */
export const passwordResetSchema = z
  .object({
    token: z.string().min(1, 'Reset token is required'),
    newPassword: passwordSchema,
    confirmPassword: z.string().min(1, 'Please confirm your password'),
  })
  .refine((data) => data.newPassword === data.confirmPassword, {
    message: 'Passwords do not match',
    path: ['confirmPassword'],
  });

export type PasswordResetData = z.infer<typeof passwordResetSchema>;

// ============================================================================
// Prompt Schemas
// ============================================================================

/**
 * Create prompt form validation
 * Matches: backend/PromptVault.Contracts/Prompts/Requests/CreatePromptRequest.cs
 * Note: .trim() applied to match backend IsNullOrWhiteSpace + Trim behavior
 */
export const createPromptSchema = z.object({
  title: z
    .string()
    .trim()
    .min(1, 'Title is required and cannot be only whitespace')
    .max(200, 'Title must not exceed 200 characters'),

  description: z
    .string()
    .trim()
    .min(1, 'Description is required and cannot be only whitespace')
    .max(1000, 'Description must not exceed 1000 characters'),

  promptText: z
    .string()
    .trim()
    .min(10, 'Prompt text must be at least 10 characters (whitespace-only text is not allowed)')
    .max(10000, 'Prompt text must not exceed 10000 characters'),

  promptType: z
    .string()
    .trim()
    .max(50, 'Prompt type must not exceed 50 characters')
    .optional()
    .or(z.literal('')),

  targetModels: z
    .array(
      z
        .string()
        .trim()
        .min(1, 'Model name cannot be empty')
        .max(100, 'Model name must not exceed 100 characters')
    )
    .optional(),

  languages: z
    .array(
      z
        .string()
        .trim()
        .min(1, 'Language name cannot be empty')
        .max(50, 'Language name must not exceed 50 characters')
    )
    .optional(),

  useCaseTags: z
    .array(
      z.string().trim().min(1, 'Tag cannot be empty').max(50, 'Tag must not exceed 50 characters')
    )
    .min(1, 'At least one use case tag is required')
    .max(10, 'Maximum 10 use case tags allowed')
    .refine(
      (tags) => {
        const normalized = tags.map((t) => t.toLowerCase());
        return new Set(normalized).size === tags.length;
      },
      { message: 'Duplicate tags are not allowed' }
    ),

  contentFormat: z.enum(['PlainText', 'Markdown']).optional().default('PlainText'),
});

export type CreatePromptFormData = z.infer<typeof createPromptSchema>;

/**
 * Update prompt form validation
 * Matches: backend/PromptVault.Contracts/Prompts/Requests/UpdatePromptRequest.cs
 */
export const updatePromptSchema = createPromptSchema;

export type UpdatePromptFormData = z.infer<typeof updatePromptSchema>;

// ============================================================================
// Comment Schemas
// ============================================================================

/**
 * Create comment form validation
 * Matches: backend/PromptVault.Contracts/Comments/Requests/CreateCommentRequest.cs
 */
export const createCommentSchema = z.object({
  authorName: z
    .string()
    .trim()
    .min(1, 'Name is required and cannot be only whitespace')
    .max(100, 'Name must not exceed 100 characters')
    .optional(),

  authorEmail: z
    .string()
    .trim()
    .email('Invalid email format')
    .max(255, 'Email must not exceed 255 characters')
    .optional(),

  commentText: z
    .string()
    .trim()
    .min(1, 'Comment is required and cannot be only whitespace')
    .max(2000, 'Comment must not exceed 2000 characters'),

  parentCommentId: z.string().uuid().optional(),
});

export type CreateCommentFormData = z.infer<typeof createCommentSchema>;

/**
 * Update comment form validation
 */
export const updateCommentSchema = z.object({
  commentText: z
    .string()
    .trim()
    .min(1, 'Comment is required and cannot be only whitespace')
    .max(2000, 'Comment must not exceed 2000 characters'),
});

export type UpdateCommentFormData = z.infer<typeof updateCommentSchema>;

// ============================================================================
// User Profile Schemas
// ============================================================================

/**
 * Update user profile validation
 */
export const updateProfileSchema = z.object({
  displayName: z
    .string()
    .trim()
    .max(100, 'Display name cannot exceed 100 characters')
    .optional()
    .or(z.literal('')),

  bio: z.string().trim().max(500, 'Bio cannot exceed 500 characters').optional().or(z.literal('')),

  website: urlSchema,

  location: z
    .string()
    .trim()
    .max(100, 'Location cannot exceed 100 characters')
    .optional()
    .or(z.literal('')),

  twitterHandle: z
    .string()
    .trim()
    .max(50, 'Twitter handle cannot exceed 50 characters')
    .regex(/^@?[\w]+$/, 'Invalid Twitter handle format')
    .optional()
    .or(z.literal('')),

  githubUsername: z
    .string()
    .trim()
    .max(50, 'GitHub username cannot exceed 50 characters')
    .regex(/^[\w-]+$/, 'Invalid GitHub username format')
    .optional()
    .or(z.literal('')),
});

export type UpdateProfileFormData = z.infer<typeof updateProfileSchema>;

// ============================================================================
// Search Schemas
// ============================================================================

/**
 * Search prompts validation
 */
export const searchPromptsSchema = z.object({
  searchTerm: z
    .string()
    .trim()
    .max(200, 'Search term cannot exceed 200 characters')
    .optional()
    .or(z.literal('')),

  promptType: z.string().trim().optional(),
  targetModel: z.string().trim().optional(),
  language: z.string().trim().optional(),
  useCaseTag: z.string().trim().optional(),
  sort: z.enum(['recent', 'popular', 'topRated']).optional(),
  pageSize: z.number().min(1).max(50).optional(),
});

export type SearchPromptsFormData = z.infer<typeof searchPromptsSchema>;

// ============================================================================
// Rating/Voting Schemas
// ============================================================================

/**
 * Rating validation
 */
export const ratingSchema = z.object({
  value: z.number().int().min(1, 'Rating must be at least 1').max(5, 'Rating cannot exceed 5'),
});

export type RatingFormData = z.infer<typeof ratingSchema>;

// ============================================================================
// Admin Schemas
// ============================================================================

/**
 * Content moderation validation
 */
export const moderationSchema = z.object({
  reason: z
    .string()
    .trim()
    .min(10, 'Reason must be at least 10 characters and cannot be only whitespace')
    .max(500, 'Reason cannot exceed 500 characters'),

  notes: z.string().trim().max(1000, 'Notes cannot exceed 1000 characters').optional(),
});

export type ModerationFormData = z.infer<typeof moderationSchema>;

// ============================================================================
// Utility Functions
// ============================================================================

/**
 * Validate form data against a schema
 * Returns validation errors or null if valid
 */
export function validateFormData<T>(
  schema: z.ZodSchema<T>,
  data: unknown
): { success: true; data: T } | { success: false; errors: Record<string, string> } {
  const result = schema.safeParse(data);

  if (result.success) {
    return { success: true, data: result.data };
  }

  // Convert Zod errors to field-level error object
  const errors: Record<string, string> = {};
  result.error.errors.forEach((error) => {
    const path = error.path.join('.');
    errors[path] = error.message;
  });

  return { success: false, errors };
}

/**
 * Get validation error for a specific field
 */
export function getFieldError(
  errors: Record<string, string> | undefined,
  field: string
): string | undefined {
  return errors?.[field];
}

/**
 * Check if form has any errors
 */
export function hasErrors(errors: Record<string, string> | undefined): boolean {
  return !!errors && Object.keys(errors).length > 0;
}
