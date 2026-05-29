using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Prometheus;
using PromptVault.Api.Extensions;
using PromptVault.Api.Middleware;
using PromptVault.Api.Serialization;
using PromptVault.Infrastructure.Persistence;
// Phase 3: Task 3.5 - Re-enabled seed classes (Nov 4, 2025)
using PromptVault.Infrastructure.Persistence.Seed;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Formatting.Json;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.File(
        formatter: new JsonFormatter(),
        path: "logs/log-.json",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        fileSizeLimitBytes: 100_000_000
    )
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Add Serilog
    builder.Host.UseSerilog();

    // Add Problem Details support
    builder.Services.AddProblemDetails();

    // Register and validate configuration settings (must be first)
    builder.Services.AddConfigurationSettings(builder.Configuration);

    // Configure services using extension methods
    builder.Services.AddDatabaseServices(builder.Configuration, builder.Environment);
    builder.Services.AddCachingServices();
    builder.Services.AddAuthenticationServices();
    builder.Services.AddAuthorizationPolicies();
    builder.Services.AddBusinessServices();
    builder.Services.AddInfrastructureServices();
    builder.Services.AddRateLimitingPolicies();
    // Swashbuckle temporarily removed - incompatible with .NET 10.0 OpenApi 2.0.0
    // Story 02.02 will restore with Swashbuckle 9.x or adopt built-in OpenAPI permanently
    // builder.Services.AddSwaggerConfiguration();
    builder.Services.AddOpenApi(); // .NET 10.0 built-in OpenAPI
    builder.Services.AddCorsPolicy();

    // PERF-001: Add Response Compression (Brotli + Gzip)
    builder.Services.AddResponseCompression(options =>
    {
        // Enable for both HTTP and HTTPS
        options.EnableForHttps = true;

        // Add compression providers (Brotli preferred, Gzip fallback)
        options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
        options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();

        // Configure MIME types to compress
        options.MimeTypes = Microsoft.AspNetCore.ResponseCompression.ResponseCompressionDefaults.MimeTypes.Concat(new[]
        {
            "application/json",
            "application/json; charset=utf-8",
            "text/json",
            "application/problem+json"
        });
    });

    // Configure Brotli compression level
    builder.Services.Configure<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProviderOptions>(options =>
    {
        // Quality 4 = good balance of speed vs compression
        options.Level = System.IO.Compression.CompressionLevel.Optimal;
    });

    // Configure Gzip compression level
    builder.Services.Configure<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProviderOptions>(options =>
    {
        options.Level = System.IO.Compression.CompressionLevel.Optimal;
    });

    // Add SignalR for real-time updates (v1.5)
    builder.Services.AddSignalR();

    // FEATURE_027: Add CSRF protection (Nov 15, 2025)
    builder.Services.AddAntiforgery(options =>
    {
        options.HeaderName = "X-CSRF-TOKEN";
        options.Cookie.Name = "XSRF-TOKEN";
        options.Cookie.HttpOnly = false; // Allow JavaScript to read for SPA
        // Use SameAsRequest in development to allow HTTP, Always in production for HTTPS
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

    // PERF-006: Cache warmup service (Nov 14, 2025)
    builder.Services.AddHostedService<PromptVault.Api.Services.CacheWarmupService>();

    // Add Controllers with custom validation response and optimized JSON serialization
    builder
        .Services.AddControllers()
        .AddJsonOptions(options =>
        {
            // PERF-008: Use source generator context for AOT compilation (10-20% faster)
            // with fallback to reflection for anonymous types (until refactored)
            options.JsonSerializerOptions.TypeInfoResolver = System.Text.Json.Serialization.Metadata.JsonTypeInfoResolver.Combine(
                AppJsonSerializerContext.Default,
                new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver()
            );

            // Ignore null values to reduce payload size
            options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

            // CamelCase for JavaScript/TypeScript compatibility
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;

            // Production optimizations
            options.JsonSerializerOptions.WriteIndented = false;  // No pretty-print (smaller payload)
            options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;  // Flexible deserialization

            // Performance tuning
            options.JsonSerializerOptions.MaxDepth = 32;  // Prevent deep nesting attacks
            options.JsonSerializerOptions.DefaultBufferSize = 16 * 1024;  // 16KB buffer for better performance
        })
        .ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var problemDetails = new ValidationProblemDetails(context.ModelState)
                {
                    Type = "/errors/validation",
                    Title = "Validation Failed",
                    Status = StatusCodes.Status400BadRequest,
                    Instance = context.HttpContext.Request.Path,
                };

                return new BadRequestObjectResult(problemDetails);
            };
        });

    var app = builder.Build();

    // Validate authorization policies on startup (fail-fast for misconfigurations)
    using (var validationScope = app.Services.CreateScope())
    {
        var authOptions = validationScope.ServiceProvider.GetRequiredService<IOptions<AuthorizationOptions>>();
        var contentCreationPolicy = authOptions.Value.GetPolicy("ContentCreationAllowed");
        if (contentCreationPolicy == null || !contentCreationPolicy.Requirements.Any())
        {
            Log.Fatal("ContentCreationAllowed authorization policy is not properly configured. Application cannot start.");
            throw new InvalidOperationException("ContentCreationAllowed policy is missing or has no requirements. Check Program.cs authorization configuration.");
        }
        Log.Information("Authorization policy validation successful: ContentCreationAllowed policy configured with {RequirementCount} requirement(s)", contentCreationPolicy.Requirements.Count);
    }

    // Phase 3: Task 3.4 - Re-enabled migrations and seeding (Nov 4, 2025)
    // Initialize database with migrations (both development and production)
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<PromptVault.Infrastructure.Persistence.PromptVaultDbContext>();

        // Apply pending migrations (includes triggers and all schema changes)
        var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
        if (pendingMigrations.Any())
        {
            Log.Information(
                "Applying {Count} pending migrations: {Migrations}",
                pendingMigrations.Count(),
                string.Join(", ", pendingMigrations)
            );
            await dbContext.Database.MigrateAsync();
            Log.Information("Database migrations applied successfully");
        }
        else
        {
            Log.Information("Database is up to date (no pending migrations)");
        }

        // NOTE: One-time vote sync completed on Nov 6, 2025 - removed to avoid re-running
        // If you need to re-sync votes, uncomment the following lines:
        // Log.Information("Running one-time vote count synchronization...");
        // await SyncVoteCounts.ExecuteAsync(dbContext);

        // PRODUCTION SEEDS: Essential reference data (all environments)
        Log.Information("Seeding essential reference data...");
        
        // EPIC_03: Seed metadata configuration (Nov 24, 2025)
        await MetadataConfigSeeder.SeedAsync(scope.ServiceProvider);
        Log.Information("Metadata configuration seeded");

        // Seed feature flags (v1.5)
        await FeatureFlagSeeder.SeedAsync(scope.ServiceProvider);
        Log.Information("Feature flags seeded");

        // Seed site settings (v1.5 - data retention)
        await SiteSettingsSeeder.SeedAsync(scope.ServiceProvider);
        Log.Information("Site settings seeded");

        // FEATURE_026: Seed badges (all environments - Nov 12, 2025)
        var badgeSeeder = scope.ServiceProvider.GetRequiredService<PromptVault.Infrastructure.Seeders.BadgeSeeder>();
        await badgeSeeder.SeedAsync();
        Log.Information("Badge seeder completed");

        // Seed admin user (all environments) - only if configured
        var scopedConfig = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var adminEmail = scopedConfig["AdminSettings:InitialAdminEmail"];
        if (!string.IsNullOrWhiteSpace(adminEmail))
        {
            await AdminSeeder.SeedAsync(scope.ServiceProvider);
            Log.Information("Admin user seeder completed");
        }
        else
        {
            Log.Information("Admin seeding skipped - AdminSettings:InitialAdminEmail not configured");
        }

        // DEVELOPMENT-ONLY SEEDS: Sample data for testing
        if (app.Environment.IsDevelopment())
        {
            // Phase 3: Task 3.5 - Re-enabled seeding (Nov 4, 2025)
            // Seed with sample prompts if database is empty
            if (!await dbContext.Prompts.AnyAsync())
            {
                await SeedData.SeedAsync(scope.ServiceProvider);
                Log.Information("Development database seeded with sample prompts");
            }
            else
            {
                Log.Information("Database already contains prompts - skipping sample data seed");
            }
        }
    }

    // Configure middleware pipeline

    // PERF-001: Enable response compression (MUST BE FIRST - before any response writing)
    app.UseResponseCompression();

    // FEATURE_027: Security headers (Nov 15, 2025)
    app.UseSecurityHeaders();

    app.UseMiddleware<SessionMiddleware>();
    app.UseMiddleware<RequestLoggingMiddleware>();
    app.UseMiddleware<ErrorHandlingMiddleware>();

    // Phase 3: Task 3.7 - IP blocking middleware (Nov 7, 2025)
    app.UseIpBlocking();

    // FEATURE_027: Rate limiting middleware (Nov 15, 2025)
    app.UseMiddleware<RateLimitMiddleware>();

    // CS-41241: Re-enabled response caching with cache invalidation fix (Jan 30, 2026)
    app.UseMiddleware<ResponseCachingMiddleware>(); // Add response caching for GET requests

    // Built-in .NET 10.0 OpenAPI (replaces Swashbuckle temporarily)
    // Story 02.02 will restore Swashbuckle 9.x or adopt built-in OpenAPI permanently
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi(); // Serves OpenAPI JSON at /openapi/v1.json
        app.MapScalarApiReference(); // Modern UI at /scalar/v1
    }

    app.UseHttpsRedirection();
    app.UseCors("AllowFrontend");

    // FEATURE_026: Serve avatar images from wwwroot/avatars
    app.UseStaticFiles(new StaticFileOptions
    {
        OnPrepareResponse = ctx =>
        {
            var path = ctx.File.PhysicalPath;

            // Cache avatars for 1 week (avatars have unique timestamps in filename)
            if (path?.Contains("avatars") == true)
            {
                ctx.Context.Response.Headers.Append(
                    "Cache-Control",
                    "public,max-age=604800" // 7 days
                );
            }
        }
    });

    app.UseRouting();
    app.UseCookiePolicy();
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseSession(); // Enable session support (30-minute timeout, Feature 1.4)

    // Enable Prometheus metrics
    app.UseHttpMetrics();

    app.MapControllers();
    app.MapMetrics("/metrics"); // Prometheus endpoint

    // Map SignalR hub (v1.5 real-time updates)
    app.MapHub<PromptVault.Api.Hubs.JourneyHub>("/hubs/journey");

    Log.Information("Starting PromptVault API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Make Program accessible to integration tests (WebApplicationFactory requirement)
public partial class Program { }
