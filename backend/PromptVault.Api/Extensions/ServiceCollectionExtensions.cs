using System.Reflection;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
// using Microsoft.OpenApi.Models; // Temporarily commented - Swashbuckle removed for .NET 10.0
using PromptVault.Api.Authorization;
using PromptVault.Api.Configuration;
using PromptVault.Api.Infrastructure.AuditLogger;
using PromptVault.Api.Infrastructure.Email;
using PromptVault.Api.Infrastructure.Metrics;
using PromptVault.Api.Services;
using PromptVault.Application.Interfaces;
using PromptVault.Core.Interfaces.Services;
// using PromptVault.Api.Swagger; // Temporarily commented - Swashbuckle removed for .NET 10.0
// Phase 3: Using Infrastructure.Persistence.PromptVaultDbContext as single DbContext
using PromptVault.Infrastructure.Persistence;
using PromptVault.Infrastructure.Persistence.Interceptors;
using PromptVault.Infrastructure.Services;

namespace PromptVault.Api.Extensions;

/// <summary>
/// Extension methods for configuring services in the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers and validates all configuration settings with the Options pattern.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddConfigurationSettings(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        // Register JWT settings with validation
        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection("Jwt"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Register Auth0 settings with validation
        services
            .AddOptions<Auth0Settings>()
            .Bind(configuration.GetSection("Auth0"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Register Database settings with validation
        services
            .AddOptions<DatabaseSettings>()
            .Bind(configuration.GetSection("Database"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Register CORS settings with validation
        services
            .AddOptions<CorsSettings>()
            .Bind(configuration.GetSection("Cors"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Register Email settings with validation
        services
            .AddOptions<EmailSettings>()
            .Bind(configuration.GetSection("Email"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Register Rate Limit settings with validation
        services
            .AddOptions<RateLimitSettings>()
            .Bind(configuration.GetSection("RateLimit"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Register Rate Limiting settings (for comment spam prevention)
        services
            .AddOptions<PromptVault.Api.Configuration.RateLimitingOptions>()
            .Bind(configuration.GetSection(PromptVault.Api.Configuration.RateLimitingOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // FEATURE_027: Register comprehensive Rate Limiting options (Nov 15, 2025)
        services
            .AddOptions<PromptVault.Api.Configuration.RateLimitOptions>()
            .Bind(configuration.GetSection(PromptVault.Api.Configuration.RateLimitOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Register Caching settings with validation
        services
            .AddOptions<CachingSettings>()
            .Bind(configuration.GetSection("Caching"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
    /// <summary>
    /// Adds database services including DbContext and EF Core interceptors.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <param name="environment">The web host environment.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddDatabaseServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment
    )
    {
        var isDevelopment = environment.IsDevelopment();
        var environmentName = environment.EnvironmentName;

        // Register both DbContext implementations with the same configuration
        // PromptVault.Infrastructure.Persistence.PromptVaultDbContext is used by DDD repositories
        Action<IServiceProvider, DbContextOptionsBuilder> configureDbContext = (serviceProvider, options) =>
        {
            // Determine SQLite database path based on environment
            string dbPath;
            
            if (isDevelopment)
            {
                // Development: Use file in project directory
                dbPath = Path.Combine(environment.ContentRootPath, "promptvault.db");
            }
            else
            {
                // Production: Use configured path or default to /data/promptvault.db
                dbPath = configuration.GetValue<string>("Database:SQLitePath") 
                         ?? "/data/promptvault.db";
                
                // Ensure directory exists
                var dbDirectory = Path.GetDirectoryName(dbPath);
                if (!string.IsNullOrEmpty(dbDirectory) && !Directory.Exists(dbDirectory))
                {
                    try
                    {
                        Directory.CreateDirectory(dbDirectory);
                        Serilog.Log.Information(
                            "Created database directory: {DbDirectory}",
                            dbDirectory
                        );
                    }
                    catch (Exception ex)
                    {
                        Serilog.Log.Error(
                            ex,
                            "Failed to create database directory: {DbDirectory}",
                            dbDirectory
                        );
                        throw;
                    }
                }
            }

            // Configure SQLite with production-ready settings
            options.UseSqlite(
                $"Data Source={dbPath}",
                sqliteOptions =>
                {
                    // Command timeout for long-running queries
                    sqliteOptions.CommandTimeout(30);
                }
            );

            Serilog.Log.Information(
                "Database: SQLite at {DbPath} for {Environment} environment",
                dbPath,
                environmentName
            );

            // Add interceptors
            var versionInterceptor = serviceProvider.GetRequiredService<PromptVersionInterceptor>();
            var auditInterceptor = serviceProvider.GetRequiredService<AuditInterceptor>();
            var sqliteInterceptor = serviceProvider.GetRequiredService<SqliteOptimizationInterceptor>();
            options.AddInterceptors(versionInterceptor, auditInterceptor, sqliteInterceptor);
        };

        // Phase 3 Cleanup: Use ONLY Infrastructure DbContext (single source of truth)
        // This DbContext includes both DDD aggregates AND legacy Data entities during migration
        services.AddDbContext<global::PromptVault.Infrastructure.Persistence.PromptVaultDbContext>(configureDbContext);

        // Add EF Core Interceptors
        // Phase 3: VersionMetricsAdapter disabled - will be restored in Task 3.6.3
        // services.AddScoped<IVersionMetrics, VersionMetricsAdapter>();
        services.AddScoped<PromptVersionInterceptor>();
        services.AddScoped<AuditInterceptor>();
        services.AddScoped<SqliteOptimizationInterceptor>();

        return services;
    }

    /// <summary>
    /// Adds Auth0 OIDC authentication services.
    /// AUTH_MIGRATION Phase 3+: ASP.NET Identity completely removed - all users managed via Auth0 and IUserService
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAuthenticationServices(this IServiceCollection services)
    {
        // Register Auth0 settings with validation
        services
            .AddOptions<Auth0Settings>()
            .Bind(services.BuildServiceProvider().GetRequiredService<IConfiguration>().GetSection("Auth0"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // AUTH_MIGRATION Phase 3+: ASP.NET Identity completely removed
        // All users (including admins) are managed via Auth0 OIDC and stored in the Users table
        // AdminSeeder now uses IUserService instead of UserManager

        // JWT authentication configuration - validates custom tokens issued after Auth0 login
        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var serviceProvider = services.BuildServiceProvider();
                var auth0Settings = serviceProvider.GetRequiredService<IOptions<Auth0Settings>>().Value;
                var jwtSettings = serviceProvider.GetRequiredService<IOptions<JwtSettings>>().Value;

                options.RequireHttpsMetadata = jwtSettings.RequireHttpsMetadata;
                options.SaveToken = true;

                // Configure to validate both Auth0 tokens AND custom tokens
                options.TokenValidationParameters =
                    new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,
                        ValidateLifetime = true,
                        // Accept tokens from Auth0 OR our custom issuer
                        ValidIssuers = new[] { auth0Settings.Authority + "/", jwtSettings.Issuer },
                        ValidAudiences = new[] { auth0Settings.Audience, jwtSettings.Audience },
                        IssuerSigningKeyResolver = (token, securityToken, kid, parameters) =>
                        {
                            // For Auth0 tokens, fetch JWKS (handled automatically by AddJwtBearer)
                            // For custom tokens, use our signing key
                            var customKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                                System.Text.Encoding.UTF8.GetBytes(jwtSettings.SigningKey)
                            );
                            return new[] { customKey };
                        },
                        ClockSkew = TimeSpan.FromMinutes(jwtSettings.ClockSkewMinutes),
                    };

                // Set Auth0 authority for JWKS fetching
                options.Authority = auth0Settings.Authority;
                options.Audience = auth0Settings.Audience;

                // Allow SignalR to pass token via query string (required for WebSocket connections)
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        // If the request is for a SignalR hub and a token is provided in query string
                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        // Cookie policy for refresh tokens
        services.Configure<CookiePolicyOptions>(options =>
        {
            options.MinimumSameSitePolicy = SameSiteMode.Lax;
            options.HttpOnly = Microsoft.AspNetCore.CookiePolicy.HttpOnlyPolicy.Always;
            options.Secure = CookieSecurePolicy.SameAsRequest; // dev flexibility; enforce Always in prod later
        });

        return services;
    }

    /// <summary>
    /// Adds authorization policies and handlers.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            Policies.AddPolicies(options);

            // Add ContentCreationAllowed policy (Feature 020-admin-content-restrictions)
            // Blocks Admin/Moderator roles from creating content
            options.AddPolicy(
                "ContentCreationAllowed",
                policy => policy.Requirements.Add(new ContentCreationRequirement())
            );
        });

        // Register authorization handlers
        services.AddScoped<IAuthorizationHandler, PromptOwnershipHandler>();
        services.AddScoped<IAuthorizationHandler, ContentCreationHandler>();

        return services;
    }

    /// <summary>
    /// Adds business logic services for the application.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        // Auth0 OIDC User service
        services.AddScoped<PromptVault.Application.Interfaces.IUserService, UserService>();

        // Token service for custom JWT generation
        services.AddScoped<ITokenService, TokenService>();

        // Refresh token service
        services.AddScoped<PromptVault.Infrastructure.Services.IRefreshTokenService, RefreshTokenService>();

        // Security event service
        services.AddScoped<ISecurityEventService, SecurityEventService>();

        // HTTP client for Auth0 integration
        services.AddHttpClient();

        // Phase 3: Application services disabled - using Application layer instead
        // TODO Phase 3: Re-enable after Application layer is fully migrated
        // services.AddScoped<IPromptService, PromptService>();
        // services.AddScoped<IRatingService, RatingService>();
        // services.AddScoped<IEmailVerificationService, EmailVerificationService>();
        // services.AddScoped<IPasswordResetService, PasswordResetService>();

        // Phase 3: Moderation service - Simple stub implementation (Nov 7, 2025)
        services.AddScoped<PromptVault.Core.Interfaces.Services.IModerationService, PromptVault.Api.Services.ModerationServiceSimple>();

        // Phase 3: Task 3.9 - Application layer services (Nov 5, 2025)
        services.AddScoped<PromptVault.Application.Services.PromptApplicationService>();
        services.AddScoped<PromptVault.Application.Services.CommentApplicationService>();

        // PERF-006: Cache service for in-memory data caching (Nov 14, 2025)
        services.AddSingleton<PromptVault.Infrastructure.Interfaces.ICacheService, PromptVault.Infrastructure.Services.CacheService>();

        // PERF-006: Category service with caching (Nov 14, 2025)
        services.AddScoped<PromptVault.Infrastructure.Services.ICategoryService, PromptVault.Infrastructure.Services.CategoryService>();

        // PERF-006: Feature flag service with caching (Nov 14, 2025)
        services.AddScoped<PromptVault.Infrastructure.Services.IFeatureFlagCacheService, PromptVault.Infrastructure.Services.FeatureFlagCacheService>();

        // FEATURE_026: User mentions service (Nov 12, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IUserMentionService, PromptVault.Infrastructure.Services.UserMentionService>();

        // FEATURE_026: Activity feed service (Nov 12, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IActivityFeedService, PromptVault.Infrastructure.Services.ActivityFeedService>();

        // FEATURE_026: Leaderboard service (Nov 13, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.ILeaderboardService, PromptVault.Infrastructure.Services.LeaderboardService>();

        // FEATURE_026: Account deletion service (Nov 15, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IAccountDeletionService, PromptVault.Infrastructure.Services.AccountDeletionService>();

        // Phase 3: Task 3.11 - Admin analytics service (Nov 4, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IAdminAnalyticsService, PromptVault.Infrastructure.Services.AdminAnalyticsService>();
        // Phase 3: Task 3.11.3 - User management service (Nov 5, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IUserManagementService, PromptVault.Infrastructure.Services.UserManagementService>();
        // Phase 5: Task T052-T056 - Role management service (Nov 6, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IRoleService, PromptVault.Infrastructure.Services.RoleService>();
        // Phase 3: Task 3.11.4 - Moderation enhancement service (Nov 5, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IModerationEnhancementService, PromptVault.Infrastructure.Services.ModerationEnhancementService>();
        // Phase 6: Task T005-T006 - Moderator analytics service (Nov 6, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IModeratorAnalyticsService, PromptVault.Api.Services.ModeratorAnalyticsService>();

        // v1.4: User Insights services (Nov 7-8, 2025)
        services.AddScoped<PromptVault.Infrastructure.Services.EngagementScoreService>();
        services.AddScoped<PromptVault.Infrastructure.Services.CohortAnalysisService>();
        services.AddScoped<PromptVault.Infrastructure.Services.PowerUserService>();
        // v1.5: User Journey Tracking services (Nov 8, 2025)
        services.AddScoped<PromptVault.Infrastructure.Services.JourneyTrackingService>();
        services.AddScoped<PromptVault.Infrastructure.Services.FunnelAnalysisService>();
        services.AddScoped<PromptVault.Infrastructure.Services.PathAnalysisService>();
        // v1.5: Journey Data Retention background service (Nov 8, 2025)
        services.AddSingleton<PromptVault.Infrastructure.Services.JourneyDataRetentionService>();
        services.AddHostedService(sp => sp.GetRequiredService<PromptVault.Infrastructure.Services.JourneyDataRetentionService>());

        // FEATURE_026: Public user profiles service (Nov 12, 2025)
        services.AddScoped<IUserProfileService, PromptVault.Infrastructure.Services.UserProfileService>();
        services.AddScoped<IUserSettingsService, PromptVault.Infrastructure.Services.UserSettingsService>();
        services.AddScoped<IFollowService, PromptVault.Infrastructure.Services.FollowService>();

        // FEATURE_026: Avatar storage service (Nov 15, 2025)
        services.AddScoped<IAvatarStorageService, PromptVault.Infrastructure.Services.LocalAvatarStorageService>();
        services.AddScoped<PromptVault.Infrastructure.Services.ImageProcessingService>();
        services.AddScoped<IUserAvatarService, PromptVault.Infrastructure.Services.UserAvatarService>();

        // FEATURE_026: Badge system (Nov 12, 2025)
        services.AddScoped<PromptVault.Infrastructure.Seeders.BadgeSeeder>();
        services.AddHostedService<PromptVault.Infrastructure.Services.Background.BadgeCalculationService>();

        // Phase 7: Feature 023 - Email queue processor background service (Nov 9, 2025)
        services.AddHostedService<PromptVault.Infrastructure.BackgroundServices.EmailQueueProcessor>();

        // Phase 7: Feature 023 - Weekly digest scheduler background service (Nov 9, 2025)
        services.AddHostedService<PromptVault.Infrastructure.BackgroundServices.DigestScheduler>();

        // v1.3 Priority 3: Settings service (Nov 7, 2025)
        services.AddScoped<PromptVault.Infrastructure.Services.SettingsService>();

        // Phase 3: Task 3.9 - Repository services (Nov 5, 2025)
        services.AddScoped<PromptVault.Domain.Repositories.IPromptRepository, PromptVault.Infrastructure.Persistence.Repositories.PromptRepository>();
        services.AddScoped<PromptVault.Domain.Repositories.ICommentRepository, PromptVault.Infrastructure.Persistence.Repositories.CommentRepository>();
        // Phase 8: Comment reactions repository (Nov 12, 2025)
        services.AddScoped<PromptVault.Domain.Repositories.IReactionRepository, PromptVault.Infrastructure.Persistence.Repositories.ReactionRepository>();
        // Prompt view event handler for unique view tracking (Nov 6, 2025)
        services.AddScoped<PromptVault.Infrastructure.EventHandlers.PromptViewEventHandler>();
        services.AddScoped<PromptVault.Domain.Repositories.IUnitOfWork, PromptVault.Infrastructure.Persistence.UnitOfWork>();

        // Phase 3: New DDD aggregate repositories (Nov 5, 2025)
        services.AddScoped<PromptVault.Domain.Aggregates.Ratings.IRatingRepository, PromptVault.Infrastructure.Repositories.RatingRepository>();
        services.AddScoped<PromptVault.Domain.Aggregates.Bookmarks.IBookmarkRepository, PromptVault.Infrastructure.Repositories.BookmarkRepository>();
        services.AddScoped<PromptVault.Domain.Aggregates.Moderation.IModerationFlagRepository, PromptVault.Infrastructure.Repositories.ModerationFlagRepository>();
        services.AddScoped<PromptVault.Domain.Aggregates.Moderation.IUserSuspensionRepository, PromptVault.Infrastructure.Repositories.UserSuspensionRepository>();

        // Phase 7: Feature 023 - Email notification repositories (Nov 9, 2025)
        services.AddScoped<PromptVault.Domain.Repositories.IEmailQueueRepository, PromptVault.Infrastructure.Repositories.EmailQueueRepository>();
        services.AddScoped<PromptVault.Domain.Repositories.IEmailHistoryRepository, PromptVault.Infrastructure.Repositories.EmailHistoryRepository>();
        services.AddScoped<PromptVault.Domain.Repositories.INotificationPreferencesRepository, PromptVault.Infrastructure.Repositories.NotificationPreferencesRepository>();

        // EPIC_03: Admin metadata configuration repositories (Nov 24, 2025)
        services.AddScoped<PromptVault.Domain.Repositories.IPromptTypeConfigRepository, PromptVault.Infrastructure.Repositories.PromptTypeConfigRepository>();
        services.AddScoped<PromptVault.Domain.Repositories.IAiModelConfigRepository, PromptVault.Infrastructure.Repositories.AiModelConfigRepository>();
        services.AddScoped<PromptVault.Domain.Repositories.IProgrammingLanguageConfigRepository, PromptVault.Infrastructure.Repositories.ProgrammingLanguageConfigRepository>();

        // EPIC_03: Admin metadata configuration services (Nov 24, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IPromptTypeConfigService, PromptVault.Infrastructure.Services.PromptTypeConfigService>();
        services.AddScoped<PromptVault.Application.Interfaces.IAiModelConfigService, PromptVault.Infrastructure.Services.AiModelConfigService>();
        services.AddScoped<PromptVault.Application.Interfaces.IProgrammingLanguageConfigService, PromptVault.Infrastructure.Services.ProgrammingLanguageConfigService>();

        // EPIC_03: Admin metadata configuration validators (Nov 24, 2025)
        services.AddScoped<FluentValidation.IValidator<PromptVault.Contracts.Admin.MetadataConfig.CreatePromptTypeRequest>, PromptVault.Application.Validators.CreatePromptTypeRequestValidator>();
        services.AddScoped<FluentValidation.IValidator<PromptVault.Contracts.Admin.MetadataConfig.UpdatePromptTypeRequest>, PromptVault.Application.Validators.UpdatePromptTypeRequestValidator>();
        services.AddScoped<FluentValidation.IValidator<PromptVault.Contracts.Admin.MetadataConfig.CreateAiModelRequest>, PromptVault.Application.Validators.CreateAiModelRequestValidator>();
        services.AddScoped<FluentValidation.IValidator<PromptVault.Contracts.Admin.MetadataConfig.UpdateAiModelRequest>, PromptVault.Application.Validators.UpdateAiModelRequestValidator>();
        services.AddScoped<FluentValidation.IValidator<PromptVault.Contracts.Admin.MetadataConfig.CreateProgrammingLanguageRequest>, PromptVault.Application.Validators.CreateProgrammingLanguageRequestValidator>();
        services.AddScoped<FluentValidation.IValidator<PromptVault.Contracts.Admin.MetadataConfig.UpdateProgrammingLanguageRequest>, PromptVault.Application.Validators.UpdateProgrammingLanguageRequestValidator>();
        services.AddScoped<FluentValidation.IValidator<PromptVault.Contracts.Admin.MetadataConfig.ReorderMetadataRequest>, PromptVault.Application.Validators.ReorderMetadataRequestValidator>();


        // Phase 7: Feature 023 - Email queue service (Nov 9, 2025)
        services.AddScoped<PromptVault.Application.Services.EmailQueueService>();

        // Phase 7: Feature 023 - Notification preferences service (Nov 9, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.INotificationPreferencesService, PromptVault.Application.Services.NotificationPreferencesService>();

        // Phase 6: Feature 023 - Email history service for admin monitoring (Nov 9, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IEmailHistoryService, PromptVault.Infrastructure.Services.EmailHistoryService>();

        // Phase 7: Feature 023 - Digest service for weekly emails (Nov 9, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IDigestService, PromptVault.Infrastructure.Services.DigestService>();

        return services;
    }

    /// <summary>
    /// Adds infrastructure services including logging, metrics, email, and background jobs.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        // Infrastructure services
        services.AddHttpContextAccessor();
        // Phase 3: Task 3.6.1 - AuditLogger re-enabled (Nov 4, 2025)
        services.AddScoped<IAuditLogger, AuditLogger>();
        services.AddSingleton<IMetricsRegistry, MetricsRegistry>();
        services.AddScoped<IEmailSender, EmailSender>();
        services.AddSingleton<
            Infrastructure.Localization.IMessageProvider,
            Infrastructure.Localization.MessageProvider
        >();

        // Phase 7: Feature 023 - Email notification services (Nov 9, 2025)
        services.Configure<PromptVault.Infrastructure.Email.EmailConfiguration>(
            services.BuildServiceProvider().GetRequiredService<IConfiguration>().GetSection("Email")
        );

        // EPIC_05: Story 5.3 - Email configuration services (Dec 2, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IDataEncryptionService, PromptVault.Infrastructure.Services.DataEncryptionService>();
        services.AddScoped<PromptVault.Application.Interfaces.IEmailConfigurationRepository, PromptVault.Infrastructure.Repositories.EmailConfigurationRepository>();
        services.AddScoped<PromptVault.Application.Interfaces.IEmailConfigurationService, PromptVault.Infrastructure.Services.EmailConfigurationService>();

        services.AddScoped<PromptVault.Application.Interfaces.IEmailService, PromptVault.Infrastructure.Email.SmtpEmailService>();
        services.AddScoped<PromptVault.Application.Interfaces.IEmailTemplateService, PromptVault.Infrastructure.Email.RazorTemplateService>();

        // Phase 7: Feature 023 - Domain event dispatcher and handlers (Nov 10, 2025)
        services.AddScoped<PromptVault.Domain.Common.IDomainEventDispatcher, PromptVault.Infrastructure.Common.DomainEventDispatcher>();
        services.AddScoped<PromptVault.Infrastructure.EventHandlers.UserRegisteredEventHandler>();

        // Feature 023 - Email notification event handlers (Nov 20, 2025)
        services.AddScoped<PromptVault.Infrastructure.EventHandlers.CommentCreatedEventHandler>();
        services.AddScoped<PromptVault.Infrastructure.EventHandlers.CommentDeletedEventHandler>();
        services.AddScoped<PromptVault.Infrastructure.EventHandlers.CommentHiddenEventHandler>();
        services.AddScoped<PromptVault.Infrastructure.EventHandlers.CommentUnhiddenEventHandler>();
        services.AddScoped<PromptVault.Infrastructure.EventHandlers.ContentHiddenEventHandler>();
        services.AddScoped<PromptVault.Infrastructure.EventHandlers.PasswordResetRequestedEventHandler>();

        // Phase 7: Feature 023 - Rate limiting service (Nov 12, 2025)
        services.AddScoped<PromptVault.Core.Interfaces.Services.IRateLimitService, PromptVault.Api.Services.RateLimitService>();

        // Phase 3: Task 3.7 - Security service (Nov 7, 2025)
        services.AddScoped<ISecurityService, SecurityService>();

        // FEATURE_027: XSS Protection Service (Nov 15, 2025)
        services.AddScoped<PromptVault.Application.Interfaces.IXssProtectionService, PromptVault.Infrastructure.Services.XssProtectionService>();

        // FEATURE_027: Security Event Service (Nov 15, 2025)
        services.AddScoped<PromptVault.Infrastructure.Services.ISecurityEventService, PromptVault.Infrastructure.Services.SecurityEventService>();

        // FEATURE_027: Refresh Token Service (Nov 15, 2025)
        services.AddScoped<PromptVault.Infrastructure.Services.IRefreshTokenService, PromptVault.Infrastructure.Services.RefreshTokenService>();

        // FEATURE_027: Token Service (Nov 15, 2025)
        services.AddScoped<PromptVault.Core.Interfaces.Services.ITokenService, PromptVault.Api.Services.TokenService>();

        // Phase 4: Task 4.2 - User Insights services (Nov 7, 2025)
        services.AddScoped<EngagementScoreService>();
        services.AddScoped<CohortAnalysisService>();
        services.AddScoped<PowerUserService>();

        // Phase 8: Rate limiting service for comment spam prevention (Nov 12, 2025)
        services.AddScoped<PromptVault.Core.Interfaces.Services.IRateLimitService, PromptVault.Api.Services.RateLimitService>();

        // Background services
        // Phase 3: Task 3.6.2 - AuditRetentionJob re-enabled (Nov 4, 2025)
        services.AddHostedService<Infrastructure.Jobs.AuditRetentionJob>();

        // Phase 3: Task 3.6.3 - VersionArchivalService re-enabled (Nov 4, 2025)
        services.AddHostedService<VersionArchivalService>();

        return services;
    }

    /// <summary>
    /// Adds rate limiting policies for API endpoints.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddRateLimitingPolicies(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // Global rate limiter (IP-based)
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: partition =>
                        new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 100,
                            Window = TimeSpan.FromMinutes(1),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0,
                        }
                )
            );

            // Comment voting rate limiter (session-based)
            options.AddPolicy("CommentVoting", context => CreateCommentVotingLimiter(context));

            // Copy operations rate limiter (IP-based, 30 copies per minute)
            options.AddPolicy("CopyOperations", context => CreateCopyOperationsLimiter(context));

            // Flag submission rate limiter (user-based, 10 flags per hour with sliding window)
            options.AddPolicy("FlagSubmission", context => CreateFlagSubmissionLimiter(context));

            // FEATURE_026: Follow operations rate limiter (user-based, 10 follows per minute)
            options.AddPolicy("follow", context => CreateFollowLimiter(context));

            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.Headers["Retry-After"] = "60";
                await context.HttpContext.Response.WriteAsJsonAsync(
                    new
                    {
                        type = "/errors/rate-limit",
                        title = "Too Many Requests",
                        status = 429,
                        detail = "Rate limit exceeded. Try again in 1 minute.",
                        instance = context.HttpContext.Request.Path.ToString(),
                        traceId = context.HttpContext.TraceIdentifier,
                    },
                    cancellationToken
                );
            };
        });

        return services;
    }

    /* TEMPORARILY COMMENTED OUT - Swashbuckle incompatible with .NET 10.0 OpenApi 2.0.0
     * Story 02.02 will restore with Swashbuckle 9.x or adopt built-in OpenAPI permanently
     * 
    /// <summary>
    /// Adds Swagger/OpenAPI documentation services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            // V1 API Documentation (Legacy endpoints)
            options.SwaggerDoc(
                "v1",
                new OpenApiInfo
                {
                    Version = "v1",
                    Title = "PromptVault API v1",
                    Description =
                        "REST API for the PromptVault prompt sharing platform.\n\n"
                        + "## Features\n"
                        + "- **Browse & Search**: Discover prompts with pagination, sorting, and filtering\n"
                        + "- **CRUD Operations**: Create, read, update, and delete prompts\n"
                        + "- **Social Features**: Vote, rate, and comment on prompts\n"
                        + "- **Version History**: Track changes with automatic versioning\n"
                        + "- **Session Management**: Anonymous user tracking via UUID session IDs\n\n"
                        + "## Authentication\n"
                        + "Supports both anonymous and authenticated access. Session IDs are used for vote/rating tracking.\n\n"
                        + "## Rate Limiting\n"
                        + "API requests are rate-limited per IP address. See response headers for limits.",
                    Contact = new OpenApiContact
                    {
                        Name = "PromptVault Team",
                        Url = new Uri("https://github.com/jigiman/prompt-forge-devs"),
                    },
                    License = new OpenApiLicense
                    {
                        Name = "MIT License",
                        Url = new Uri("https://opensource.org/licenses/MIT"),
                    },
                }
            );

            // V2 API Documentation (DDD Architecture - Phase 2+)
            options.SwaggerDoc(
                "v2",
                new OpenApiInfo
                {
                    Version = "v2",
                    Title = "PromptVault API v2",
                    Description =
                        "**DDD-based API** for the PromptVault prompt sharing platform.\n\n"
                        + "## What's New in V2\n"
                        + "- **Domain-Driven Design**: Clean architecture with aggregates, value objects, and domain events\n"
                        + "- **Enhanced Voting**: Separate vote tracking with denormalized counters\n"
                        + "- **Advanced Comments**: Threaded comments with voting support\n"
                        + "- **User Authentication**: Login/Register with JWT tokens\n"
                        + "- **Admin Features**: User management, content moderation, analytics\n"
                        + "- **Audit Trail**: Comprehensive activity logging\n\n"
                        + "## Features\n"
                        + "- **Prompts**: Full CRUD with versioning, ratings, and voting\n"
                        + "- **Comments**: Nested replies with upvote/downvote\n"
                        + "- **Voting**: Upvote/downvote on prompts and comments\n"
                        + "- **Ratings**: 5-star rating system with averages\n"
                        + "- **Authentication**: JWT-based auth with role-based access control\n"
                        + "- **Admin Panel**: User management, moderation, analytics\n"
                        + "- **Bookmarks**: Save favorite prompts\n"
                        + "- **Flags**: Report inappropriate content\n\n"
                        + "## Authentication\n"
                        + "Use `/api/v2/auth/login` to get JWT token. Include token in `Authorization: Bearer <token>` header.\n\n"
                        + "## Roles\n"
                        + "- **User**: Standard authenticated user\n"
                        + "- **Moderator**: Can hide/unhide content\n"
                        + "- **Admin**: Full access to all endpoints",
                    Contact = new OpenApiContact
                    {
                        Name = "PromptVault Team",
                        Url = new Uri("https://github.com/jigiman/prompt-forge-devs"),
                    },
                    License = new OpenApiLicense
                    {
                        Name = "MIT License",
                        Url = new Uri("https://opensource.org/licenses/MIT"),
                    },
                }
            );

            // Include XML comments for documentation
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
            }

            // Add example values for better API documentation
            options.SchemaFilter<ExampleSchemaFilter>();

            // Add JWT Bearer Authentication
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n" +
                              "Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\n" +
                              "Example: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\"",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            // Group endpoints by version
            options.DocInclusionPredicate((docName, apiDesc) =>
            {
                if (apiDesc.ActionDescriptor is Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor controllerActionDesc)
                {
                    var apiExplorerSettings = controllerActionDesc.ControllerTypeInfo
                        .GetCustomAttributes(typeof(ApiExplorerSettingsAttribute), true)
                        .FirstOrDefault() as ApiExplorerSettingsAttribute;

                    // If controller has GroupName, match it with docName
                    if (apiExplorerSettings?.GroupName != null)
                    {
                        return apiExplorerSettings.GroupName == docName;
                    }

                    // Default to v1 for controllers without explicit GroupName
                    return docName == "v1";
                }

                return true;
            });
        });

        return services;
    }
    END OF COMMENTED OUT AddSwaggerConfiguration */

    /// <summary>
    /// Adds caching and session services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddCachingServices(this IServiceCollection services)
    {
        var serviceProvider = services.BuildServiceProvider();
        var cachingSettings = serviceProvider
            .GetRequiredService<IOptions<CachingSettings>>()
            .Value;

        if (!cachingSettings.Enabled)
        {
            return services;
        }

        // Add Memory Cache for response caching
        services.AddMemoryCache(options =>
        {
            options.SizeLimit = cachingSettings.CacheSizeLimit;
            options.CompactionPercentage = cachingSettings.CompactionPercentage;
        });

        // Add distributed memory cache for session storage (required by AddSession)
        services.AddDistributedMemoryCache();

        // Add Session with configurable timeout
        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(cachingSettings.SessionIdleTimeoutMinutes);
            options.Cookie.HttpOnly = cachingSettings.SessionCookieHttpOnly;
            options.Cookie.IsEssential = cachingSettings.SessionCookieIsEssential;
            options.Cookie.Name = cachingSettings.SessionCookieName;
            options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        });

        return services;
    }

    /// <summary>
    /// Adds CORS policies for the application.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(
                "AllowFrontend",
                policy =>
                {
                    var serviceProvider = services.BuildServiceProvider();
                    var corsSettings = serviceProvider
                        .GetRequiredService<IOptions<CorsSettings>>()
                        .Value;

                    var policyBuilder = policy.WithOrigins(corsSettings.AllowedOrigins);

                    if (corsSettings.AllowAnyMethod)
                    {
                        policyBuilder.AllowAnyMethod();
                    }

                    if (corsSettings.AllowAnyHeader)
                    {
                        policyBuilder.AllowAnyHeader();
                    }

                    if (corsSettings.AllowCredentials)
                    {
                        policyBuilder.AllowCredentials();
                    }

                    if (corsSettings.ExposedHeaders.Length > 0)
                    {
                        policyBuilder.WithExposedHeaders(corsSettings.ExposedHeaders);
                    }
                }
            );
        });

        return services;
    }

    #region Private Helper Methods

    /// <summary>
    /// Creates a rate limiter for comment voting operations.
    /// </summary>
    private static RateLimitPartition<string> CreateCommentVotingLimiter(HttpContext context)
    {
        string sessionId = "unknown";

        if (context.Request.Headers.TryGetValue("X-Session-Id", out var headerSessionId))
        {
            sessionId = headerSessionId.ToString();
        }
        else if (context.Request.Query.TryGetValue("sessionId", out var querySessionId))
        {
            sessionId = querySessionId.ToString();
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"vote:{sessionId}",
            factory: partition =>
                new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0,
                }
        );
    }

    /// <summary>
    /// Creates a rate limiter for copy operations.
    /// </summary>
    private static RateLimitPartition<string> CreateCopyOperationsLimiter(HttpContext context)
    {
        string ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"copy:{ipAddress}",
            factory: partition =>
                new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 30,
                    Window = TimeSpan.FromMinutes(1),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0,
                }
        );
    }

    /// <summary>
    /// Creates a rate limiter for flag submission operations.
    /// </summary>
    private static RateLimitPartition<string> CreateFlagSubmissionLimiter(HttpContext context)
    {
        string userId = context.User?.Identity?.Name ?? "anonymous";

        return RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: $"flag:{userId}",
            factory: partition =>
                new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromHours(1),
                    SegmentsPerWindow = 6,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0,
                }
        );
    }

    /// <summary>
    /// Creates a rate limiter for follow operations.
    /// Limit: 10 follows per minute per user.
    /// FEATURE_026: Public user profiles - Follow rate limiting.
    /// </summary>
    private static RateLimitPartition<string> CreateFollowLimiter(HttpContext context)
    {
        string userId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "anonymous";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"follow:{userId}",
            factory: partition =>
                new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0,
                }
        );
    }

    #endregion
}
