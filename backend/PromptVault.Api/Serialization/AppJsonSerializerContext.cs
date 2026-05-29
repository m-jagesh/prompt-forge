using System.Text.Json;
using System.Text.Json.Serialization;
using PromptVault.Application.DTOs;
using PromptVault.Contracts.Account.Responses;
using PromptVault.Contracts.ActivityFeed.Responses;
using PromptVault.Contracts.Admin.Responses;
using PromptVault.Contracts.Audit.Responses;
using PromptVault.Contracts.Auth.Requests;
using PromptVault.Contracts.Auth.Responses;
using PromptVault.Contracts.Bookmarks.Responses;
using PromptVault.Contracts.Comments.Requests;
using PromptVault.Contracts.Comments.Responses;
using PromptVault.Contracts.Common.Responses;
using PromptVault.Contracts.Insights.Responses;
using PromptVault.Contracts.JourneyTracking;
using PromptVault.Contracts.JourneyTracking.Responses;
using PromptVault.Contracts.Moderation.Responses;
using PromptVault.Contracts.Notifications;
using PromptVault.Contracts.Ownership.Responses;
using PromptVault.Contracts.Prompts.Requests;
using PromptVault.Contracts.Prompts.Responses;
using PromptVault.Contracts.Ratings.Responses;
using PromptVault.Contracts.Users.Responses;
using PromptVault.Contracts.Versioning.Responses;

namespace PromptVault.Api.Serialization;

/// <summary>
/// JSON serialization context for source generation.
/// Enables AOT (Ahead-of-Time) compilation and eliminates runtime reflection.
/// PERF-008: Improves serialization performance by 10-20% and reduces memory allocation.
/// </summary>
/// <remarks>
/// Source generators compile serialization logic at build time instead of using reflection at runtime.
/// This provides:
/// - 10-20% faster serialization
/// - 10-15% less memory allocation
/// - Trimming-friendly (smaller app size)
/// - Better performance predictability
/// 
/// Add new request/response types here as they are created.
/// </remarks>
// =============================================================================
// APPLICATION DTOs (from PromptVault.Application.DTOs)
// =============================================================================
[JsonSerializable(typeof(PlatformAnalyticsDto))]
[JsonSerializable(typeof(DashboardStatsDto))]
[JsonSerializable(typeof(Application.DTOs.UserStatsDto), TypeInfoPropertyName = "ApplicationUserStatsDto")]
[JsonSerializable(typeof(ContentStatsDto))]
[JsonSerializable(typeof(ContentTypeStatsDto))]
[JsonSerializable(typeof(PeriodCountsDto))]
[JsonSerializable(typeof(ModerationStatsDto))]
[JsonSerializable(typeof(FlagStatsDto))]
[JsonSerializable(typeof(HiddenContentStatsDto))]
[JsonSerializable(typeof(RecentModerationActionDto))]
[JsonSerializable(typeof(ActivityStatsDto))]
[JsonSerializable(typeof(RecentUserDto))]
[JsonSerializable(typeof(RecentPromptDto))]
[JsonSerializable(typeof(AnalyticsPeriodDto))]
[JsonSerializable(typeof(GrowthAnalyticsDto))]
[JsonSerializable(typeof(TimeSeriesDataPoint))]
[JsonSerializable(typeof(EngagementAnalyticsDto))]
[JsonSerializable(typeof(DailyActiveUsersDataPoint))]
[JsonSerializable(typeof(ViewsTrendDataPoint))]
[JsonSerializable(typeof(QualityAnalyticsDto))]
[JsonSerializable(typeof(TopPromptDto))]
[JsonSerializable(typeof(UserActivityAnalyticsDto))]
[JsonSerializable(typeof(TopContributorDto))]
[JsonSerializable(typeof(ContributorStatsDto))]
[JsonSerializable(typeof(UserRetentionDto))]
[JsonSerializable(typeof(PaginatedUsersDto), TypeInfoPropertyName = "ApplicationPaginatedUsersDto")]
[JsonSerializable(typeof(PaginationDto))]
[JsonSerializable(typeof(UserDetailsDto))]
[JsonSerializable(typeof(Application.DTOs.UserSummaryDto), TypeInfoPropertyName = "ApplicationUserSummaryDto")]
[JsonSerializable(typeof(UserDetailedStatsDto))]
[JsonSerializable(typeof(SuspensionResultDto))]
[JsonSerializable(typeof(UnsuspensionResultDto))]
[JsonSerializable(typeof(PaginatedUserActivityDto))]
[JsonSerializable(typeof(UserActivitySummaryDto))]
[JsonSerializable(typeof(UserActivityItemDto))]
[JsonSerializable(typeof(UnifiedModerationFeedDto))]
[JsonSerializable(typeof(ModerationFeedItemDto))]
[JsonSerializable(typeof(ModerationFeedSummaryDto))]
[JsonSerializable(typeof(BulkModerationResultDto))]
[JsonSerializable(typeof(BulkModerationErrorDto))]

// =============================================================================
// AUTH
// =============================================================================
// Auth Request Types
[JsonSerializable(typeof(LoginRequest))]
[JsonSerializable(typeof(RegisterRequest))]
[JsonSerializable(typeof(RefreshTokenRequest))]
[JsonSerializable(typeof(RequestPasswordResetRequest))]
[JsonSerializable(typeof(ConfirmPasswordResetRequest))]
[JsonSerializable(typeof(VerifyEmailRequest))]
[JsonSerializable(typeof(ResendVerificationRequest))]
// Auth Response Types
[JsonSerializable(typeof(LoginResponse))]
[JsonSerializable(typeof(RegisterResponse))]

// =============================================================================
// PROMPTS
// =============================================================================
// Prompt Request Types
[JsonSerializable(typeof(CreatePromptRequest))]
[JsonSerializable(typeof(UpdatePromptRequest))]
// Prompt Response Types
[JsonSerializable(typeof(PromptDetailResponse))]
[JsonSerializable(typeof(PromptListResponse))]
[JsonSerializable(typeof(PromptListItemResponse))]
[JsonSerializable(typeof(Contracts.Prompts.Responses.PromptVersionResponse), TypeInfoPropertyName = "PromptsPromptVersionResponse")]

// =============================================================================
// COMMENTS
// =============================================================================
// Comment Request Types
[JsonSerializable(typeof(CreateCommentRequest))]
[JsonSerializable(typeof(EditCommentRequest))]
[JsonSerializable(typeof(ReactToCommentRequest))]
[JsonSerializable(typeof(HideCommentRequest))]
// Comment Response Types
[JsonSerializable(typeof(CommentResponse))]
[JsonSerializable(typeof(ReactionCounts))]

// =============================================================================
// USERS
// =============================================================================
[JsonSerializable(typeof(Contracts.Users.Responses.LeaderboardResponse), TypeInfoPropertyName = "UsersLeaderboardResponse")]
[JsonSerializable(typeof(LeaderboardEntryResponse))]
[JsonSerializable(typeof(PublicProfileResponse))]
[JsonSerializable(typeof(UserSettingsResponse))]
[JsonSerializable(typeof(UserListResponse))]
[JsonSerializable(typeof(ReputationTiersResponse))]
[JsonSerializable(typeof(ReputationTierInfoResponse))]
[JsonSerializable(typeof(Contracts.Users.Responses.UserStatsDto), TypeInfoPropertyName = "ContractsUserStatsDto")]
[JsonSerializable(typeof(Contracts.Users.Responses.UserSummaryDto), TypeInfoPropertyName = "ContractsUserSummaryDto")]

// =============================================================================
// RATINGS & VOTING
// =============================================================================
[JsonSerializable(typeof(RatingResponse))]

// =============================================================================
// COMMON
// =============================================================================
[JsonSerializable(typeof(ProfileStatsResponse))]
[JsonSerializable(typeof(ProfileRecentCommentsResponse))]
[JsonSerializable(typeof(ProfileRecentCommentItem))]
[JsonSerializable(typeof(PaginationMetaResponse))]
[JsonSerializable(typeof(MessageResponse))]
[JsonSerializable(typeof(MessageWithCountResponse))]

// =============================================================================
// BOOKMARKS
// =============================================================================
[JsonSerializable(typeof(BookmarkResponse))]

// =============================================================================
// VERSIONING
// =============================================================================
[JsonSerializable(typeof(Contracts.Versioning.Responses.PromptVersionResponse), TypeInfoPropertyName = "VersioningPromptVersionResponse")]
[JsonSerializable(typeof(Contracts.Versioning.Responses.PromptVersionDetailResponse))]
[JsonSerializable(typeof(VersionHistoryResponse))]
[JsonSerializable(typeof(RestoreVersionResponse))]
[JsonSerializable(typeof(CopyResponse))]

// =============================================================================
// ACTIVITY FEED
// =============================================================================
[JsonSerializable(typeof(ActivityFeedResponse))]
[JsonSerializable(typeof(ActivityFeedItemResponse))]

// =============================================================================
// ACCOUNT
// =============================================================================
[JsonSerializable(typeof(AccountDeletionStatusResponse))]

// =============================================================================
// ADMIN
// =============================================================================
[JsonSerializable(typeof(AdminDashboardStatsResponse))]
[JsonSerializable(typeof(AdminPromptQueueItemResponse))]
[JsonSerializable(typeof(RoleAssignmentResponse))]
[JsonSerializable(typeof(RoleRemovalResponse))]
[JsonSerializable(typeof(UserRoleResponse))]
[JsonSerializable(typeof(SiteSettingResponse))]
[JsonSerializable(typeof(SiteSettingsResponse))]
[JsonSerializable(typeof(FeatureFlagResponse))]
[JsonSerializable(typeof(FeatureFlagsResponse))]
[JsonSerializable(typeof(Contracts.Admin.ModeratorDashboardStatsResponse))]
[JsonSerializable(typeof(Contracts.Admin.TopPerformerResponse))]
[JsonSerializable(typeof(Contracts.Admin.ModeratorListResponse))]
[JsonSerializable(typeof(Contracts.Admin.ModeratorListItemResponse))]
[JsonSerializable(typeof(ModerationActionResponse))]
[JsonSerializable(typeof(BulkPromptOperationResponse))]
[JsonSerializable(typeof(BulkOperationError))]
[JsonSerializable(typeof(IpBlockResponse))]
[JsonSerializable(typeof(IpBlocksResponse))]
[JsonSerializable(typeof(SecurityAlertResponse))]
[JsonSerializable(typeof(SecurityAlertsResponse))]
[JsonSerializable(typeof(FailedLoginStatsResponse))]
[JsonSerializable(typeof(FailedLoginByIpResponse))]
[JsonSerializable(typeof(FailedLoginByUserResponse))]

// =============================================================================
// MODERATION
// =============================================================================
[JsonSerializable(typeof(FlagResponse))]
[JsonSerializable(typeof(Contracts.Moderation.Responses.ModerationQueueResponse))]
[JsonSerializable(typeof(Contracts.Moderation.Responses.ModerationQueueItemResponse))]
[JsonSerializable(typeof(Contracts.Moderation.Responses.ModerationAnalyticsResponse))]
[JsonSerializable(typeof(DailyFlagCount))]
[JsonSerializable(typeof(FlagReasonCount))]
[JsonSerializable(typeof(ModeratorActivity))]

// =============================================================================
// INSIGHTS
// =============================================================================
[JsonSerializable(typeof(EngagementScoreResponse))]
[JsonSerializable(typeof(EngagementDistributionResponse))]
[JsonSerializable(typeof(CohortResponse))]
[JsonSerializable(typeof(RetentionMatrixResponse))]
[JsonSerializable(typeof(CohortRetentionRow))]
[JsonSerializable(typeof(CohortComparisonResponse))]
[JsonSerializable(typeof(RetentionDifference))]
[JsonSerializable(typeof(PowerUserResponse))]
[JsonSerializable(typeof(PowerUserDistributionResponse))]
[JsonSerializable(typeof(Contracts.Insights.Responses.LeaderboardResponse), TypeInfoPropertyName = "InsightsLeaderboardResponse")]
[JsonSerializable(typeof(LeaderboardEntry))]

// =============================================================================
// JOURNEY TRACKING
// =============================================================================
[JsonSerializable(typeof(JourneyEventResponse))]
[JsonSerializable(typeof(FunnelAnalysisResponse))]
[JsonSerializable(typeof(FunnelDefinition))]
[JsonSerializable(typeof(FunnelStep))]
[JsonSerializable(typeof(FunnelStepResult))]
[JsonSerializable(typeof(PathAnalysisResponse))]
[JsonSerializable(typeof(SessionMetricsResponse))]
[JsonSerializable(typeof(SankeyDiagramResponse))]
[JsonSerializable(typeof(SankeyNode))]
[JsonSerializable(typeof(SankeyLink))]
[JsonSerializable(typeof(CleanupStatusResponse))]
[JsonSerializable(typeof(CleanupResultResponse))]
[JsonSerializable(typeof(TrackEventRequest))]

// =============================================================================
// OWNERSHIP
// =============================================================================
[JsonSerializable(typeof(ClaimOwnershipResponse))]
[JsonSerializable(typeof(ClaimSessionResponse))]

// =============================================================================
// AUDIT
// =============================================================================
[JsonSerializable(typeof(AuditEventResponse))]
[JsonSerializable(typeof(AuditEventsListResponse))]

// =============================================================================
// FOLLOW
// =============================================================================
[JsonSerializable(typeof(FollowStatusResponse))]

// =============================================================================
// NOTIFICATIONS
// =============================================================================
[JsonSerializable(typeof(NotificationPreferencesResponse))]
[JsonSerializable(typeof(NotificationPreferencesDto))]
[JsonSerializable(typeof(EmailHistoryResponse))]
[JsonSerializable(typeof(EmailQueueStatusResponse))]
[JsonSerializable(typeof(EmailStatsResponse))]

// =============================================================================
// ADDITIONAL NESTED TYPES
// =============================================================================
[JsonSerializable(typeof(ActivityUserDto))]
[JsonSerializable(typeof(BadgeSummaryDto))]
[JsonSerializable(typeof(CommentSummaryDto))]
[JsonSerializable(typeof(ProfileRecentCommentItem), TypeInfoPropertyName = "ProfileRecentCommentItemDup")]
[JsonSerializable(typeof(DisplaySettingsDto))]
[JsonSerializable(typeof(PaginationMeta))]
[JsonSerializable(typeof(PrivacySettingsDto))]
[JsonSerializable(typeof(PromptStatsResponse))]
[JsonSerializable(typeof(PromptSummaryDto))]
[JsonSerializable(typeof(UserInfo))]

// =============================================================================
// COLLECTION TYPES
// =============================================================================
[JsonSerializable(typeof(List<PromptListItemResponse>))]
[JsonSerializable(typeof(List<CommentResponse>))]
[JsonSerializable(typeof(List<BookmarkResponse>))]
[JsonSerializable(typeof(List<ProfileRecentCommentItem>))]
[JsonSerializable(typeof(List<Contracts.Versioning.Responses.PromptVersionResponse>))]
[JsonSerializable(typeof(List<ActivityFeedResponse>))]
[JsonSerializable(typeof(List<AdminPromptQueueItemResponse>))]
[JsonSerializable(typeof(List<EngagementScoreResponse>))]
[JsonSerializable(typeof(List<CohortResponse>))]
[JsonSerializable(typeof(List<PowerUserResponse>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(Dictionary<string, int>))]
[JsonSerializable(typeof(Dictionary<int, int>))]
// Explicit List types with disambiguated names to avoid SYSLIB1031
[JsonSerializable(typeof(List<Application.DTOs.UserSummaryDto>), TypeInfoPropertyName = "ListApplicationUserSummaryDto")]
[JsonSerializable(typeof(List<Contracts.Users.Responses.UserSummaryDto>), TypeInfoPropertyName = "ListContractsUserSummaryDto")]
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    WriteIndented = false,  // Production mode - no pretty-print
    PropertyNameCaseInsensitive = true,  // Flexible deserialization
    GenerationMode = JsonSourceGenerationMode.Metadata | JsonSourceGenerationMode.Serialization,
    UseStringEnumConverter = true  // Serialize enums as strings
)]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{
}
