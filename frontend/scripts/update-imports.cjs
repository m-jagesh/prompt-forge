#!/usr/bin/env node

/**
 * Script to update import paths after reorganization
 * This script updates all TypeScript/TSX files with new import paths
 */

const fs = require('fs');
const path = require('path');

// Import path mappings (old -> new)
const importMappings = [
  // UI Components
  { from: /@\/components\/ui\//g, to: '@shared/ui/' },
  
  // Shared Components
  { from: /@\/components\/Header/g, to: '@shared/components/Header' },
  { from: /@\/components\/Footer/g, to: '@shared/components/Footer' },
  { from: /@\/components\/ErrorBoundary/g, to: '@shared/components/ErrorBoundary' },
  { from: /@\/components\/ThemeToggle/g, to: '@shared/components/ThemeToggle' },
  { from: /@\/components\/AdminModeIndicator/g, to: '@shared/components/AdminModeIndicator' },
  { from: /@\/pages\/NotFound/g, to: '@shared/components/NotFound' },
  
  // Auth
  { from: /@\/components\/auth\/LoginForm/g, to: '@features/auth/components/LoginForm' },
  { from: /@\/components\/auth\/RegisterForm/g, to: '@features/auth/components/RegisterForm' },
  { from: /@\/components\/auth\/UserMenu/g, to: '@features/auth/components/UserMenu' },
  { from: /@\/components\/auth\/ProtectedRoute/g, to: '@features/auth/guards/ProtectedRoute' },
  { from: /@\/components\/auth\/AdminGuard/g, to: '@features/auth/guards/AdminGuard' },
  { from: /@\/pages\/auth\/LoginPage/g, to: '@features/auth/pages/LoginPage' },
  { from: /@\/pages\/RegisterPage/g, to: '@features/auth/pages/RegisterPage' },
  { from: /@\/pages\/VerifyEmailPage/g, to: '@features/auth/pages/VerifyEmailPage' },
  { from: /@\/pages\/VerifyEmailSentPage/g, to: '@features/auth/pages/VerifyEmailSentPage' },
  { from: /@\/pages\/ResendVerificationPage/g, to: '@features/auth/pages/ResendVerificationPage' },
  { from: /@\/pages\/PasswordResetRequestPage/g, to: '@features/auth/pages/PasswordResetRequestPage' },
  { from: /@\/pages\/PasswordResetConfirmPage/g, to: '@features/auth/pages/PasswordResetConfirmPage' },
  { from: /@\/hooks\/useTokenRefresh/g, to: '@features/auth/hooks/useTokenRefresh' },
  
  // Prompts
  { from: /@\/components\/PromptCard/g, to: '@features/prompts/components/PromptCard' },
  { from: /@\/components\/PromptListItem/g, to: '@features/prompts/components/PromptListItem' },
  { from: /@\/components\/PromptListSkeleton/g, to: '@features/prompts/components/PromptListSkeleton' },
  { from: /@\/components\/VoteButtons/g, to: '@features/prompts/components/VoteButtons' },
  { from: /@\/components\/RatingInput/g, to: '@features/prompts/components/RatingInput' },
  { from: /@\/components\/RatingDisplay/g, to: '@features/prompts/components/RatingDisplay' },
  { from: /@\/components\/CopyButton/g, to: '@features/prompts/components/CopyButton' },
  { from: /@\/components\/CopyFallbackModal/g, to: '@features/prompts/components/CopyFallbackModal' },
  { from: /@\/components\/VersionHistory/g, to: '@features/prompts/components/VersionHistory' },
  { from: /@\/components\/VersionDetailModal/g, to: '@features/prompts/components/VersionDetailModal' },
  { from: /@\/components\/RestoreVersionDialog/g, to: '@features/prompts/components/RestoreVersionDialog' },
  { from: /@\/components\/prompts\/DeletePromptDialog/g, to: '@features/prompts/components/DeletePromptDialog' },
  { from: /@\/pages\/Home/g, to: '@features/prompts/pages/Home' },
  { from: /@\/pages\/PromptDetail/g, to: '@features/prompts/pages/PromptDetail' },
  { from: /@\/pages\/PromptNotFound/g, to: '@features/prompts/pages/PromptNotFound' },
  { from: /@\/pages\/SubmitPrompt/g, to: '@features/prompts/pages/SubmitPrompt' },
  { from: /@\/pages\/EditPrompt/g, to: '@features/prompts/pages/EditPrompt' },
  { from: /@\/pages\/SearchResults/g, to: '@features/prompts/pages/SearchResults' },
  { from: /@\/hooks\/usePromptCopy/g, to: '@features/prompts/hooks/usePromptCopy' },
  { from: /@\/hooks\/usePromptVersions/g, to: '@features/prompts/hooks/usePromptVersions' },
  { from: /@\/hooks\/useRatings/g, to: '@features/prompts/hooks/useRatings' },
  { from: /@\/hooks\/useContentCreationAllowed/g, to: '@features/prompts/hooks/useContentCreationAllowed' },
  { from: /@\/hooks\/useUnsavedChangesWarning/g, to: '@features/prompts/hooks/useUnsavedChangesWarning' },
  
  // Comments
  { from: /@\/components\/CommentThread/g, to: '@features/comments/components/CommentThread' },
  { from: /@\/components\/CommentSort/g, to: '@features/comments/components/CommentSort' },
  { from: /@\/hooks\/useCommentVote/g, to: '@features/comments/hooks/useCommentVote' },
  
  // Admin
  { from: /@\/components\/admin\/AdminLayout/g, to: '@features/admin/components/AdminLayout' },
  { from: /@\/components\/admin\/AdminSidebar/g, to: '@features/admin/components/AdminSidebar' },
  { from: /@\/components\/admin\/ModerationAnalytics/g, to: '@features/admin/components/ModerationAnalytics' },
  { from: /@\/components\/admin\/ModerationQueueCard/g, to: '@features/admin/components/ModerationQueueCard' },
  { from: /@\/components\/admin\/RecentModerationActions/g, to: '@features/admin/components/RecentModerationActions' },
  { from: /@\/components\/admin\/SystemHealthMetrics/g, to: '@features/admin/components/SystemHealthMetrics' },
  { from: /@\/components\/admin\/UserRoleManager/g, to: '@features/admin/components/UserRoleManager' },
  { from: /@\/pages\/admin\/AdminDashboard/g, to: '@features/admin/pages/AdminDashboard' },
  { from: /@\/pages\/admin\/ModerationAnalyticsPage/g, to: '@features/admin/pages/ModerationAnalyticsPage' },
  { from: /@\/pages\/admin\/ModerationQueue/g, to: '@features/admin/pages/ModerationQueue' },
  { from: /@\/pages\/admin\/UserManagement/g, to: '@features/admin/pages/UserManagement' },
  { from: /@\/pages\/AdminAuditEventsPage/g, to: '@features/admin/pages/AdminAuditEventsPage' },
  { from: /@\/pages\/AdminProfilePage/g, to: '@features/admin/pages/AdminProfilePage' },
  
  // Search & Filters
  { from: /@\/components\/SearchBar/g, to: '@features/search/components/SearchBar' },
  { from: /@\/components\/SortDropdown/g, to: '@features/search/components/SortDropdown' },
  { from: /@\/components\/SortTabs/g, to: '@features/search/components/SortTabs' },
  { from: /@\/components\/filters\/FilterBadge/g, to: '@features/search/components/FilterBadge' },
  { from: /@\/components\/filters\/FilterButton/g, to: '@features/search/components/FilterButton' },
  { from: /@\/components\/filters\/FilterCategory/g, to: '@features/search/components/FilterCategory' },
  { from: /@\/components\/filters\/FilterPanel/g, to: '@features/search/components/FilterPanel' },
  { from: /@\/components\/filters\/MobileFilterSheet/g, to: '@features/search/components/MobileFilterSheet' },
  { from: /@\/hooks\/useSearchFilters/g, to: '@features/search/hooks/useSearchFilters' },
  { from: /@\/hooks\/useSortState/g, to: '@features/search/hooks/useSortState' },
  { from: /@\/hooks\/useFilterOptions/g, to: '@features/search/hooks/useFilterOptions' },
  
  // Profile
  { from: /@\/pages\/UserProfilePage/g, to: '@features/profile/pages/UserProfilePage' },
  { from: /@\/pages\/RegularUserProfilePage/g, to: '@features/profile/pages/RegularUserProfilePage' },
  
  // Bookmarks
  { from: /@\/components\/BookmarkButton/g, to: '@features/bookmarks/components/BookmarkButton' },
  { from: /@\/pages\/BookmarksPage/g, to: '@features/bookmarks/pages/BookmarksPage' },
  { from: /@\/hooks\/useBookmarks/g, to: '@features/bookmarks/hooks/useBookmarks' },
  
  // Ownership
  { from: /@\/components\/ownership\/ClaimPromptButton/g, to: '@features/ownership/components/ClaimPromptButton' },
  { from: /@\/components\/ownership\/OwnershipBadge/g, to: '@features/ownership/components/OwnershipBadge' },
  { from: /@\/components\/ClaimNotification/g, to: '@features/ownership/components/ClaimNotification' },
  { from: /@\/hooks\/usePromptOwnership/g, to: '@features/ownership/hooks/usePromptOwnership' },
  
  // Moderation
  { from: /@\/components\/moderation\/FlagButton/g, to: '@features/moderation/components/FlagButton' },
  { from: /@\/components\/moderation\/FlagDialog/g, to: '@features/moderation/components/FlagDialog' },
  { from: /@\/components\/moderation\/HiddenContentBadge/g, to: '@features/moderation/components/HiddenContentBadge' },
  { from: /@\/components\/moderation/g, to: '@features/moderation/components' },
  
  // Metrics
  { from: /@\/components\/metrics\/MetricsDashboard/g, to: '@features/metrics/components/MetricsDashboard' },
  
  // Core
  { from: /@\/services\/api\//g, to: '@core/api/' },
  { from: /@\/contexts\//g, to: '@core/contexts/' },
  { from: /@\/config\//g, to: '@core/config/' },
  
  // Shared Hooks
  { from: /@\/hooks\/use-mobile/g, to: '@shared/hooks/use-mobile' },
  { from: /@\/hooks\/use-toast/g, to: '@shared/hooks/use-toast' },
  { from: /@\/hooks\/useStorage/g, to: '@shared/hooks/useStorage' },
  { from: /@\/hooks\/useApiError/g, to: '@shared/hooks/useApiError' },
  
  // Lib/Utils
  { from: /@\/lib\//g, to: '@shared/lib/' },
];

function updateFileImports(filePath) {
  try {
    let content = fs.readFileSync(filePath, 'utf8');
    let updated = false;
    
    for (const mapping of importMappings) {
      if (mapping.from.test(content)) {
        content = content.replace(mapping.from, mapping.to);
        updated = true;
      }
    }
    
    if (updated) {
      fs.writeFileSync(filePath, content, 'utf8');
      console.log(`✅ Updated: ${filePath}`);
      return true;
    }
    return false;
  } catch (error) {
    console.error(`❌ Error processing ${filePath}:`, error.message);
    return false;
  }
}

function walkDirectory(dir, fileCallback) {
  const files = fs.readdirSync(dir);
  
  for (const file of files) {
    const filePath = path.join(dir, file);
    const stat = fs.statSync(filePath);
    
    if (stat.isDirectory()) {
      // Skip node_modules, dist, build directories
      if (!['node_modules', 'dist', 'build', '.git'].includes(file)) {
        walkDirectory(filePath, fileCallback);
      }
    } else if (stat.isFile()) {
      // Process TypeScript and TSX files
      if (file.endsWith('.ts') || file.endsWith('.tsx')) {
        fileCallback(filePath);
      }
    }
  }
}

function main() {
  const srcDir = path.join(__dirname, '..', 'src');
  
  console.log('🚀 Starting import path updates...\n');
  
  let updatedCount = 0;
  let totalCount = 0;
  
  walkDirectory(srcDir, (filePath) => {
    totalCount++;
    if (updateFileImports(filePath)) {
      updatedCount++;
    }
  });
  
  console.log(`\n✨ Complete! Updated ${updatedCount} out of ${totalCount} files.`);
}

main();
