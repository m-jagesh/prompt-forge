# PromptVault Frontend

**React 18 + TypeScript 5.8** - Modern web application for the Prompt Library, a community platform for sharing and discovering AI prompts.

[![React](https://img.shields.io/badge/React-18.3-61DAFB?logo=react)](https://react.dev/)
[![TypeScript](https://img.shields.io/badge/TypeScript-5.8-3178C6?logo=typescript)](https://www.typescriptlang.org/)
[![Vite](https://img.shields.io/badge/Vite-5.4-646CFF?logo=vite)](https://vitejs.dev/)
[![TailwindCSS](https://img.shields.io/badge/Tailwind-3.4-06B6D4?logo=tailwindcss)](https://tailwindcss.com/)
[![TanStack Query](https://img.shields.io/badge/TanStack_Query-5.83-FF4154?logo=react-query)](https://tanstack.com/query)

---

## 🎯 Overview

PromptVault Frontend is a modern, production-ready React application featuring:

✨ **Feature-Based Architecture** - Organized by business domain for better maintainability  
🎨 **shadcn/ui Components** - Beautiful, accessible UI built on Radix UI primitives  
⚡ **Lightning Fast** - Powered by Vite with HMR and optimized builds  
🔒 **Type-Safe** - End-to-end TypeScript with auto-generated API types  
📱 **Responsive Design** - Mobile-first approach with Tailwind CSS  
♿ **Accessible** - WCAG 2.1 compliant with ARIA support  
🧪 **Well Tested** - Comprehensive test coverage with Vitest  
🚀 **Optimized Performance** - Code splitting, lazy loading, and optimistic updates

---

## 📋 Table of Contents

- [Architecture](#-architecture-feature-based-structure)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [Key Features](#-key-features)
- [Getting Started](#-getting-started)
- [Development](#-development)
- [API Integration](#-api-integration)
- [Testing](#-testing)
- [Building & Deployment](#-building--deployment)
- [Contributing](#-contributing)

---

## 🏗️ Architecture: Feature-Based Structure

**Reorganized November 1, 2025** - All code is now organized by **business domain** instead of technical type.

### Why Feature-Based?

✅ **Better Organization** - Related code lives together  
✅ **Easier Navigation** - Find everything for a feature in one place  
✅ **Clear Boundaries** - Feature isolation prevents tight coupling  
✅ **Improved Scalability** - Easy to add new features without conflicts  
✅ **Team Ownership** - Teams can own specific features  
✅ **Reduced Cognitive Load** - Less context switching between files

### Directory Structure

```
src/
├── features/              # 🎯 Feature modules (self-contained business domains)
│   ├── auth/             # Authentication & authorization
│   ├── prompts/          # Prompt management (core feature)
│   ├── comments/         # Threaded comment system
│   ├── admin/            # Admin dashboard & tools
│   ├── search/           # Advanced search & filtering
│   ├── profile/          # User profiles
│   ├── bookmarks/        # Bookmark management
│   ├── ownership/        # Prompt ownership claims
│   ├── moderation/       # Content moderation
│   ├── metrics/          # Analytics & metrics
│   └── shared/           # Shared/reusable components
│
├── core/                 # 🛠️ Core infrastructure
│   ├── api/              # API client & services
│   ├── contexts/         # React contexts
│   ├── config/           # Configuration
│   └── storage/          # Storage utilities
│
├── tests/                # 🧪 Test files
│   ├── setup.ts
│   ├── mocks/
│   └── integration/
│
├── App.tsx               # Root component & routing
├── main.tsx              # Application entry point
└── index.css             # Global styles
```

### Path Aliases (ALWAYS USE)

```typescript
// ✅ CORRECT - Use path aliases
import { Button } from '@shared/ui/button';
import { PromptCard } from '@features/prompts/components/PromptCard';
import { apiClient } from '@core/api/client';
import { AuthContext } from '@core/contexts/AuthContext';

// ❌ WRONG - Don't use relative imports
import { Button } from '../../components/ui/button';
import { PromptCard } from '../components/PromptCard';
```

**See [STRUCTURE.md](./STRUCTURE.md) and [DEVELOPMENT_GUIDELINES.md](./DEVELOPMENT_GUIDELINES.md) for complete details.**

---

## �📋 Table of Contents

- [Overview](#overview)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Development Guidelines](#development-guidelines)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [API Client Usage](#api-client-usage)
- [Type Generation](#type-generation)
- [Testing](#testing)
- [Building & Deployment](#building--deployment)
- [Contributing](#contributing)

---

## 🎯 Overview

PromptVault Frontend is a modern React application that provides:

- Browse and search AI prompts for .NET development
- Submit and manage your own prompts
- Vote, rate, and comment on prompts
- View prompt version history
- Filter by tags, languages, and target AI models

---

## 🚀 v2 API Migration (November 2025)

### Overview

The frontend has been fully migrated to use **v2 API endpoints** for voting, moderation, and admin features. This provides:

- **Unified voting system** for prompts and comments
- **Enhanced moderation** with real-time feed and bulk actions
- **Improved admin features** with better user management and analytics
- **Better type safety** with comprehensive TypeScript interfaces
- **Optimistic updates** for instant UI feedback

### Key v2 Features

#### 1. Unified Voting System

**Components**: `VoteButtons` (shared), `VoteButton` (individual)  
**API**: `/api/v2/votes/*`  
**Hooks**: `useVoting`

- **Universal Component**: Single `VoteButtons` component works for both prompts and comments
- **Real-time Updates**: Optimistic UI updates with automatic rollback on error
- **Vote Statistics**: Display net score, upvote count, downvote count
- **Smart Toggle**: Click same vote to remove, opposite vote to switch
- **Accessibility**: Full keyboard navigation and ARIA support

**Usage Example**:

```tsx
import { VoteButtons } from '@features/shared/components/voting/VoteButtons';

// For prompts
<VoteButtons
  targetType="Prompt"
  targetId={promptId}
  variant="default"
  size="default"
  showNetScore={true}
/>

// For comments
<VoteButtons
  targetType="Comment"
  targetId={commentId}
  variant="ghost"
  size="sm"
/>
```

#### 2. Advanced Moderation System

**Components**: `ModerationFeed`, `FlagButton`, `FlagDialog`  
**API**: `/api/v2/admin/moderation/*`  
**Pages**: `/admin/moderation`

- **Real-time Feed**: Auto-refreshing moderation queue with live flag counts
- **Smart Filtering**: Filter by status (Pending, Resolved, Dismissed), content type, date range
- **Bulk Actions**: Select multiple items for batch resolve/dismiss operations
- **Flag Management**: View flag details, moderator notes, flag history
- **Content Preview**: Quick preview of flagged content without navigation

**Flag Types**:

- `spam` - Unwanted promotional content
- `inappropriate` - Offensive or unsuitable content
- `incorrect` - Factually wrong information
- `duplicate` - Repeated content
- `other` - Other issues with explanation required

#### 3. Enhanced Admin Dashboard

**Components**: `AdminDashboard`, `AdminLayout`, `AdminSidebar`  
**API**: `/api/v2/admin/*`  
**Pages**: `/admin/*`

- **User Management**: Search, suspend/unsuspend users, view activity
- **Role Management**: Assign/remove Admin and Moderator roles
- **Content Management**: View all prompts, hide/unhide content
- **Activity Logs**: Track admin and moderator actions
- **Analytics**: Platform statistics and trends

#### 4. Improved Type Safety

**Location**: `@core/api/types.ts`, `@core/api/v2/`

All v2 endpoints have comprehensive TypeScript interfaces:

```typescript
// Voting types
interface CastVoteRequest {
  targetType: 'Prompt' | 'Comment';
  targetId: string;
  voteType: 'Upvote' | 'Downvote';
}

interface VoteResponse {
  targetType: string;
  targetId: string;
  voteType: string;
  netScore: number;
  upvoteCount: number;
  downvoteCount: number;
  userVoteType: string | null;
}

// Moderation types
interface SubmitFlagRequest {
  contentId: string;
  contentType: 'prompt' | 'comment';
  reason: 'spam' | 'inappropriate' | 'incorrect' | 'duplicate' | 'other';
  details?: string;
}

interface FlaggedItemDto {
  id: string;
  contentId: string;
  contentType: string;
  reason: string;
  details: string | null;
  status: 'Pending' | 'Resolved' | 'Dismissed';
  flaggedAt: string;
  resolvedAt: string | null;
  contentPreview: ContentPreviewDto;
}
```

### Migration Benefits

1. **Performance**: Optimistic updates provide instant feedback
2. **Consistency**: Unified voting across all content types
3. **Maintainability**: Shared components reduce code duplication
4. **Type Safety**: Comprehensive TypeScript interfaces prevent errors
5. **User Experience**: Real-time updates and better error handling
6. **Accessibility**: Full keyboard and screen reader support

### API Structure

```
v2/
├── votes/
│   ├── POST /api/v2/votes/cast           # Cast upvote or downvote
│   ├── POST /api/v2/votes/remove         # Remove your vote
│   └── GET  /api/v2/votes/{target}/{id}  # Get vote statistics
│
├── admin/
│   ├── GET  /api/v2/admin/users          # List users
│   ├── POST /api/v2/admin/users/{id}/suspend
│   ├── POST /api/v2/admin/users/{id}/unsuspend
│   └── GET  /api/v2/admin/analytics      # Platform statistics
│
└── moderation/
    ├── POST /api/v2/admin/moderation/flags     # Submit flag
    ├── GET  /api/v2/admin/moderation/feed      # Get moderation feed
    ├── POST /api/v2/admin/moderation/{id}/resolve
    └── POST /api/v2/admin/moderation/{id}/dismiss
```

### Updated Components

**Migrated to v2**:

- ✅ `VoteButtons` - Unified voting component
- ✅ `PromptCard` - Uses VoteButtons component
- ✅ `PromptDetail` - Uses VoteButtons component
- ✅ `CommentSection` - Integrated VoteButtons
- ✅ `FlagDialog` - Uses v2 moderation API
- ✅ `ModerationFeed` - Enhanced feed with v2 endpoints
- ✅ `AdminDashboard` - Uses v2 admin API

### Testing

**Automated Tests**: `src/tests/integration/`

- `voting.test.tsx` - 15 test cases for voting system
- `comments.test.tsx` - 20+ test cases for comment interactions

**Manual Testing**: `docs/guides/manual-testing-checklist.md`

- 265+ checkboxes covering all v2 features
- Organized in 7 comprehensive phases

---

## 🆕 Recent Changes (October 2025)

### Admin Role-Based Access Control (RBAC)

- **AdminGuard Component**: Route guard for admin area
  - Checks if user has `Admin` or `Moderator` role
  - Redirects to login if not authenticated
  - Redirects to home with toast notification if lacking required role
  - Shows loading spinner while checking authentication
- **Admin Routes** (`/admin/*`):
  - `/admin` - Admin Dashboard (Admin & Moderator)
  - `/admin/moderation` - Moderation Queue (Admin & Moderator)
  - `/admin/users` - User Management (Admin only)
  - `/admin/moderators` - Moderator Management (Admin only)
  - `/admin/audit` - Audit Log (Admin only)
  - `/admin/metrics` - Metrics Dashboard (Admin only)
- **AdminLayout Component**: Shared layout for admin pages with AdminSidebar
- **AdminSidebar Component**: Role-based navigation menu
  - Shows "Dashboard" and "Moderation Queue" for Admin and Moderator
  - Shows "Users", "Moderators", "Audit Log" for Admin only
  - Filters menu items based on user's roles
- **User Management Page**: Manage users and assign/remove roles
  - Search users by email, username, or roles
  - Assign roles (Admin, Moderator, User) with dropdown
  - Remove roles with confirmation dialog
  - Last admin prevention (cannot remove Admin from last administrator)
  - Real-time role badge updates
- **Moderation Queue Page**: Content moderation interface
  - Filter prompts by status (All, Visible, Hidden)
  - Search by title or content
  - Hide prompts with reason (min 10 characters required)
  - Unhide prompts with confirmation
  - View hide reason and moderator info
  - Stats cards showing total/visible/hidden counts
- **UserRoleManager Component**: Reusable role management dropdown
  - Assign new roles with visual feedback
  - Remove existing roles with confirmation dialog
  - Loading states during mutations
  - Warning for last admin prevention

---

## 🛠️ Tech Stack

### Core Framework

| Technology       | Version | Purpose                                   |
| ---------------- | ------- | ----------------------------------------- |
| **React**        | 18.3    | UI library with concurrent features       |
| **TypeScript**   | 5.8     | Type-safe JavaScript with latest features |
| **Vite**         | 5.4     | Lightning-fast build tool with HMR        |
| **React Router** | v6      | Client-side routing with nested routes    |

### UI & Styling

| Technology                   | Purpose                                 |
| ---------------------------- | --------------------------------------- |
| **Tailwind CSS**             | Utility-first CSS framework             |
| **shadcn/ui**                | Accessible component library (Radix UI) |
| **Lucide React**             | Beautiful icon library (1000+ icons)    |
| **class-variance-authority** | Component variant management            |
| **tailwind-merge**           | Intelligent class merging               |
| **next-themes**              | Dark/light mode support                 |

### State Management & Data Fetching

| Technology            | Purpose                                        |
| --------------------- | ---------------------------------------------- |
| **TanStack Query v5** | Server state with caching & optimistic updates |
| **Axios**             | HTTP client with interceptors                  |
| **React Context**     | Global state (Auth, Theme)                     |
| **React Hook Form**   | Form state management                          |
| **Zod**               | Schema validation                              |

### Testing & Quality

| Technology          | Purpose                            |
| ------------------- | ---------------------------------- |
| **Vitest**          | Fast unit test framework           |
| **Testing Library** | React component testing            |
| **MSW**             | API mocking for tests              |
| **ESLint**          | Code linting with TypeScript rules |
| **happy-dom**       | Lightweight DOM for tests          |

### Additional Libraries

- **date-fns** - Modern date utility library
- **recharts** - Composable charting library
- **sonner** - Beautiful toast notifications
- **cmdk** - Command palette component
- **vaul** - Drawer component for mobile

---

## 📁 Complete Project Structure

**Feature-Based Architecture** - Every feature is self-contained with its own components, pages, hooks, and types:

```
frontend/
├── public/                           # Static assets
│   ├── favicon.ico
│   └── images/
│
├── src/
│   ├── features/                     # 🎯 Feature Modules (Business Domains)
│   │   │
│   │   ├── auth/                     # 🔐 Authentication & Authorization
│   │   │   ├── components/
│   │   │   │   ├── LoginForm.tsx
│   │   │   │   ├── RegisterForm.tsx
│   │   │   │   ├── UserMenu.tsx
│   │   │   │   ├── VerifyEmail.tsx
│   │   │   │   └── PasswordReset.tsx
│   │   │   ├── pages/
│   │   │   │   ├── LoginPage.tsx
│   │   │   │   ├── RegisterPage.tsx
│   │   │   │   ├── VerifyEmailPage.tsx
│   │   │   │   └── ResetPasswordPage.tsx
│   │   │   ├── hooks/
│   │   │   │   ├── useAuth.ts
│   │   │   │   └── useTokenRefresh.ts
│   │   │   ├── guards/
│   │   │   │   ├── ProtectedRoute.tsx
│   │   │   │   └── AdminGuard.tsx
│   │   │   └── types/
│   │   │       └── index.ts
│   │   │
│   │   ├── prompts/                  # 📝 Prompt Management (CORE FEATURE)
│   │   │   ├── components/
│   │   │   │   ├── PromptCard.tsx
│   │   │   │   ├── PromptDetail.tsx
│   │   │   │   ├── PromptForm.tsx
│   │   │   │   ├── VoteButtons.tsx
│   │   │   │   ├── RatingInput.tsx
│   │   │   │   ├── CopyButton.tsx
│   │   │   │   ├── VersionHistory.tsx
│   │   │   │   └── PromptMetadata.tsx
│   │   │   ├── pages/
│   │   │   │   ├── Home.tsx
│   │   │   │   ├── PromptDetail.tsx
│   │   │   │   ├── SubmitPrompt.tsx
│   │   │   │   ├── EditPrompt.tsx
│   │   │   │   └── PromptVersions.tsx
│   │   │   └── hooks/
│   │   │       ├── usePrompts.ts
│   │   │       ├── usePromptDetail.ts
│   │   │       ├── usePromptMutations.ts
│   │   │       ├── usePromptCopy.ts
│   │   │       ├── useVoting.ts
│   │   │       ├── useRating.ts
│   │   │       └── usePromptVersions.ts
│   │   │
│   │   ├── comments/                 # 💬 Threaded Comment System
│   │   │   ├── components/
│   │   │   │   ├── CommentSection.tsx
│   │   │   │   ├── CommentThread.tsx
│   │   │   │   ├── CommentItem.tsx
│   │   │   │   ├── CommentForm.tsx
│   │   │   │   ├── CommentVoteButtons.tsx
│   │   │   │   └── CommentSort.tsx
│   │   │   └── hooks/
│   │   │       ├── useComments.ts
│   │   │       ├── useCommentMutations.ts
│   │   │       └── useCommentVote.ts
│   │   │
│   │   ├── admin/                    # 👥 Admin Dashboard & Tools
│   │   │   ├── components/
│   │   │   │   ├── AdminLayout.tsx
│   │   │   │   ├── AdminSidebar.tsx
│   │   │   │   ├── UserTable.tsx
│   │   │   │   ├── UserRoleManager.tsx
│   │   │   │   ├── ModerationQueue.tsx
│   │   │   │   ├── ModerationFeed.tsx
│   │   │   │   ├── AdminStats.tsx
│   │   │   │   └── AuditLog.tsx
│   │   │   ├── pages/
│   │   │   │   ├── AdminDashboard.tsx
│   │   │   │   ├── UserManagement.tsx
│   │   │   │   ├── ModerationPage.tsx
│   │   │   │   ├── AuditLogPage.tsx
│   │   │   │   └── MetricsPage.tsx
│   │   │   └── hooks/
│   │   │       ├── useAdminUsers.ts
│   │   │       ├── useRoleManagement.ts
│   │   │       ├── useModerationQueue.ts
│   │   │       ├── useModeration.ts
│   │   │       └── useAuditLog.ts
│   │   │
│   │   ├── search/                   # 🔍 Advanced Search & Filtering
│   │   │   ├── components/
│   │   │   │   ├── SearchBar.tsx
│   │   │   │   ├── FilterPanel.tsx
│   │   │   │   ├── FilterBadges.tsx
│   │   │   │   ├── SortDropdown.tsx
│   │   │   │   └── MobileFilterSheet.tsx
│   │   │   ├── pages/
│   │   │   │   └── SearchResults.tsx
│   │   │   └── hooks/
│   │   │       ├── useSearch.ts
│   │   │       └── useFilters.ts
│   │   │
│   │   ├── profile/                  # 👤 User Profiles
│   │   ├── bookmarks/                # 🔖 Bookmark Management
│   │   ├── ownership/                # 🏆 Prompt Ownership Claims
│   │   ├── moderation/               # 🚩 Content Moderation
│   │   ├── metrics/                  # 📊 Analytics & Metrics
│   │   │
│   │   └── shared/                   # 🔄 Shared/Reusable Resources
│   │       ├── components/
│   │       │   ├── layout/
│   │       │   │   ├── Header.tsx
│   │       │   │   ├── Footer.tsx
│   │       │   │   └── Sidebar.tsx
│   │       │   ├── voting/
│   │       │   │   └── VoteButtons.tsx
│   │       │   ├── ErrorBoundary.tsx
│   │       │   ├── LoadingSpinner.tsx
│   │       │   ├── EmptyState.tsx
│   │       │   └── ConfirmDialog.tsx
│   │       ├── ui/                   # shadcn/ui components
│   │       │   ├── button.tsx
│   │       │   ├── dialog.tsx
│   │       │   ├── input.tsx
│   │       │   ├── select.tsx
│   │       │   └── ... (50+ components)
│   │       ├── hooks/
│   │       │   ├── use-mobile.tsx
│   │       │   ├── use-toast.ts
│   │       │   ├── use-debounce.ts
│   │       │   └── use-local-storage.ts
│   │       ├── lib/
│   │       │   ├── utils.ts
│   │       │   ├── cn.ts
│   │       │   ├── sessionId.ts
│   │       │   └── formatters.ts
│   │       └── types/
│   │           └── index.ts
│   │
│   ├── core/                         # 🛠️ Core Infrastructure
│   │   ├── api/
│   │   │   ├── client.ts             # Axios instance with interceptors
│   │   │   ├── types.ts              # Type definitions
│   │   │   ├── types.generated.ts    # Auto-generated from backend
│   │   │   └── v2/                   # v2 API services
│   │   │       ├── prompts.ts
│   │   │       ├── comments.ts
│   │   │       ├── votes.ts
│   │   │       ├── ratings.ts
│   │   │       ├── auth.ts
│   │   │       ├── admin.ts
│   │   │       └── moderation.ts
│   │   ├── contexts/
│   │   │   ├── AuthContext.tsx
│   │   │   ├── ThemeContext.tsx
│   │   │   └── ToastContext.tsx
│   │   ├── config/
│   │   │   ├── api.ts
│   │   │   ├── routes.ts
│   │   │   └── constants.ts
│   │   └── storage/
│   │       ├── localStorage.ts
│   │       └── sessionStorage.ts
│   │
│   ├── tests/                        # 🧪 Test Files
│   │   ├── setup.ts
│   │   ├── mocks/
│   │   │   ├── handlers.ts           # MSW handlers
│   │   │   ├── server.ts
│   │   │   └── data.ts
│   │   ├── integration/
│   │   │   ├── voting.test.tsx
│   │   │   └── comments.test.tsx
│   │   └── components/
│   │       ├── PromptCard.test.tsx
│   │       └── VoteButtons.test.tsx
│   │
│   ├── App.tsx                       # Root component & routing
│   ├── main.tsx                      # Application entry point
│   └── index.css                     # Global styles (Tailwind)
│
├── scripts/
│   └── generate-types.js             # Backend type generation
│
├── docs/
│   └── guides/
│       └── manual-testing-checklist.md
│
├── .env.example                      # Environment variables template
├── package.json                      # Dependencies & scripts
├── tsconfig.json                     # TypeScript configuration
├── tsconfig.app.json                 # App TypeScript config
├── tsconfig.node.json                # Node TypeScript config
├── vite.config.ts                    # Vite build configuration
├── vitest.config.ts                  # Test configuration
├── tailwind.config.ts                # Tailwind CSS configuration
├── postcss.config.js                 # PostCSS configuration
├── eslint.config.js                  # ESLint configuration
├── components.json                   # shadcn/ui configuration
│
├── STRUCTURE.md                      # Architecture documentation
├── DEVELOPMENT_GUIDELINES.md         # Development rules
└── README.md                         # This file
```

---

## ✨ Key Features & Capabilities

### Core Features

#### 🎯 Prompt Management

- **Browse & Discover** - Explore prompts with infinite scroll pagination (20 items per page)
- **Infinite Scroll** - Automatic loading as you scroll, with manual "Load More" fallback
- **Performance Optimized** - Smart caching (30s stale, 5min GC), scroll-based pagination
- **Sort Modes** - Recent, Popular, Top Rated, Most Viewed, Most Copied, Most Discussed
- **Back to Top** - Floating button appears when 100+ items loaded and scrolled >500px
- **Create & Edit** - Rich form with validation and auto-save drafts
- **Version History** - Track all changes with diff view and rollback
- **Metadata** - Tag by AI models, languages, and use cases
- **Search** - Full-text search with advanced filters
- **Rich Text & Markdown** - Format prompts with markdown for better readability
  - **Format Toggle** - Choose between Plain Text and Markdown when creating/editing
  - **Markdown Rendering** - Full GFM (GitHub Flavored Markdown) support
  - **Syntax Highlighting** - Code blocks with language-specific highlighting
  - **XSS Protection** - Safe HTML sanitization with DOMPurify
  - **Safe Tags** - Supports headings, lists, links, code blocks, blockquotes, tables
  - **Security** - Blocks script tags, event handlers, javascript: URLs
  - **Lazy Loading** - Markdown renderer code-split for performance
  - **Theme Support** - Syntax highlighting adapts to dark/light mode
  - **Accessibility** - Proper ARIA labels and keyboard navigation

#### ⬆️⬇️ Voting System (v2 API)

- **Universal Component** - Single `VoteButtons` works for prompts and comments
- **Smart Toggle** - Click same vote to remove, opposite to switch
- **Optimistic Updates** - Instant UI feedback with rollback on error
- **Vote Statistics** - Net score, upvote/downvote counts
- **Accessibility** - Full keyboard navigation and ARIA support

#### ⭐ Rating System

- **5-Star Rating** - Interactive star input with half-star support
- **Average Display** - Show average rating with count
- **User Feedback** - Toast notifications for success/error

#### 💬 Comment System

- **Threaded Replies** - Nested comments with unlimited depth
- **Comment Voting** - Upvote/downvote with optimistic updates
- **Sort Options** - Popular (by score) or Newest (by date)
- **Real-time Updates** - Auto-refresh on new comments

#### 📋 Copy Functionality

- **One-Click Copy** - Copy prompt text to clipboard
- **Copy Counter** - Track how many times copied
- **Rate Limiting** - 30 copies per minute per IP
- **Fallback Support** - Manual copy modal for older browsers

#### 🔐 Authentication & Authorization

- **JWT Tokens** - Access + refresh token pattern
- **Auto Refresh** - Seamless token renewal before expiration
- **Role-Based Access** - Admin, Moderator, User roles
- **Route Guards** - Protected routes with role checking
- **Email Verification** - Secure account verification flow
- **Password Reset** - Secure password recovery

#### 👥 Admin Dashboard

- **User Management** - Search, suspend, manage users
- **Role Assignment** - Assign/remove Admin/Moderator roles
- **Moderation Queue** - Review flagged content with filters
- **Content Management** - Hide/unhide prompts and comments
- **Audit Logs** - Track all admin actions
- **Analytics** - Platform statistics and trends

#### 🚩 Content Moderation

- **Flag Content** - Report spam, inappropriate content, etc.
- **Moderation Feed** - Real-time queue with auto-refresh
- **Bulk Actions** - Resolve/dismiss multiple flags
- **Smart Filtering** - Filter by status, type, reason, date
- **Content Preview** - Quick view without navigation

#### 🔖 Bookmarks

- **Save Favorites** - Bookmark prompts for later
- **Organize** - View and manage all bookmarks
- **Quick Toggle** - One-click bookmark/unbookmark

#### 🏆 Ownership

- **Claim Prompts** - Claim anonymous prompts you created
- **Owner Badge** - Visual indicator for owners
- **Edit Rights** - Only owners can edit/delete

#### 📊 Metrics & Analytics

- **Dashboard Charts** - Visualize trends with Recharts
- **User Statistics** - View your contribution stats
- **Platform Health** - Monitor overall platform metrics

### Technical Features

#### 🎨 UI/UX Excellence

- **shadcn/ui Library** - 50+ accessible components
- **Dark Mode** - System-aware theme switching
- **Responsive Design** - Mobile-first with breakpoints
- **Loading States** - Skeleton loaders and spinners
- **Error Boundaries** - Graceful error handling
- **Toast Notifications** - Beautiful feedback with Sonner
- **Command Palette** - Quick navigation with Cmd+K

#### ⚡ Performance Optimizations

- **Code Splitting** - Lazy load routes and components
- **Prefetching** - Preload data on hover
- **Optimistic Updates** - Instant UI feedback
- **Caching Strategy** - Smart cache invalidation
- **Image Optimization** - Lazy loading and compression
- **Bundle Size** - Tree shaking and minification

#### 🔒 Security Features

- **XSS Protection** - Sanitized user input
- **CSRF Protection** - Token-based security
- **Rate Limiting** - Client-side throttling
- **Secure Storage** - HTTP-only cookies for tokens
- **Input Validation** - Zod schemas + React Hook Form

#### ♿ Accessibility (WCAG 2.1)

- **Keyboard Navigation** - Full keyboard support
- **Screen Readers** - ARIA labels and live regions
- **Focus Management** - Proper focus indicators
- **Color Contrast** - AAA compliance
- **Semantic HTML** - Proper heading hierarchy

---

## 🚀 Recent Updates & Migrations

### Performance Optimization (November 14, 2025)

**PERF-007: Image Lazy Loading** - Infrastructure for efficient image loading:

- ✅ LazyImage component with Intersection Observer API
- ✅ Loading skeletons and error states
- ✅ 30-50% faster initial page load (when images present)
- ✅ Ready for user avatars, thumbnails, and badges
- ✅ Preventive optimization for future features

See [docs/LAZY_LOADING.md](docs/LAZY_LOADING.md) for usage guide.

### v2 API Migration (November 2025)

The frontend has been fully migrated to **v2 API endpoints** with significant improvements:

#### What Changed

- ✅ **Unified Voting** - Single endpoint for all vote types
- ✅ **Enhanced Moderation** - Real-time feed with bulk actions
- ✅ **Better Type Safety** - Comprehensive TypeScript interfaces
- ✅ **Improved Performance** - Optimistic updates everywhere
- ✅ **Consistent Patterns** - Shared components across features

#### Migration Benefits

1. **Performance** - Instant feedback with optimistic updates
2. **Consistency** - Unified voting across all content types
3. **Maintainability** - Shared components reduce duplication
4. **Type Safety** - Auto-generated types prevent errors
5. **UX** - Better error handling and loading states
6. **Accessibility** - Full keyboard and screen reader support

#### API Structure

```
v2/
├── votes/          # Unified voting for prompts & comments
├── admin/          # User management & analytics
└── moderation/     # Content moderation & flags
```

See [v2 API Migration](#-v2-api-migration-november-2025) section for complete details.

---

## 🏁 Key Features (Detailed)

### Infinite Scroll Pagination

**Components**: `Home.tsx`  
**Hooks**: `useInfinitePrompts.ts`, `useIntersectionObserver.ts`  
**API**: TanStack Query v5 `useInfiniteQuery`

- **Automatic Loading**: Triggers next page fetch when scrolling within 100px of bottom
  - Uses native Intersection Observer API for efficient scroll detection
  - No scroll event listeners for better performance
  - Threshold: 0.1 (10% visible triggers load)
- **Manual Fallback**: "Load More" button for accessibility and user control
  - Always visible as backup if auto-scroll fails
  - Keyboard accessible (Tab + Enter)
  - Shows loading spinner during fetch
- **Pagination Configuration**:
  - 20 prompts per page (increased from initial 10)
  - Skip/take offset-based pagination
  - Calculates skip as: `pageParam * 20`
  - Detects last page when items.length < 20
- **Smart Caching**: TanStack Query cache management
  - `staleTime: 30000ms` (30 seconds) - data freshness window
  - `gcTime: 300000ms` (5 minutes) - garbage collection after inactive
  - Separate query keys per sort mode: `['prompts', 'infinite', sortMode]`
  - Cached pages persist until user refreshes or changes sort
- **Performance Optimizations**:
  - Scroll position tracking with `useState` for Back to Top button
  - Performance warning when 200+ items loaded (console.warn)
  - Back to Top button only shows when: `itemCount > 100 && scrollY > 500`
  - Smooth scroll behavior for better UX
- **Error Handling & Retry**: Comprehensive error management
  - Maximum 3 retry attempts with counter tracking
  - Toast notifications for failures
  - Retry button in error UI (disabled after max attempts)
  - Automatic retry counter reset on successful fetch
- **Sort Mode Reset**: Auto-scroll to top when changing sort modes
  - Prevents confusing mid-page transitions
  - Smooth scroll animation
  - Query cache reset for new sort mode
- **Loading States**: Clear visual feedback at all stages
  - Initial load: Full-page skeleton loader (5 cards)
  - Fetching next page: Spinner with "Loading more..." text
  - Error state: Alert with error message and retry button
  - End state: "You've reached the end! 🎉" message
- **Accessibility**: WCAG 2.1 compliant
  - ARIA labels on all interactive elements
  - Keyboard accessible Load More button
  - Screen reader announcements for loading states
  - Focus management maintained during pagination

### Custom Hook: `useInfinitePrompts`

```typescript
import { useInfinitePrompts } from '@features/prompts/hooks/useInfinitePrompts';

const {
  data, // InfiniteData<PromptListResponse>
  fetchNextPage, // () => void
  hasNextPage, // boolean
  isFetchingNextPage, // boolean
  isLoading, // boolean
  error, // Error | null
} = useInfinitePrompts('popular');

// Access all loaded prompts
const allPrompts = data?.pages.flatMap((page) => page.items) ?? [];
```

**Features**:

- TypeScript generics for type-safe pagination
- Automatic page parameter management
- Built-in loading and error states
- Cache invalidation on mutation
- Respects all sort modes (recent, popular, topRated, etc.)

### Custom Hook: `useIntersectionObserver`

```typescript
import { useIntersectionObserver } from '@features/shared/hooks/useIntersectionObserver';

const loadMoreRef = useIntersectionObserver(
  () => {
    if (hasNextPage && !isFetchingNextPage) {
      fetchNextPage();
    }
  },
  {
    rootMargin: '100px',  // Trigger 100px before element visible
    threshold: 0.1,       // Trigger when 10% visible
  }
);

// Attach ref to trigger element
<div ref={loadMoreRef}>Scroll trigger</div>
```

**Features**:

- Automatic cleanup on unmount
- Configurable root, rootMargin, and threshold
- TypeScript interfaces for type safety
- Works with any scrollable container

### Prompt Copy Counter

**Components**: `CopyButton.tsx`, `CopyFallbackModal.tsx`  
**Hooks**: `usePromptCopy.ts`  
**Utilities**: `sessionId.ts`

- **One-Click Copying**: Copies prompt text to clipboard with visual feedback
  - Clipboard API integration
  - Checkmark animation after successful copy (2 seconds)
  - Toast notifications for success/error states
- **Copy Count Display**: Shows how many times a prompt has been copied
  - Badge format: "Copy (42)" or "Copy"
  - Displayed in PromptCard meta section alongside views/comments
  - Updated optimistically before server confirmation
- **Rate Limiting**: 30 copies per minute per IP address
  - Toast notification: "Too many copies. Try again in 1 minute"
  - Automatically retries after rate limit window
- **Fallback Support**: Manual copy modal for browsers without clipboard API
  - Selectable textarea with prompt text
  - Instructions for manual copying
  - Fallback to `document.execCommand('copy')`
- **Accessibility**: ARIA labels and keyboard support
  - Label: "Copy prompt to clipboard"
  - Visual feedback for all states (idle, loading, success, error)

### Custom Hook: `usePromptCopy`

```typescript
import { usePromptCopy } from '@/hooks/usePromptCopy';

const { copy, isLoading, isError, error } = usePromptCopy({
  promptId: '550e8400-e29b-41d4-a716-446655440000',
  promptText: 'Write a unit test for...',
  onSuccess: () => console.log('Copied!'),
});

// Trigger copy operation
copy(); // Copies to clipboard and increments server count
```

**Features**:

- TanStack Query mutation with optimistic updates
- Automatic cache invalidation (prompt detail + list)
- Rollback on error with user notification
- Handles 404 (prompt not found) and 429 (rate limited)

### Component: `CopyButton`

```tsx
<CopyButton
  promptId={prompt.id}
  promptText={prompt.promptText}
  copyCount={prompt.copyCount}
  variant="outline"
  size="sm"
  showLabel={true}
  showCount={true}
/>
```

**Props**:

- `promptId` - UUID of the prompt
- `promptText` - Text to copy to clipboard
- `copyCount` - Current copy count (optional)
- `variant` - Button style: 'default', 'ghost', 'outline'
- `size` - Button size: 'default', 'sm', 'lg', 'icon'
- `showLabel` - Display "Copy" label (default: true)
- `showCount` - Display copy count badge (default: false)

### Comment Voting System

**Components**: `VoteButtons.tsx`, `CommentSort.tsx`  
**Hooks**: `useCommentVote.ts`  
**Utilities**: `sessionId.ts`

- **Upvote/Downvote**: Interactive buttons with visual feedback
  - Green highlight for active upvote
  - Red highlight for active downvote
  - Vote counts displayed on buttons
  - Net score displayed between buttons with color coding
- **Toggle Behavior**: Click same vote to remove, opposite to change
- **Optimistic Updates**: Instant UI feedback before server confirmation
  - Automatically rolls back on error
  - Updates nested comment trees recursively
- **Rate Limiting**: 10 votes per minute per session
  - Toast notification on rate limit: "Try again in 1 minute"
- **Session Management**: Anonymous voting using localStorage UUID
  - Auto-generates session ID on first visit
  - Graceful degradation if localStorage unavailable
  - Vote buttons disabled in private browsing mode
- **Accessibility**: Full keyboard navigation and screen reader support
  - ARIA labels: "Upvote this comment", "Downvote this comment"
  - ARIA live region announces score changes
  - Space/Enter key support

### Comment Sorting

**Component**: `CommentSort.tsx`

- **Sort Options**: Popular (default) and Newest
  - Popular: Sorts by net score (upvotes - downvotes) descending
  - Newest: Sorts by creation time descending
- **Smart Sorting**: Top-level comments sorted by selection, replies always chronological
- **Dropdown UI**: Select component in comments section header
- **Accessibility**: ARIA label "Sort comments by"

### Session ID Management

**Utility**: `lib/sessionId.ts`

```typescript
import { getSessionId, isLocalStorageAvailable } from '@/lib/sessionId';

// Get or create session ID
const sessionId = getSessionId(); // Returns UUID v4

// Check if voting is available
if (isLocalStorageAvailable()) {
  // Enable voting features
}
```

### Custom Hooks

**`useCommentVote`**: TanStack Query mutation for voting

```typescript
const { vote, isLoading, isLocalStorageAvailable } = useCommentVote({
  promptId,
  commentId,
});

// Cast a vote
vote('upvote'); // or 'downvote'
```

---

## 🚀 Getting Started

### Prerequisites

| Requirement        | Version | Purpose                            |
| ------------------ | ------- | ---------------------------------- |
| **Node.js**        | 18+     | JavaScript runtime                 |
| **npm** or **bun** | Latest  | Package manager                    |
| **Backend API**    | Running | Must be on `http://localhost:5118` |
| **Git**            | Latest  | Version control                    |

### Quick Start

```bash
# 1. Clone the repository
git clone https://github.com/jigiman/prompt-forge-devs.git
cd prompt-forge-devs/frontend

# 2. Install dependencies
npm install
# or with bun (faster)
bun install

# 3. Copy environment template
cp .env.example .env

# 4. Start development server
npm run dev
# or
bun dev

# 5. Open browser
# Navigate to http://localhost:8080
```

### First Time Setup

1. **Verify Backend is Running**

   ```bash
   # Check if backend API is accessible
   curl http://localhost:5118/api/v2/health
   ```

2. **Generate Types from Backend**

   ```bash
   npm run generate-types
   ```

3. **Run Tests (Optional)**

   ```bash
   npm test
   ```

4. **Start Coding!**
   - See [DEVELOPMENT_GUIDELINES.md](./DEVELOPMENT_GUIDELINES.md) for conventions
   - See [STRUCTURE.md](./STRUCTURE.md) for architecture details

---

## ⚙️ Configuration

### Environment Variables

Create a `.env` file in the frontend root:

```env
# API Base URL
VITE_API_URL=http://localhost:5118/api/v2

# Optional: Enable development features
VITE_ENABLE_DEBUG=true
```

### Configuration Options

| Variable            | Description          | Default                        |
| ------------------- | -------------------- | ------------------------------ |
| `VITE_API_URL`      | Backend API base URL | `http://localhost:5118/api/v2` |
| `VITE_ENABLE_DEBUG` | Enable debug logging | `false`                        |

---

## 📡 API Client Usage

### Overview

The API client is built with **Axios** and provides type-safe methods for all backend endpoints. Types are automatically generated from the backend C# models.

### Basic Usage

```typescript
import { promptsApi, commentsApi, votesApi } from '@/services/api';

// Get recent prompts
const prompts = await promptsApi.getRecent(10);

// Get prompt by ID
const prompt = await promptsApi.getById('prompt-id');

// Create new prompt
const newPrompt = await promptsApi.create({
  title: 'My Prompt',
  description: 'Description',
  promptText: 'The actual prompt text',
  targetModels: ['GPT-4', 'Claude'],
  languages: ['C#'],
  useCaseTags: ['Testing', 'Unit Testing'],
});

// Submit vote
await votesApi.upvote('prompt-id');

// Add comment
await commentsApi.create('prompt-id', {
  authorName: 'John Doe',
  authorEmail: 'john@example.com',
  commentText: 'Great prompt!',
  parentCommentId: undefined,
});
```

### Using with TanStack Query

```typescript
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { promptsApi } from '@/services/api';

function MyComponent() {
  const queryClient = useQueryClient();

  // Fetch data
  const { data, isLoading, error } = useQuery({
    queryKey: ['prompts', 'recent'],
    queryFn: () => promptsApi.getRecent(10),
  });

  // Mutation with cache invalidation
  const createMutation = useMutation({
    mutationFn: promptsApi.create,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['prompts'] });
    },
  });

  return (
    <div>
      {isLoading && <div>Loading...</div>}
      {error && <div>Error: {error.message}</div>}
      {data && data.map(prompt => <div key={prompt.id}>{prompt.title}</div>)}
    </div>
  );
}
```

### Available API Services

#### `promptsApi`

```typescript
// List prompts (paginated)
promptsApi.list(params: { page, pageSize, sortBy, sortOrder, ... })

// Get single prompt
promptsApi.getById(id: string)

// Create prompt
promptsApi.create(data: CreatePromptRequest)

// Update prompt
promptsApi.update(id: string, data: UpdatePromptRequest)

// Delete prompt
promptsApi.delete(id: string)

// Increment views/copies
promptsApi.incrementViewCount(id: string)
promptsApi.incrementCopyCount(id: string)

// Helper methods
promptsApi.getRecent(pageSize: number)
promptsApi.getPopular(pageSize: number)
promptsApi.getTrending(pageSize: number)
```

#### `commentsApi`

```typescript
// List comments for a prompt
commentsApi.listByPrompt(promptId: string)

// Create comment
commentsApi.create(promptId: string, data: CreateCommentRequest)

// Delete comment
commentsApi.delete(commentId: string)
```

#### `votesApi`

```typescript
// Vote on prompt
votesApi.upvote(promptId: string)
votesApi.downvote(promptId: string)
votesApi.removeVote(promptId: string)

// Toggle vote (smart upvote/downvote)
votesApi.toggleUpvote(promptId: string)
votesApi.toggleDownvote(promptId: string)
```

#### `ratingsApi`

```typescript
// Rate prompt (1-5 stars)
ratingsApi.rate(promptId: string, ratingValue: number)

// Remove rating
ratingsApi.removeRating(promptId: string)
```

---

## 🔄 Type Generation

### Overview

TypeScript types are **automatically generated** from the backend C# models. This ensures perfect type safety between frontend and backend.

### How It Works

1. Script scans `backend/PromptVault.Api/Models/` directory
2. Parses C# property syntax: `public Type Name { get; set; }`
3. Maps C# types to TypeScript equivalents
4. **Converts PascalCase → camelCase** automatically
5. Outputs to `src/services/api/types.generated.ts`

### Usage

```bash
# Generate types manually
npm run generate-types

# Types are automatically generated during build
npm run build
```

### Type Mappings

| C# Type                      | TypeScript Type     |
| ---------------------------- | ------------------- |
| `string`                     | `string`            |
| `int`, `long`, `double`      | `number`            |
| `bool`                       | `boolean`           |
| `DateTime`, `DateTimeOffset` | `string`            |
| `Guid`                       | `string`            |
| `List<T>`, `T[]`             | `T[]`               |
| `Type?`                      | `type \| undefined` |

### Example Generated Types

```typescript
// AUTO-GENERATED - DO NOT EDIT
export interface CreatePromptRequest {
  title: string;
  description?: string | undefined;
  promptText: string;
  targetModels: string[];
  languages: string[];
  useCaseTags: string[];
}

export interface PromptDetailResponse {
  id: string;
  title: string;
  description?: string | undefined;
  promptText: string;
  targetModels: string[];
  languages: string[];
  useCaseTags: string[];
  upvotes: number;
  downvotes: number;
  viewCount: number;
  averageRating?: number | undefined;
  ratingCount: number;
  copyCount: number;
  authorSessionId?: string | undefined;
  createdAt: string;
  updatedAt: string;
}
```

---

## 🧪 Testing

### Run Tests

```bash
# Run all tests
npm test

# Run tests in watch mode
npm test -- --watch

# Run tests with UI
npm run test:ui

# Generate coverage report
npm run test:coverage
```

### Test Structure

#### Unit Tests

- **Location**: `src/tests/pages/`
- **Framework**: Vitest + Testing Library
- **Example**: `Home.test.tsx`, `PromptDetail.test.tsx`

#### Test Setup

```typescript
// src/tests/setup.ts
import { server } from './mocks/server';

beforeAll(() => server.listen());
afterEach(() => server.resetHandlers());
afterAll(() => server.close());
```

#### MSW Mocking

```typescript
// src/tests/mocks/handlers.ts
import { http, HttpResponse } from 'msw';

export const handlers = [
  http.get('/prompts', () => {
    return HttpResponse.json(mockPrompts);
  }),
];
```

### Writing Tests

```typescript
import { render, screen, waitFor } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import Home from '@/pages/Home';

test('displays recent prompts', async () => {
  const queryClient = new QueryClient();

  render(
    <QueryClientProvider client={queryClient}>
      <Home />
    </QueryClientProvider>
  );

  await waitFor(() => {
    expect(screen.getByText('Unit Testing Best Practices')).toBeInTheDocument();
  });
});
```

---

## 🏗️ Building & Deployment

### Development Build

```bash
npm run build:dev
```

### Production Build

```bash
npm run build
```

Output will be in `dist/` directory.

### Preview Production Build

```bash
npm run preview
```

### Deploy to Netlify

```bash
# Install Netlify CLI
npm install -g netlify-cli

# Login
netlify login

# Deploy
netlify deploy --prod --dir=dist
```

### Deploy to Vercel

```bash
# Install Vercel CLI
npm install -g vercel

# Deploy
vercel --prod
```

### Environment Variables (Production)

Set these in your hosting platform:

- `VITE_API_URL` - Your production API URL

---

## 🎨 Customization

### Theme Colors

Edit `src/index.css` to customize the color scheme:

```css
:root {
  --background: 0 0% 100%;
  --foreground: 222.2 84% 4.9%;
  --primary: 221.2 83.2% 53.3%;
  --primary-foreground: 210 40% 98%;
  /* ... */
}
```

### Adding shadcn/ui Components

```bash
# Add a new component
npx shadcn-ui@latest add [component-name]

# Example: Add dialog
npx shadcn-ui@latest add dialog
```

---

## 💻 Development

### Available Scripts

````bash
# Development
npm run dev              # Start dev server with HMR
npm run build            # Production build
npm run build:dev        # Development build
npm run preview          # Preview production build

# Testing
npm test                 # Run tests
npm test -- --watch      # Watch mode
npm run test:ui          # Test UI
npm run test:coverage    # Coverage report

# Code Quality
npm run lint             # Run ESLint
## 📄 License

MIT License - see [LICENSE](../LICENSE) file for details.

---

## 🔗 Links & Resources

### Project Links
- **Backend API**: [../backend/README.md](../backend/README.md)
- **Architecture Docs**: [STRUCTURE.md](./STRUCTURE.md)
- **Development Guide**: [DEVELOPMENT_GUIDELINES.md](./DEVELOPMENT_GUIDELINES.md)
- **GitHub Repository**: [jigiman/prompt-forge-devs](https://github.com/jigiman/prompt-forge-devs)

### Documentation
- **Architecture Instructions**: [.github/instructions/promptvault-frontend-architecture.instructions.md](../.github/instructions/promptvault-frontend-architecture.instructions.md)
- **API Documentation**: http://localhost:5118/swagger
- **Manual Testing Checklist**: [docs/guides/manual-testing-checklist.md](./docs/guides/manual-testing-checklist.md)

### Tech Stack Docs
- [React Documentation](https://react.dev/)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)
- [Vite Guide](https://vitejs.dev/guide/)
- [TanStack Query](https://tanstack.com/query/latest)
- [shadcn/ui](https://ui.shadcn.com/)
- [Tailwind CSS](https://tailwindcss.com/docs)
- [Vitest](https://vitest.dev/)

---

## 📞 Support & Community

### Getting Help
- **GitHub Issues**: [Report bugs or request features](https://github.com/jigiman/prompt-forge-devs/issues)
- **GitHub Discussions**: [Ask questions or share ideas](https://github.com/jigiman/prompt-forge-devs/discussions)

### Contribution
We welcome contributions! See [Contributing](#-contributing) section above.

---

## 🎯 Project Status

### Current Version
- **Frontend**: v2.0.0 (Feature-based architecture)
- **API Version**: v2
- **Node.js**: 18+
- **React**: 18.3
- **TypeScript**: 5.8

### Recent Milestones
- ✅ Feature-based architecture migration (Nov 1, 2025)
- ✅ v2 API integration (Nov 2025)
- ✅ Unified voting system
- ✅ Enhanced moderation
- ✅ Admin RBAC implementation
- ✅ Comprehensive testing suite

### Roadmap
See [GitHub Projects](https://github.com/jigiman/prompt-forge-devs/projects) for upcoming features.

---

## 🙏 Acknowledgments

Built with these amazing open-source projects:

- [React](https://react.dev/) - UI library
- [TypeScript](https://www.typescriptlang.org/) - Type safety
- [Vite](https://vitejs.dev/) - Build tool
- [TanStack Query](https://tanstack.com/query) - Data fetching
- [shadcn/ui](https://ui.shadcn.com/) - UI components
- [Radix UI](https://www.radix-ui.com/) - Accessible primitives
- [Tailwind CSS](https://tailwindcss.com/) - Styling
- [Lucide](https://lucide.dev/) - Icons
- [Vitest](https://vitest.dev/) - Testing

---

**Built with ❤️ for the .NET community**

*Last updated: November 6, 2025*
### Adding New Features

See [DEVELOPMENT_GUIDELINES.md](./DEVELOPMENT_GUIDELINES.md) for:
- Where to put files (Decision Guide)
- Naming conventions
- Component patterns
- Hook patterns
- API integration
- Testing guidelines

### Code Style & Standards

- ✅ Use TypeScript for all files
- ✅ Follow feature-based structure
- ✅ Use path aliases (@features, @shared, @core)
- ✅ Use Tailwind CSS for styling
- ✅ Write tests for new features
- ✅ Use ESLint rules
- ✅ Document complex logic
- ✅ Handle loading/error states
- ✅ Add accessibility attributes
- ✅ Optimize performance (memoization, code splitting)

### Common Patterns

#### Creating a Component
```typescript
// src/features/prompts/components/PromptCard.tsx
import { Card } from '@shared/ui/card';
import type { Prompt } from '@core/api/types';

interface PromptCardProps {
  prompt: Prompt;
  onVote?: (type: 'upvote' | 'downvote') => void;
}

export function PromptCard({ prompt, onVote }: PromptCardProps) {
  return (
    <Card>
      <h3>{prompt.title}</h3>
      {/* ... */}
    </Card>
  );
}
````

#### Creating a Hook

```typescript
// src/features/prompts/hooks/usePrompts.ts
import { useQuery } from '@tanstack/react-query';
import { promptsApi } from '@core/api';

export function usePrompts(filters = {}) {
  return useQuery({
    queryKey: ['prompts', filters],
    queryFn: () => promptsApi.list(filters),
    staleTime: 5 * 60 * 1000,
  });
}
```

#### Creating a Page

```typescript
// src/features/prompts/pages/Home.tsx
import { usePrompts } from '../hooks/usePrompts';
import { PromptCard } from '../components/PromptCard';

export default function HomePage() {
  const { data, isLoading } = usePrompts();

  if (isLoading) return <LoadingSpinner />;

  return (
    <div>
      {data?.map(prompt => <PromptCard key={prompt.id} prompt={prompt} />)}
    </div>
  );
}
```

---

## 🤝 Contributing

### How to Contribute

1. **Fork the repository**
2. **Create feature branch** (`git checkout -b feature/AmazingFeature`)
3. **Follow development guidelines** (see [DEVELOPMENT_GUIDELINES.md](./DEVELOPMENT_GUIDELINES.md))
4. **Write tests** for new features
5. **Ensure all tests pass** (`npm test`)
6. **Build successfully** (`npm run build`)
7. **Commit changes** (`git commit -m 'feat: add AmazingFeature'`)
8. **Push to branch** (`git push origin feature/AmazingFeature`)
9. **Open Pull Request**

### Code Review Checklist

Before submitting PR, verify:

- [ ] Code follows feature-based structure
- [ ] Uses path aliases (@features, @shared, @core)
- [ ] No files in old structure (src/components/, src/pages/)
- [ ] TypeScript types are defined
- [ ] Tests are written and passing
- [ ] ESLint passes with no errors
- [ ] Build succeeds without warnings
- [ ] No console.log statements
- [ ] Loading and error states handled
- [ ] Accessibility attributes added
- [ ] Mobile responsive
- [ ] Documentation updated if needed

### Commit Message Format

```
<type>(<scope>): <subject>

<body>

<footer>
```

**Types:**

- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation
- `style`: Formatting
- `refactor`: Code restructuring
- `test`: Adding tests
- `chore`: Maintenance

**Examples:**

```bash
feat(prompts): add copy button with counter
fix(auth): resolve token refresh race condition
docs(readme): update installation instructions
```

---

## 📄 License

MIT License - see [LICENSE](../LICENSE) file for details.

---

## 🔗 Links

- **Backend API**: [../backend/README.md](../backend/README.md)
- **Live Demo**: https://your-demo-url.netlify.app
- **GitHub**: https://github.com/jigiman/prompt-forge-devs

---

## 📞 Support

- **GitHub Issues**: https://github.com/jigiman/prompt-forge-devs/issues
- **Discussions**: https://github.com/jigiman/prompt-forge-devs/discussions

---

**Built with ❤️ for the .NET community**

- Edit files directly within the Codespace and commit and push your changes once you're done.

## What technologies are used for this project?

This project is built with:

- Vite
- TypeScript
- React
- shadcn-ui
- Tailwind CSS

## How can I deploy this project?

Simply open [Lovable](https://lovable.dev/projects/4a9b533b-d27e-41cd-8d6e-37a1bb8bf32e) and click on Share -> Publish.

## Can I connect a custom domain to my Lovable project?

Yes, you can!

To connect a domain, navigate to Project > Settings > Domains and click Connect Domain.

Read more here: [Setting up a custom domain](https://docs.lovable.dev/features/custom-domain#custom-domain)
