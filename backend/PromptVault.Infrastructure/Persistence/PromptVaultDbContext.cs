using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Aggregates.Bookmarks;
using PromptVault.Domain.Aggregates.Comments;
using PromptVault.Domain.Aggregates.Moderation;
using PromptVault.Domain.Aggregates.Prompts;
using PromptVault.Domain.Aggregates.Ratings;
using PromptVault.Domain.Entities;
using PromptVault.Infrastructure.Persistence.Configurations;

namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Main database context for PromptVault.
/// AUTH_MIGRATION Phase 3+: Removed ASP.NET Identity dependency - now inherits from DbContext directly
/// </summary>
public class PromptVaultDbContext : DbContext
{
    public PromptVaultDbContext(DbContextOptions<PromptVaultDbContext> options)
        : base(options) { }

    /// <summary>
    /// Gets whether the context is using SQLite provider
    /// </summary>
    public bool IsSqlite => Database.IsSqlite();

    /// <summary>
    /// Gets whether the context is using PostgreSQL provider
    /// </summary>
    public bool IsPostgreSQL => Database.IsNpgsql();

    // Auth0 OIDC Users (simplified model)
    // NOTE: DbSet name is "Auth0Users" but table name is "Users" (see UserConfiguration.cs)
    // SQL queries must reference "Users" table, not "Auth0Users"
    public DbSet<User> Auth0Users => Set<User>();

    // DbSets - Phase 3 DDD Aggregates
    public DbSet<Prompt> Prompts => Set<Prompt>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
    public DbSet<ModerationFlag> ModerationFlags => Set<ModerationFlag>();
    public DbSet<UserSuspension> UserSuspensions => Set<UserSuspension>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Reaction> Reactions => Set<Reaction>();

    // Infrastructure entities (migrated from Data project - Phase 3 cleanup)
    public DbSet<PromptVersion> PromptVersions => Set<PromptVersion>();
    public DbSet<PromptView> PromptViews => Set<PromptView>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<ModerationAction> ModerationActions => Set<ModerationAction>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
    public DbSet<IpBlock> IpBlocks => Set<IpBlock>();
    public DbSet<SecurityAlert> SecurityAlerts => Set<SecurityAlert>();

    // FEATURE_027: Security events for authentication monitoring
    public DbSet<SecurityEvent> SecurityEvents => Set<SecurityEvent>();

    // User Insights entities (v1.4)
    public DbSet<Domain.Aggregates.UserEngagementScore> UserEngagementScores => Set<Domain.Aggregates.UserEngagementScore>();
    public DbSet<Domain.Aggregates.UserCohort> UserCohorts => Set<Domain.Aggregates.UserCohort>();
    public DbSet<Domain.Aggregates.PowerUser> PowerUsers => Set<Domain.Aggregates.PowerUser>();

    // User Journey Tracking entities (v1.5)
    public DbSet<Domain.Aggregates.UserJourneyEvent> UserJourneyEvents => Set<Domain.Aggregates.UserJourneyEvent>();

    // Email notification entities (Feature 023)
    public DbSet<Domain.Entities.EmailQueue> EmailQueue => Set<Domain.Entities.EmailQueue>();
    public DbSet<Domain.Entities.EmailHistory> EmailHistory => Set<Domain.Entities.EmailHistory>();
    public DbSet<Domain.Entities.NotificationPreferences> NotificationPreferences => Set<Domain.Entities.NotificationPreferences>();

    // FEATURE_026: Public user profiles entities
    public DbSet<Domain.Aggregates.UserSettings> UserSettings => Set<Domain.Aggregates.UserSettings>();
    public DbSet<Domain.Aggregates.UserFollow> UserFollows => Set<Domain.Aggregates.UserFollow>();
    public DbSet<Domain.Aggregates.Badge> Badges => Set<Domain.Aggregates.Badge>();
    public DbSet<Domain.Aggregates.BadgeAwarded> BadgeAwarded => Set<Domain.Aggregates.BadgeAwarded>();
    public DbSet<Domain.Aggregates.ActivityFeed> ActivityFeed => Set<Domain.Aggregates.ActivityFeed>();

    // EPIC_03: Admin metadata configuration entities
    public DbSet<Domain.Entities.Configuration.PromptTypeConfig> PromptTypesConfig => Set<Domain.Entities.Configuration.PromptTypeConfig>();
    public DbSet<Domain.Entities.Configuration.AiModelConfig> AiModelsConfig => Set<Domain.Entities.Configuration.AiModelConfig>();
    public DbSet<Domain.Entities.Configuration.ProgrammingLanguageConfig> ProgrammingLanguagesConfig => Set<Domain.Entities.Configuration.ProgrammingLanguageConfig>();

    // EPIC_05: Email configuration entity (Story 5.3)
    public DbSet<Domain.Entities.Configuration.EmailConfiguration> EmailConfigurations => Set<Domain.Entities.Configuration.EmailConfiguration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // AUTH_MIGRATION Phase 3+: Removed base.OnModelCreating(modelBuilder) call
        // No longer inheriting from IdentityDbContext, so no Identity tables are created

        // Ignore base types that should not be mapped to tables
        modelBuilder.Ignore<PromptVault.Domain.Common.DomainEvent>();

        // Apply entity configurations
        // Phase 3 DDD Aggregates
        modelBuilder.ApplyConfiguration(new PromptConfiguration());
        modelBuilder.ApplyConfiguration(new RatingConfiguration());
        modelBuilder.ApplyConfiguration(new BookmarkConfiguration());
        modelBuilder.ApplyConfiguration(new ModerationFlagConfiguration());
        modelBuilder.ApplyConfiguration(new UserSuspensionConfiguration());
        modelBuilder.ApplyConfiguration(new CommentConfiguration());
        modelBuilder.ApplyConfiguration(new ReactionConfiguration());

        // ModerationAction configuration
        modelBuilder.ApplyConfiguration(new Configurations.ModerationActionConfiguration());

        // Apply Infrastructure entity configurations
        modelBuilder.ApplyConfiguration(new Configurations.AuditEventConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.RefreshTokenConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.PasswordResetTokenConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.PromptViewConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.PromptVersionConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.SiteSettingConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.FeatureFlagConfiguration());

        // FEATURE_027: Security event configuration
        modelBuilder.ApplyConfiguration(new Configurations.SecurityEventConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.IpBlockConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.SecurityAlertConfiguration());

        // User Insights configurations (v1.4)
        modelBuilder.ApplyConfiguration(new Configurations.UserEngagementScoreConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.UserCohortConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.PowerUserConfiguration());

        // User Journey Tracking configurations (v1.5)
        modelBuilder.ApplyConfiguration(new Configurations.UserJourneyEventConfiguration());

        // Email notification configurations (Feature 023)
        modelBuilder.ApplyConfiguration(new Configurations.EmailQueueConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.EmailHistoryConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.NotificationPreferencesConfiguration());

        // FEATURE_026: Public user profiles configurations
        modelBuilder.ApplyConfiguration(new Configurations.UserSettingsConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.UserFollowConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.BadgeConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.BadgeAwardedConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ActivityFeedConfiguration());

        // EPIC_03: Admin metadata configuration configurations
        modelBuilder.ApplyConfiguration(new Configurations.PromptTypeConfigConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.AiModelConfigConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ProgrammingLanguageConfigConfiguration());

        // EPIC_05: Email configuration (Story 5.3)
        modelBuilder.ApplyConfiguration(new Configurations.EmailConfigurationConfiguration());

        // Auth0 OIDC User configuration
        modelBuilder.ApplyConfiguration(new Configurations.UserConfiguration());

        // AUTH_MIGRATION Phase 3+: ASP.NET Identity removed - no Identity customizations needed
    }
}
