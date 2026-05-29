using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PromptVault.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActivityFeed",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    ActivityType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    TargetType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    TargetId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    Content = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityFeed", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ai_models_config",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_models_config", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationUser",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    AvatarUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Bio = table.Column<string>(type: "TEXT", nullable: true),
                    IsPublic = table.Column<bool>(type: "INTEGER", nullable: false),
                    ReputationScore = table.Column<int>(type: "INTEGER", nullable: false),
                    FollowerCount = table.Column<int>(type: "INTEGER", nullable: false),
                    FollowingCount = table.Column<int>(type: "INTEGER", nullable: false),
                    LastActiveAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ClaimedLegacySessionId = table.Column<Guid>(type: "TEXT", nullable: true),
                    EmailVerifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastLoginAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsSuspended = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SuspensionCount = table.Column<int>(type: "INTEGER", nullable: false),
                    EmailBounceCount = table.Column<int>(type: "INTEGER", nullable: false),
                    EmailDisabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LastEmailSentAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastFeedReadAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletionReason = table.Column<string>(type: "TEXT", nullable: true),
                    UserName = table.Column<string>(type: "TEXT", nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationUser", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BadgeAwarded",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    BadgeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AwardedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BadgeAwarded", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Badges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    IconName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Criteria = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Points = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    DisplayOrder = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Badges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bookmarks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PromptId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookmarks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PromptId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CommentText = table.Column<string>(type: "TEXT", maxLength: 5000, nullable: false),
                    AuthorUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    AuthorName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    AuthorEmail = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    IsHidden = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ModerationReason = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    ModeratedByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    ModeratedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LikeCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    HelpfulCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    InsightfulCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    FunnyCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    CelebrateCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    Mentions = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmailConfiguration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    SmtpHost = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    SmtpPort = table.Column<int>(type: "INTEGER", nullable: false),
                    SmtpUsername = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    SmtpPasswordEncrypted = table.Column<string>(type: "TEXT", nullable: false),
                    FromAddress = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    FromName = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    EnableSsl = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    EnableTls = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailConfiguration", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmailHistory",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    RecipientUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    RecipientEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    Subject = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    TemplateName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ErrorMessage = table.Column<string>(type: "TEXT", nullable: true),
                    SmtpResponseCode = table.Column<int>(type: "INTEGER", nullable: true),
                    RelatedEntityType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    RelatedEntityId = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    SentAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DeliveredAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    BouncedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmailQueue",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    RecipientUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    RecipientEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    Subject = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    BodyHtml = table.Column<string>(type: "TEXT", nullable: false),
                    BodyText = table.Column<string>(type: "TEXT", nullable: true),
                    TemplateName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    TemplateData = table.Column<string>(type: "TEXT", nullable: true),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ScheduledFor = table.Column<DateTime>(type: "TEXT", nullable: true),
                    RetryCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    LastErrorMessage = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ProcessedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailQueue", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ModerationFlags",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TargetType = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TargetId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ReportedByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Details = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ReviewedByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ResolutionNotes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Version = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModerationFlags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "power_users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    user_id = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    tier = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    contribution_score = table.Column<int>(type: "INTEGER", nullable: false),
                    prompts_created = table.Column<int>(type: "INTEGER", nullable: false),
                    votes_received = table.Column<int>(type: "INTEGER", nullable: false),
                    comments_made = table.Column<int>(type: "INTEGER", nullable: false),
                    badges = table.Column<string>(type: "text", nullable: true),
                    achievements = table.Column<string>(type: "text", nullable: true),
                    recognized_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_power_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "programming_languages_config",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_programming_languages_config", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "prompt_types_config",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IconEmoji = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prompt_types_config", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "prompt_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    prompt_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    version_number = table.Column<int>(type: "INTEGER", nullable: false),
                    title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    prompt_text = table.Column<string>(type: "TEXT", maxLength: 50000, nullable: false),
                    description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    target_models = table.Column<string>(type: "jsonb", nullable: false),
                    languages = table.Column<string>(type: "jsonb", nullable: false),
                    prompt_type = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    use_case_tags = table.Column<string>(type: "jsonb", nullable: false),
                    content_format = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "PlainText"),
                    changed_by_session_id = table.Column<Guid>(type: "TEXT", nullable: true),
                    IsMajorChange = table.Column<bool>(type: "INTEGER", nullable: false),
                    ChangeDescription = table.Column<string>(type: "TEXT", nullable: true),
                    archived_at = table.Column<DateTime>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prompt_versions", x => x.id);
                    table.CheckConstraint("ck_prompt_version_number_positive", "version_number > 0");
                });

            migrationBuilder.CreateTable(
                name: "prompt_views",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    prompt_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    session_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", nullable: true),
                    viewed_at = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ip_address = table.Column<string>(type: "TEXT", maxLength: 45, nullable: true),
                    user_agent = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prompt_views", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Prompts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    PromptText = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    PromptType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    TargetModels = table.Column<string>(type: "TEXT", nullable: true),
                    Languages = table.Column<string>(type: "TEXT", nullable: true),
                    UseCaseTags = table.Column<string>(type: "TEXT", nullable: false),
                    OwnerUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    OwnerName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    ContentFormat = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "PlainText"),
                    OwnerEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    IsHidden = table.Column<bool>(type: "INTEGER", nullable: false),
                    ModerationReason = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    ModeratedByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    ModeratedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ViewCount = table.Column<int>(type: "INTEGER", nullable: false),
                    CopyCount = table.Column<int>(type: "INTEGER", nullable: false),
                    CommentCount = table.Column<int>(type: "INTEGER", nullable: false),
                    AverageRating = table.Column<decimal>(type: "TEXT", precision: 4, scale: 2, nullable: true),
                    RatingCount = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prompts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ratings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PromptId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RatingValue = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    user_id = table.Column<string>(type: "TEXT", nullable: false),
                    token_hash = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    expires_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    revoked_at = table.Column<DateTime>(type: "TEXT", nullable: true),
                    revoked_reason = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    replaced_by_token_hash = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ReplacedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ReplacesTokenHash = table.Column<string>(type: "TEXT", nullable: true),
                    created_by_ip = table.Column<string>(type: "TEXT", maxLength: 45, nullable: true),
                    revoked_by_ip = table.Column<string>(type: "TEXT", maxLength: 45, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_refresh_tokens", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_cohorts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    cohort_identifier = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    cohort_start_date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    total_users = table.Column<int>(type: "INTEGER", nullable: false),
                    retention_day_1 = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    retention_week_1 = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    retention_month_1 = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    retention_month_3 = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    retention_month_6 = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_cohorts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_engagement_scores",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    user_id = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    engagement_score = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    activity_level = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    prompts_count = table.Column<int>(type: "INTEGER", nullable: false),
                    comments_count = table.Column<int>(type: "INTEGER", nullable: false),
                    votes_given_count = table.Column<int>(type: "INTEGER", nullable: false),
                    bookmarks_count = table.Column<int>(type: "INTEGER", nullable: false),
                    days_active = table.Column<int>(type: "INTEGER", nullable: false),
                    current_streak = table.Column<int>(type: "INTEGER", nullable: false),
                    last_activity_date = table.Column<DateTime>(type: "TEXT", nullable: true),
                    calculated_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_engagement_scores", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "UserFollows",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FollowerId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    FollowingId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFollows", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    Auth0SubjectId = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Bio = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsPublic = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    ReputationScore = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    LastActiveAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastFeedReadAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    EmailBounceCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    EmailDisabled = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    LastEmailSentAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Roles = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false, defaultValue: "User"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletionReason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    FollowerCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    FollowingCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    AvatarUrl = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                    IsSuspended = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    SuspensionCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    EmailVerifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    ShowEmail = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    ShowActivity = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    ShowStats = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    AllowFollowers = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    EmailOnCommentReply = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    EmailOnMention = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    EmailOnNewFollower = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    EmailOnPromptUpdate = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    InAppNotifications = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    Theme = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "system"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserSuspensions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    SuspendedByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    SuspendedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UnsuspendedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UnsuspendedByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSuspensions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "audit_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    event_type = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    entity_type = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    entity_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    user_id = table.Column<string>(type: "TEXT", nullable: true),
                    session_id = table.Column<Guid>(type: "TEXT", nullable: true),
                    Changes = table.Column<string>(type: "TEXT", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: true),
                    ip_address = table.Column<string>(type: "TEXT", maxLength: 45, nullable: true),
                    user_agent = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    timestamp = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    OccurredAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PromptId = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_events", x => x.id);
                    table.ForeignKey(
                        name: "FK_audit_events_ApplicationUser_user_id",
                        column: x => x.user_id,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "feature_flags",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    key = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    is_enabled = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_by = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_feature_flags", x => x.id);
                    table.ForeignKey(
                        name: "FK_feature_flags_ApplicationUser_updated_by",
                        column: x => x.updated_by,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ip_blocks",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ip_address = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    reason = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    block_type = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Manual"),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    expires_at = table.Column<DateTime>(type: "TEXT", nullable: true),
                    created_by = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    last_triggered_at = table.Column<DateTime>(type: "TEXT", nullable: true),
                    trigger_count = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ip_blocks", x => x.id);
                    table.ForeignKey(
                        name: "FK_ip_blocks_ApplicationUser_created_by",
                        column: x => x.created_by,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ModerationActions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ActionType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    TargetType = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TargetId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    TargetTitle = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    PerformedByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    PerformedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModerationActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModerationActions_ApplicationUser_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NotificationPreferences",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    CommentsEnabled = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    CommentsFrequency = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "Immediate"),
                    VotesEnabled = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    VotesFrequency = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "Daily"),
                    ModerationEnabled = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    ModerationFrequency = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "Immediate"),
                    DigestsEnabled = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    DigestsFrequency = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "Weekly"),
                    SystemEnabled = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    UnsubscribedAll = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    Version = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationPreferences", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_NotificationPreferences_ApplicationUser_UserId",
                        column: x => x.UserId,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "password_reset_tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    user_id = table.Column<string>(type: "TEXT", nullable: false),
                    token = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    expires_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    is_used = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_password_reset_tokens", x => x.id);
                    table.ForeignKey(
                        name: "FK_password_reset_tokens_ApplicationUser_user_id",
                        column: x => x.user_id,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "security_alerts",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    alert_type = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    severity = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Medium"),
                    message = table.Column<string>(type: "text", nullable: false),
                    ip_address = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    user_id = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    user_agent = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    request_path = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    is_reviewed = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    reviewed_by = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    reviewed_at = table.Column<DateTime>(type: "TEXT", nullable: true),
                    review_notes = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_security_alerts", x => x.id);
                    table.ForeignKey(
                        name: "FK_security_alerts_ApplicationUser_reviewed_by",
                        column: x => x.reviewed_by,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_security_alerts_ApplicationUser_user_id",
                        column: x => x.user_id,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "security_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    event_type = table.Column<int>(type: "INTEGER", nullable: false),
                    user_id = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    ip_address = table.Column<string>(type: "TEXT", maxLength: 45, nullable: true),
                    user_agent = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    details = table.Column<string>(type: "TEXT", nullable: true),
                    is_suspicious = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    severity = table.Column<int>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_security_events", x => x.id);
                    table.ForeignKey(
                        name: "FK_security_events_ApplicationUser_user_id",
                        column: x => x.user_id,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "site_settings",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    key = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    value_type = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "string"),
                    category = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false, defaultValue: "general"),
                    description = table.Column<string>(type: "text", nullable: true),
                    is_public = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    is_sensitive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_by = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_site_settings", x => x.id);
                    table.ForeignKey(
                        name: "FK_site_settings_ApplicationUser_updated_by",
                        column: x => x.updated_by,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "UserJourneyEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SessionId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    EventType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PagePath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Action = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Metadata = table.Column<string>(type: "TEXT", nullable: true),
                    DurationMs = table.Column<int>(type: "INTEGER", nullable: true),
                    ReferrerUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserJourneyEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserJourneyEvents_ApplicationUser_UserId",
                        column: x => x.UserId,
                        principalTable: "ApplicationUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Reactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CommentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ReactionType = table.Column<int>(type: "INTEGER", nullable: false),
                    ReactorUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reactions_Comments_CommentId",
                        column: x => x.CommentId,
                        principalTable: "Comments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityFeed_ActivityType",
                table: "ActivityFeed",
                column: "ActivityType");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityFeed_CreatedAt",
                table: "ActivityFeed",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityFeed_TargetType_TargetId",
                table: "ActivityFeed",
                columns: new[] { "TargetType", "TargetId" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityFeed_UserId",
                table: "ActivityFeed",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityFeed_UserId_CreatedAt",
                table: "ActivityFeed",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AiModelsConfig_ActiveSortOrder",
                table: "ai_models_config",
                columns: new[] { "IsActive", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_AiModelsConfig_IsActive",
                table: "ai_models_config",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_AiModelsConfig_Name",
                table: "ai_models_config",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AiModelsConfig_SortOrder",
                table: "ai_models_config",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "ix_audit_events_entity_id",
                table: "audit_events",
                column: "entity_id");

            migrationBuilder.CreateIndex(
                name: "ix_audit_events_entity_type",
                table: "audit_events",
                column: "entity_type");

            migrationBuilder.CreateIndex(
                name: "ix_audit_events_event_type",
                table: "audit_events",
                column: "event_type");

            migrationBuilder.CreateIndex(
                name: "ix_audit_events_timestamp",
                table: "audit_events",
                column: "timestamp");

            migrationBuilder.CreateIndex(
                name: "ix_audit_events_user_id",
                table: "audit_events",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_BadgeAwarded_BadgeId",
                table: "BadgeAwarded",
                column: "BadgeId");

            migrationBuilder.CreateIndex(
                name: "IX_BadgeAwarded_UserId_AwardedAt",
                table: "BadgeAwarded",
                columns: new[] { "UserId", "AwardedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_BadgeAwarded_UserId_BadgeId",
                table: "BadgeAwarded",
                columns: new[] { "UserId", "BadgeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Badges_Category",
                table: "Badges",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Badges_IsActive",
                table: "Badges",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Badges_Name",
                table: "Badges",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookmarks_CreatedAt",
                table: "Bookmarks",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmarks_PromptId",
                table: "Bookmarks",
                column: "PromptId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmarks_UserId",
                table: "Bookmarks",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmarks_UserId_PromptId_Unique",
                table: "Bookmarks",
                columns: new[] { "UserId", "PromptId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_AuthorUserId",
                table: "Comments",
                column: "AuthorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_IsDeleted",
                table: "Comments",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_IsHidden",
                table: "Comments",
                column: "IsHidden");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_PromptId",
                table: "Comments",
                column: "PromptId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_PromptId_CreatedAt",
                table: "Comments",
                columns: new[] { "PromptId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EmailConfiguration_Singleton",
                table: "EmailConfiguration",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmailHistory_EmailStatus",
                table: "EmailHistory",
                columns: new[] { "RecipientEmail", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_EmailHistory_RecipientEmail",
                table: "EmailHistory",
                column: "RecipientEmail");

            migrationBuilder.CreateIndex(
                name: "IX_EmailHistory_RecipientUserId",
                table: "EmailHistory",
                column: "RecipientUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailHistory_RelatedEntity",
                table: "EmailHistory",
                columns: new[] { "RelatedEntityType", "RelatedEntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_EmailHistory_SentAt",
                table: "EmailHistory",
                column: "SentAt");

            migrationBuilder.CreateIndex(
                name: "IX_EmailHistory_Status",
                table: "EmailHistory",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_EmailHistory_StatusSentAt",
                table: "EmailHistory",
                columns: new[] { "Status", "SentAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EmailQueue_CreatedAt",
                table: "EmailQueue",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_EmailQueue_Processing",
                table: "EmailQueue",
                columns: new[] { "Status", "RetryCount", "Priority", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EmailQueue_RecipientEmail",
                table: "EmailQueue",
                column: "RecipientEmail");

            migrationBuilder.CreateIndex(
                name: "IX_EmailQueue_ScheduledFor",
                table: "EmailQueue",
                column: "ScheduledFor");

            migrationBuilder.CreateIndex(
                name: "IX_EmailQueue_Status",
                table: "EmailQueue",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "ix_feature_flags_is_enabled",
                table: "feature_flags",
                column: "is_enabled");

            migrationBuilder.CreateIndex(
                name: "ix_feature_flags_key",
                table: "feature_flags",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_feature_flags_updated_at",
                table: "feature_flags",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "IX_feature_flags_updated_by",
                table: "feature_flags",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "ix_ip_blocks_created_at",
                table: "ip_blocks",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_ip_blocks_created_by",
                table: "ip_blocks",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "ix_ip_blocks_expires_at",
                table: "ip_blocks",
                column: "expires_at");

            migrationBuilder.CreateIndex(
                name: "ix_ip_blocks_ip_address",
                table: "ip_blocks",
                column: "ip_address");

            migrationBuilder.CreateIndex(
                name: "ix_ip_blocks_is_active",
                table: "ip_blocks",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_ModerationActions_ActionType",
                table: "ModerationActions",
                column: "ActionType");

            migrationBuilder.CreateIndex(
                name: "IX_ModerationActions_PerformedAt",
                table: "ModerationActions",
                column: "PerformedAt",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_ModerationActions_PerformedByUserId",
                table: "ModerationActions",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ModerationActions_Target",
                table: "ModerationActions",
                columns: new[] { "TargetType", "TargetId" });

            migrationBuilder.CreateIndex(
                name: "IX_ModerationActions_User_Date",
                table: "ModerationActions",
                columns: new[] { "PerformedByUserId", "PerformedAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_ModerationFlags_CreatedAt",
                table: "ModerationFlags",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ModerationFlags_ReportedByUserId",
                table: "ModerationFlags",
                column: "ReportedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ModerationFlags_ReviewedAt",
                table: "ModerationFlags",
                column: "ReviewedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ModerationFlags_ReviewedByUserId",
                table: "ModerationFlags",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ModerationFlags_ReviewedByUserId_ReviewedAt",
                table: "ModerationFlags",
                columns: new[] { "ReviewedByUserId", "ReviewedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ModerationFlags_Status",
                table: "ModerationFlags",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ModerationFlags_TargetType_TargetId",
                table: "ModerationFlags",
                columns: new[] { "TargetType", "TargetId" });

            migrationBuilder.CreateIndex(
                name: "IX_ModerationFlags_TargetType_TargetId_ReportedByUserId_Unique",
                table: "ModerationFlags",
                columns: new[] { "TargetType", "TargetId", "ReportedByUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_password_reset_tokens_expires_at",
                table: "password_reset_tokens",
                column: "expires_at");

            migrationBuilder.CreateIndex(
                name: "ix_password_reset_tokens_token",
                table: "password_reset_tokens",
                column: "token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_password_reset_tokens_user_id",
                table: "password_reset_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_power_users_contribution_score",
                table: "power_users",
                column: "contribution_score",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "ix_power_users_tier",
                table: "power_users",
                column: "tier");

            migrationBuilder.CreateIndex(
                name: "ix_power_users_user_id",
                table: "power_users",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProgrammingLanguagesConfig_ActiveSortOrder",
                table: "programming_languages_config",
                columns: new[] { "IsActive", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ProgrammingLanguagesConfig_IsActive",
                table: "programming_languages_config",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ProgrammingLanguagesConfig_Name",
                table: "programming_languages_config",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProgrammingLanguagesConfig_SortOrder",
                table: "programming_languages_config",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_PromptTypesConfig_ActiveSortOrder",
                table: "prompt_types_config",
                columns: new[] { "IsActive", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_PromptTypesConfig_IsActive",
                table: "prompt_types_config",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PromptTypesConfig_Name",
                table: "prompt_types_config",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromptTypesConfig_SortOrder",
                table: "prompt_types_config",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "idx_prompt_versions_archived",
                table: "prompt_versions",
                columns: new[] { "prompt_id", "archived_at" },
                filter: "archived_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_prompt_versions_prompt_id_created_at",
                table: "prompt_versions",
                columns: new[] { "prompt_id", "created_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "uq_prompt_version",
                table: "prompt_versions",
                columns: new[] { "prompt_id", "version_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_prompt_views_unique",
                table: "prompt_views",
                columns: new[] { "prompt_id", "session_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_prompt_views_viewed_at",
                table: "prompt_views",
                column: "viewed_at");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_AverageRating",
                table: "Prompts",
                column: "AverageRating",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_CommentCount",
                table: "Prompts",
                column: "CommentCount",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_CopyCount",
                table: "Prompts",
                column: "CopyCount",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_CreatedAt",
                table: "Prompts",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_RatingCount",
                table: "Prompts",
                column: "RatingCount",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_Title",
                table: "Prompts",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_ViewCount",
                table: "Prompts",
                column: "ViewCount",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_PromptId",
                table: "Ratings",
                column: "PromptId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_PromptId_UserId_Unique",
                table: "Ratings",
                columns: new[] { "PromptId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_UserId",
                table: "Ratings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reactions_CommentId",
                table: "Reactions",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_Reactions_CommentId_ReactorUserId",
                table: "Reactions",
                columns: new[] { "CommentId", "ReactorUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Reactions_ReactionType",
                table: "Reactions",
                column: "ReactionType");

            migrationBuilder.CreateIndex(
                name: "IX_Reactions_Unique_Reaction",
                table: "Reactions",
                columns: new[] { "CommentId", "ReactorUserId", "ReactionType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_expires_at",
                table: "refresh_tokens",
                column: "expires_at");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_token_hash",
                table: "refresh_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_id",
                table: "refresh_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_security_alerts_alert_type",
                table: "security_alerts",
                column: "alert_type");

            migrationBuilder.CreateIndex(
                name: "ix_security_alerts_created_at",
                table: "security_alerts",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_security_alerts_ip_address",
                table: "security_alerts",
                column: "ip_address");

            migrationBuilder.CreateIndex(
                name: "ix_security_alerts_is_reviewed",
                table: "security_alerts",
                column: "is_reviewed");

            migrationBuilder.CreateIndex(
                name: "IX_security_alerts_reviewed_by",
                table: "security_alerts",
                column: "reviewed_by");

            migrationBuilder.CreateIndex(
                name: "ix_security_alerts_severity",
                table: "security_alerts",
                column: "severity");

            migrationBuilder.CreateIndex(
                name: "ix_security_alerts_user_id",
                table: "security_alerts",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_security_events_created_at",
                table: "security_events",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_security_events_event_type",
                table: "security_events",
                column: "event_type");

            migrationBuilder.CreateIndex(
                name: "ix_security_events_is_suspicious",
                table: "security_events",
                column: "is_suspicious",
                filter: "is_suspicious = 1");

            migrationBuilder.CreateIndex(
                name: "ix_security_events_user_event_time",
                table: "security_events",
                columns: new[] { "user_id", "event_type", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_security_events_user_id",
                table: "security_events",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_site_settings_category",
                table: "site_settings",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "ix_site_settings_key",
                table: "site_settings",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_site_settings_updated_at",
                table: "site_settings",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "IX_site_settings_updated_by",
                table: "site_settings",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "ix_user_cohorts_identifier",
                table: "user_cohorts",
                column: "cohort_identifier",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_cohorts_start_date",
                table: "user_cohorts",
                column: "cohort_start_date");

            migrationBuilder.CreateIndex(
                name: "ix_user_engagement_scores_activity_level",
                table: "user_engagement_scores",
                column: "activity_level");

            migrationBuilder.CreateIndex(
                name: "ix_user_engagement_scores_engagement_score",
                table: "user_engagement_scores",
                column: "engagement_score",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "ix_user_engagement_scores_last_activity",
                table: "user_engagement_scores",
                column: "last_activity_date");

            migrationBuilder.CreateIndex(
                name: "ix_user_engagement_scores_user_id",
                table: "user_engagement_scores",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserFollows_FollowerId_FollowingId",
                table: "UserFollows",
                columns: new[] { "FollowerId", "FollowingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserFollows_FollowingId",
                table: "UserFollows",
                column: "FollowingId");

            migrationBuilder.CreateIndex(
                name: "IX_UserJourneyEvents_EventType",
                table: "UserJourneyEvents",
                column: "EventType");

            migrationBuilder.CreateIndex(
                name: "IX_UserJourneyEvents_PagePath",
                table: "UserJourneyEvents",
                column: "PagePath");

            migrationBuilder.CreateIndex(
                name: "IX_UserJourneyEvents_SessionId",
                table: "UserJourneyEvents",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserJourneyEvents_Timestamp",
                table: "UserJourneyEvents",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_UserJourneyEvents_UserId",
                table: "UserJourneyEvents",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Auth0SubjectId",
                table: "Users",
                column: "Auth0SubjectId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Users_NormalizedUserName",
                table: "Users",
                column: "NormalizedUserName");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName");

            migrationBuilder.CreateIndex(
                name: "IX_UserSettings_UserId",
                table: "UserSettings",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserSuspensions_ExpiresAt",
                table: "UserSuspensions",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_UserSuspensions_SuspendedAt",
                table: "UserSuspensions",
                column: "SuspendedAt");

            migrationBuilder.CreateIndex(
                name: "IX_UserSuspensions_UserId",
                table: "UserSuspensions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSuspensions_UserId_IsActive",
                table: "UserSuspensions",
                columns: new[] { "UserId", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityFeed");

            migrationBuilder.DropTable(
                name: "ai_models_config");

            migrationBuilder.DropTable(
                name: "audit_events");

            migrationBuilder.DropTable(
                name: "BadgeAwarded");

            migrationBuilder.DropTable(
                name: "Badges");

            migrationBuilder.DropTable(
                name: "Bookmarks");

            migrationBuilder.DropTable(
                name: "EmailConfiguration");

            migrationBuilder.DropTable(
                name: "EmailHistory");

            migrationBuilder.DropTable(
                name: "EmailQueue");

            migrationBuilder.DropTable(
                name: "feature_flags");

            migrationBuilder.DropTable(
                name: "ip_blocks");

            migrationBuilder.DropTable(
                name: "ModerationActions");

            migrationBuilder.DropTable(
                name: "ModerationFlags");

            migrationBuilder.DropTable(
                name: "NotificationPreferences");

            migrationBuilder.DropTable(
                name: "password_reset_tokens");

            migrationBuilder.DropTable(
                name: "power_users");

            migrationBuilder.DropTable(
                name: "programming_languages_config");

            migrationBuilder.DropTable(
                name: "prompt_types_config");

            migrationBuilder.DropTable(
                name: "prompt_versions");

            migrationBuilder.DropTable(
                name: "prompt_views");

            migrationBuilder.DropTable(
                name: "Prompts");

            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DropTable(
                name: "Reactions");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "security_alerts");

            migrationBuilder.DropTable(
                name: "security_events");

            migrationBuilder.DropTable(
                name: "site_settings");

            migrationBuilder.DropTable(
                name: "user_cohorts");

            migrationBuilder.DropTable(
                name: "user_engagement_scores");

            migrationBuilder.DropTable(
                name: "UserFollows");

            migrationBuilder.DropTable(
                name: "UserJourneyEvents");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "UserSettings");

            migrationBuilder.DropTable(
                name: "UserSuspensions");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "ApplicationUser");
        }
    }
}
