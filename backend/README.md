# PromptVault Backend API

**ASP.NET Core 10.0 REST API** - Enterprise-grade backend for the PromptVault platform, implementing Domain-Driven Design (DDD) with Clean Architecture principles.

[![.NET](https://img.shields.io/badge/.NET-10.0_LTS-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-14-239120?logo=csharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-14+-4169E1?logo=postgresql)](https://www.postgresql.org/)
[![Entity Framework](https://img.shields.io/badge/EF_Core-10.0-512BD4)](https://docs.microsoft.com/en-us/ef/core/)
[![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?logo=swagger)](https://swagger.io/)

---

## 🎯 Overview

PromptVault Backend is a production-ready REST API featuring:

✨ **Domain-Driven Design** - Clean architecture with DDD tactical patterns  
🏗️ **Clean Architecture** - Clear separation of concerns across 6 layers  
🔒 **Enterprise Security** - JWT authentication with role-based authorization  
📊 **PostgreSQL & SQLite** - Production-ready with development support  
🎨 **OpenAPI/Swagger** - Interactive API documentation  
⚡ **High Performance** - Optimized queries with EF Core  
🧪 **Well Tested** - Comprehensive unit and integration tests  
📝 **Audit Logging** - Complete audit trail for compliance  
🚀 **Scalable** - Designed for horizontal scaling

---

## 📋 Table of Contents

- [Architecture](#-architecture-ddd--clean-architecture)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [Key Features](#-key-features)
- [Getting Started](#-getting-started)
- [Development](#-development)
- [API Documentation](#-api-documentation)
- [Database](#-database-management)
- [Testing](#-testing)
- [Deployment](#-deployment)
- [Contributing](#-contributing)

---

## �️ Architecture: DDD & Clean Architecture

### Architecture Principles

The backend follows **Domain-Driven Design (DDD)** with **Clean Architecture**:

✅ **Domain-Centric** - Business logic lives in the domain layer  
✅ **Dependency Inversion** - Dependencies point inward toward domain  
✅ **Separation of Concerns** - Each layer has a single responsibility  
✅ **Testability** - Domain logic is framework-independent  
✅ **Maintainability** - Clear boundaries and explicit contracts

### Layer Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    PromptVault.Api                          │
│              (Presentation / Web API Layer)                 │
│   Controllers, Middleware, Auth, Configuration, DI Setup   │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                  PromptVault.Contracts                      │
│                   (API Contracts / DTOs)                    │
│        Request/Response Models, Validation Rules            │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                 PromptVault.Application                     │
│                  (Application Services)                     │
│    Commands, Queries, DTOs, Validators, Orchestration      │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                    PromptVault.Domain                       │
│                  (Domain Layer - Pure)                      │
│  Aggregates, Value Objects, Domain Events, Business Rules   │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                 PromptVault.Infrastructure                  │
│                 (Infrastructure Layer)                      │
│  DbContext, Repositories, EF Configurations, External APIs  │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                    PromptVault.Core                         │
│              (Shared Kernel / Cross-Cutting)                │
│         Interfaces, Constants, Exceptions, Validators       │
└─────────────────────────────────────────────────────────────┘
```

**See [Architecture Documentation](.github/instructions/promptvault-backend-architecture.instructions.md) for complete details.**

---

## 🆕 Recent Changes (October 2025)

### Admin Role-Based Access Control (RBAC)

- **Role Management**: Complete RBAC system with three roles
  - **Admin**: Full system access (user management, role assignment, moderation, audit logs)
  - **Moderator**: Content moderation access (hide/unhide prompts, moderation queue)
  - **User**: Standard user access (default role for all registered users)
- **AdminController** (`/api/v1/admin`) - Admin-only endpoints:
  - `GET /api/v1/admin/users` - List all users with roles and pagination
  - `GET /api/v1/admin/users/{userId}` - Get user details by ID
  - `POST /api/v1/admin/users/{userId}/roles` - Assign role to user
  - `DELETE /api/v1/admin/users/{userId}/roles/{roleName}` - Remove role from user
  - `GET /api/v1/admin/roles` - List all roles with user counts
  - Protected by `[Authorize(Roles = "Admin")]` attribute
- **ModerationController** (`/api/v1/admin/moderation`) - Admin/Moderator endpoints:
  - `GET /api/v1/admin/moderation/queue` - Get moderation queue with filtering (status, search, pagination)
  - `POST /api/v1/admin/prompts/{id}/hide` - Hide prompt with reason (min 10 chars)
  - `POST /api/v1/admin/prompts/{id}/unhide` - Unhide prompt
  - Protected by `[Authorize(Roles = "Admin,Moderator")]` attribute
- **Last Admin Prevention**: System prevents removal of Admin role from last administrator
- **JWT Role Claims**: Access tokens include role claims for client-side authorization
- **Audit Logging**: All role changes and moderation actions logged to AuditEvents table
- **Initial Admin Seeding**: Creates default admin user from `AdminSettings:InitialAdminEmail` and `AdminSettings:InitialAdminPassword` configuration on first startup

### Content Moderation System (November 2025)

- **Flag Submission** - Users can report inappropriate content
  - `POST /api/v1/flags/prompts/{promptId}` - Flag a prompt for review
  - `POST /api/v1/flags/comments/{commentId}` - Flag a comment for review
  - Rate limiting: 10 flags per hour per user
  - Duplicate flag prevention (one flag per user per content item)
  - Self-flagging prevention (users cannot flag their own content)
  - Supported reasons: Spam, OffensiveLanguage, Misinformation, InappropriateContent, Other
- **Admin Moderation Queue** - Review and manage flagged content
  - `GET /admin/moderation/queue` - Get paginated queue with filtering by status, reason, content type
  - `PUT /admin/moderation/flags/{flagId}/review` - Resolve or dismiss flags
  - `GET /admin/moderation/analytics` - View platform health metrics and trends
  - Cursor-based pagination for efficient large dataset handling
  - Status workflow: pending → resolved/dismissed/content_deleted
- **Content Hiding** - Hide inappropriate content from public view
  - `POST /admin/moderation/prompts/{id}/hide` - Hide prompt with reason
  - `POST /admin/moderation/prompts/{id}/unhide` - Restore hidden prompt
  - `POST /admin/moderation/comments/{id}/hide` - Hide comment with reason
  - `POST /admin/moderation/comments/{id}/unhide` - Restore hidden comment
  - Hidden content filtered from all public endpoints (authors and admins can still view)
  - Authors see red alert badge on their hidden content with reason and appeal links
- **Analytics Dashboard** - Monitor moderation activity
  - Real-time metrics: total flags, pending/resolved/dismissed counts, resolution rate
  - Interactive charts: flag submission trends, reason distribution, moderator performance
  - Date range filtering: presets (7/30/90 days) or custom ranges
  - Moderator performance tracking: review times, action counts
- **Audit Logging** - Complete audit trail for compliance
  - All moderation actions logged to AuditEvents table
  - Captures: who, what, when, and why for every action
  - Searchable audit logs in admin panel
- **Authorization** - Role-based access control
  - Moderators: Can review flags and hide/unhide content
  - Admins: Full moderation access + user management
  - Protected by `[Authorize(Roles = "Admin,Moderator")]` attribute

### Prompt Copy Counter

- **Copy Tracking**: New endpoint to track prompt copying
  - `POST /api/v1/prompts/{id}/copy` - Atomic increment of copy count
  - Rate limiting: 30 copies per minute per IP address
  - `CopyCount` property added to all prompt responses
  - Prometheus metrics for copy operations and latency
  - Database index on `CopyCount` for efficient sorting

### Database Configuration

- **File-Based SQLite**: Development now uses persistent file-based SQLite database (`promptvault.db`)
  - Data persists across API restarts
  - Conditional seeding (only when database is empty)
  - Location: `backend/PromptVault.Api/promptvault.db`
  - Reset: Delete `promptvault.db*` files and restart

### Cache Invalidation

- **Automatic Cache Invalidation**: All mutation operations now properly invalidate caches
  - `CommentsController.CreateComment` - Invalidates prompt and comment caches
  - `VotesController.SubmitVote` - Invalidates prompt caches after voting
  - `VotesController.SubmitRating` - Invalidates prompt caches after rating
  - Cache keys invalidated: prompt details, comments, versions, and prompt lists

### API Enhancements

- **Comment Count**: `PromptListItemResponse` now includes `CommentCount` property
  - Displayed in prompt list views
  - Calculated via `p.Comments.Count` in EF Core projections
- **Search Compatibility**: Replaced PostgreSQL-specific `ILike()` with database-agnostic `Like()` + `.ToLower()`
- **Required Email**: Comments now require a valid email address (enhanced validation)

### Performance & Caching

- **Response Caching Middleware**: Configurable cache durations
  - Comments: 2 minutes
  - Individual Prompts: 10 minutes
  - Prompt Lists: 5 minutes
  - Version History: 30 minutes
- **Cache Headers**: `X-Cache: HIT` or `X-Cache: MISS` for debugging
- **Cache Control**: `Cache-Control` headers with appropriate `max-age`

See [../CHANGELOG.md](../CHANGELOG.md) for complete version history.

---

## 🛠️ Tech Stack

| Category              | Technologies                                                              |
| --------------------- | ------------------------------------------------------------------------- |
| **Framework**         | .NET 8.0 (LTS), ASP.NET Core 8.0, C# 12                                   |
| **Data Access**       | Entity Framework Core 8.0, LINQ, Repository Pattern                       |
| **Databases**         | PostgreSQL 14+ (Production), SQLite (Development)                         |
| **Authentication**    | JWT Bearer Tokens, ASP.NET Core Identity, Role-Based Authorization (RBAC) |
| **API Documentation** | Swashbuckle (Swagger/OpenAPI 3.0), ReDoc                                  |
| **Validation**        | FluentValidation, Data Annotations                                        |
| **Logging**           | Serilog (Structured Logging), Seq (Log Aggregation)                       |
| **Testing**           | xUnit, Moq, FluentAssertions, TestContainers                              |
| **Performance**       | Response Caching, EF Core Query Optimization, Async/Await                 |
| **Resilience**        | Polly (Retry, Circuit Breaker, Timeout)                                   |
| **Monitoring**        | Application Insights (optional), Health Checks                            |

---

## 📁 Project Structure

### Six-Layer DDD Architecture

```
backend/
│
├── PromptVault.Api/                      # 🌐 Presentation Layer (Web API)
│   ├── Controllers/                      #    REST API endpoints
│   │   ├── PromptsController.cs          #    CRUD for prompts
│   │   ├── CommentsController.cs         #    Comment management
│   │   ├── VotesController.cs            #    Voting & ratings
│   │   ├── PromptVersionsController.cs   #    Version history
│   │   ├── BookmarksController.cs        #    User bookmarks
│   │   ├── OwnershipController.cs        #    Ownership claims
│   │   ├── FlagsController.cs            #    Content flagging
│   │   ├── AuthController.cs             #    Authentication
│   │   ├── AdminController.cs            #    Admin: user/role management
│   │   └── ModerationController.cs       #    Admin: moderation queue
│   │
│   ├── Middleware/                       #    HTTP pipeline middleware
│   │   ├── SessionMiddleware.cs          #    Session tracking
│   │   ├── ExceptionHandlingMiddleware.cs #   Global error handling
│   │   └── RequestLoggingMiddleware.cs   #    Request/response logging
│   │
│   ├── Authorization/                    #    Custom authorization policies
│   │   ├── PromptOwnershipHandler.cs     #    Resource-based authorization
│   │   └── ModerationPolicyHandler.cs    #    Moderator role checks
│   │
│   ├── Extensions/                       #    Service registration extensions
│   │   ├── ServiceCollectionExtensions.cs #   DI configuration
│   │   └── ApplicationBuilderExtensions.cs #  Middleware pipeline setup
│   │
│   ├── Configuration/                    #    App configuration
│   │   ├── JwtSettings.cs                #    JWT configuration
│   │   ├── AdminSettings.cs              #    Admin user settings
│   │   └── CacheSettings.cs              #    Cache duration settings
│   │
│   ├── Swagger/                          #    API documentation config
│   │   └── SwaggerConfiguration.cs       #    Swagger generation options
│   │
│   ├── Program.cs                        #    Application entry point
│   ├── appsettings.json                  #    Configuration
│   ├── appsettings.Development.json      #    Dev-specific settings
│   └── appsettings.Production.json       #    Production settings
│
├── PromptVault.Contracts/                # 📄 API Contracts (DTOs)
│   ├── Prompts/                          #    Prompt request/response models
│   │   ├── CreatePromptRequest.cs
│   │   ├── UpdatePromptRequest.cs
│   │   ├── PromptResponse.cs
│   │   └── PromptListItemResponse.cs
│   ├── Comments/                         #    Comment DTOs
│   ├── Auth/                             #    Auth DTOs (login, register, tokens)
│   ├── Admin/                            #    Admin DTOs (users, roles)
│   ├── Moderation/                       #    Moderation DTOs (flags, actions)
│   ├── Bookmarks/                        #    Bookmark DTOs
│   ├── Ownership/                        #    Ownership claim DTOs
│   ├── Ratings/                          #    Rating DTOs
│   ├── Voting/                           #    Vote DTOs
│   ├── Versioning/                       #    Version DTOs
│   └── Common/                           #    Shared DTOs (PagedResult, ErrorResponse)
│
├── PromptVault.Application/              # 🎯 Application Layer (Use Cases)
│   ├── Services/                         #    Application services (orchestration)
│   │   ├── PromptService.cs              #    Prompt business logic
│   │   ├── CommentService.cs             #    Comment operations
│   │   ├── VoteService.cs                #    Voting logic
│   │   ├── AuthService.cs                #    Authentication logic
│   │   ├── AdminService.cs               #    Admin operations
│   │   ├── ModerationService.cs          #    Moderation workflow
│   │   ├── BookmarkService.cs            #    Bookmark management
│   │   └── OwnershipService.cs           #    Ownership claim processing
│   │
│   ├── Commands/                         #    Command handlers (CQRS)
│   │   ├── CreatePromptCommand.cs
│   │   ├── UpdatePromptCommand.cs
│   │   └── DeletePromptCommand.cs
│   │
│   ├── Queries/                          #    Query handlers (CQRS)
│   │   ├── GetPromptByIdQuery.cs
│   │   ├── GetPromptsQuery.cs
│   │   └── SearchPromptsQuery.cs
│   │
│   ├── Validators/                       #    FluentValidation validators
│   │   ├── CreatePromptRequestValidator.cs
│   │   └── UpdatePromptRequestValidator.cs
│   │
│   ├── Mappings/                         #    DTO ↔ Entity mappings
│   │   └── AutoMapperProfile.cs
│   │
│   └── Interfaces/                       #    Service contracts
│       ├── IPromptService.cs
│       ├── IAuthService.cs
│       └── IModerationService.cs
│
├── PromptVault.Domain/                   # 🏛️ Domain Layer (Business Logic)
│   ├── Aggregates/                       #    DDD Aggregates
│   │   ├── PromptAggregate/              #    Prompt aggregate root
│   │   │   ├── Prompt.cs                 #    Aggregate root
│   │   │   ├── PromptMetadata.cs         #    Value object
│   │   │   ├── PromptVersion.cs          #    Entity
│   │   │   └── PromptStatistics.cs       #    Value object
│   │   │
│   │   ├── UserAggregate/                #    User aggregate
│   │   │   ├── User.cs                   #    Aggregate root
│   │   │   ├── UserRole.cs               #    Value object (Admin/Moderator/User)
│   │   │   └── RefreshToken.cs           #    Entity
│   │   │
│   │   └── ModerationAggregate/          #    Moderation aggregate
│   │       ├── Flag.cs                   #    Aggregate root
│   │       └── ModerationAction.cs       #    Entity
│   │
│   ├── Events/                           #    Domain events
│   │   ├── PromptCreatedEvent.cs
│   │   ├── PromptPublishedEvent.cs
│   │   └── PromptHiddenEvent.cs
│   │
│   ├── Common/                           #    Base classes
│   │   ├── Entity.cs                     #    Base entity class
│   │   ├── AggregateRoot.cs              #    Aggregate root base
│   │   └── ValueObject.cs                #    Value object base
│   │
│   └── Exceptions/                       #    Domain exceptions
│       ├── PromptNotFoundException.cs
│       └── UnauthorizedAccessException.cs
│
├── PromptVault.Infrastructure/           # 🔧 Infrastructure Layer (Data & External Services)
│   ├── Data/                             #    Database implementation
│   │   ├── PromptVaultDbContext.cs       #    EF Core DbContext
│   │   ├── DatabaseInitializer.cs        #    Seed data & initial admin
│   │   │
│   │   ├── Configurations/               #    EF Core entity configurations
│   │   │   ├── PromptConfiguration.cs
│   │   │   ├── CommentConfiguration.cs
│   │   │   ├── UserConfiguration.cs
│   │   │   └── FlagConfiguration.cs
│   │   │
│   │   ├── Repositories/                 #    Repository implementations
│   │   │   ├── PromptRepository.cs
│   │   │   ├── UserRepository.cs
│   │   │   └── FlagRepository.cs
│   │   │
│   │   └── Migrations/                   #    EF Core migrations
│   │       └── 20241105_InitialCreate.cs
│   │
│   ├── Identity/                         #    ASP.NET Core Identity setup
│   │   └── ApplicationUser.cs            #    Identity user entity
│   │
│   ├── Caching/                          #    Cache implementations
│   │   └── ResponseCacheService.cs       #    In-memory caching
│   │
│   └── ExternalServices/                 #    Third-party integrations
│       └── EmailService.cs               #    Email notifications
│
├── PromptVault.Core/                     # ⚙️ Shared Kernel (Cross-Cutting Concerns)
│   ├── Interfaces/                       #    Core abstractions
│   │   ├── IRepository.cs                #    Generic repository interface
│   │   ├── IUnitOfWork.cs                #    Unit of Work pattern
│   │   └── ICurrentUserService.cs        #    Current user accessor
│   │
│   ├── Constants/                        #    Application constants
│   │   ├── Roles.cs                      #    Role constants (Admin, Moderator, User)
│   │   └── CacheKeys.cs                  #    Cache key templates
│   │
│   ├── Exceptions/                       #    Framework exceptions
│   │   ├── ValidationException.cs
│   │   └── NotFoundException.cs
│   │
│   └── Validators/                       #    Reusable validators
│       └── EmailValidator.cs             #    Email format validation
│
├── PromptVault.Tests/                    # 🧪 Test Projects
│   ├── UnitTests/                        #    Unit tests
│   │   ├── Domain/                       #    Domain logic tests
│   │   ├── Application/                  #    Service tests
│   │   └── Api/                          #    Controller tests
│   │
│   ├── IntegrationTests/                 #    Integration tests
│   │   ├── Controllers/                  #    API endpoint tests
│   │   └── Database/                     #    Repository tests
│   │
│   └── TestUtilities/                    #    Test helpers
│       ├── TestDataBuilder.cs            #    Test data factory
│       └── WebApplicationFactory.cs      #    Integration test factory
│
├── deployment/                           # 🚀 Deployment & Scripts
│   ├── scripts/                          #    Database migration scripts
│   │   ├── migrate-up.sql
│   │   └── rollback.sql
│   ├── apply-migrations.sh               #    Migration runner
│   └── README.md                         #    Deployment guide
│
├── PromptVault.sln                       # 📦 Solution file
├── reset-database.sh                     # 🔄 Database reset script
└── README.md                             # 📖 This file
```

**See [Architecture Instructions](.github/instructions/promptvault-backend-architecture.instructions.md) for complete DDD patterns and conventions.**

---

## ✨ Key Features & Capabilities

### 🔐 Authentication & Authorization

| Feature                      | Description                                     | Endpoints                                        |
| ---------------------------- | ----------------------------------------------- | ------------------------------------------------ |
| **JWT Authentication**       | Secure token-based auth with refresh tokens     | `POST /api/v1/auth/login`, `/refresh`, `/logout` |
| **User Registration**        | Email-based registration with validation        | `POST /api/v1/auth/register`                     |
| **Role-Based Authorization** | Three-tier role system (Admin/Moderator/User)   | Protected by `[Authorize(Roles = "...")]`        |
| **Resource Ownership**       | Users can only edit/delete their own content    | Policy-based authorization handlers              |
| **Initial Admin Seeding**    | Auto-creates admin from config on first startup | `AdminSettings:InitialAdminEmail/Password`       |
| **Last Admin Protection**    | Prevents removing Admin role from last admin    | Built-in safeguard                               |

### 📝 Prompt Management

| Feature             | Description                                                          | Implementation                            |
| ------------------- | -------------------------------------------------------------------- | ----------------------------------------- |
| **CRUD Operations** | Create, read, update, delete prompts                                 | `PromptsController`                       |
| **Advanced Search** | Multi-field search with filters (tags, AI model, language, category) | `GET /api/v1/prompts?search=...&tags=...` |
| **Pagination**      | Cursor-based pagination for large datasets                           | `?pageNumber=1&pageSize=10`               |
| **Sorting**         | Sort by created date, upvotes, ratings, copy count                   | `?sortBy=upvotes&sortOrder=desc`          |
| **Versioning**      | Complete version history with diff tracking                          | `PromptVersionsController`                |
| **Copy Tracking**   | Atomic counter for prompt copies                                     | `POST /api/v1/prompts/{id}/copy`          |
| **Bookmarks**       | Users can bookmark prompts for later                                 | `BookmarksController`                     |
| **Statistics**      | View count, copy count, upvotes, average rating                      | Calculated in projections                 |

### 💬 Community Engagement

| Feature               | Description                                     | Endpoints                            |
| --------------------- | ----------------------------------------------- | ------------------------------------ |
| **Threaded Comments** | Nested comments with parent-child relationships | `POST /api/v1/comments`              |
| **Comment Voting**    | Upvote/downvote comments                        | `POST /api/v1/comments/{id}/vote`    |
| **Star Ratings**      | 1-5 star ratings on prompts                     | `POST /api/v1/prompts/{id}/rate`     |
| **Prompt Voting**     | Upvote/downvote prompts                         | `POST /api/v1/prompts/{id}/vote`     |
| **Comment Count**     | Display total comments per prompt               | Included in `PromptListItemResponse` |

### 🛡️ Content Moderation

| Feature                  | Description                                                | Access                                                   |
| ------------------------ | ---------------------------------------------------------- | -------------------------------------------------------- |
| **Flag Submission**      | Users report inappropriate content (spam, offensive, etc.) | `POST /api/v1/flags/prompts/{id}`                        |
| **Moderation Queue**     | Review pending flags with filtering                        | `GET /api/v1/admin/moderation/queue` (Admin/Moderator)   |
| **Content Hiding**       | Hide prompts/comments from public view                     | `POST /api/v1/admin/prompts/{id}/hide` (Admin/Moderator) |
| **Flag Analytics**       | Track flag trends, resolution rates                        | `GET /api/v1/admin/moderation/analytics` (Admin)         |
| **Rate Limiting**        | 10 flags/hour per user                                     | Prevents abuse                                           |
| **Duplicate Prevention** | One flag per user per content item                         | Database constraint                                      |
| **Audit Trail**          | All moderation actions logged                              | `AuditEvents` table                                      |

### 👑 Admin & Moderation

| Feature                | Description                         | Access                                        |
| ---------------------- | ----------------------------------- | --------------------------------------------- |
| **User Management**    | List, view, manage users            | `GET /api/v1/admin/users` (Admin)             |
| **Role Assignment**    | Assign/remove Admin/Moderator roles | `POST /api/v1/admin/users/{id}/roles` (Admin) |
| **Role Listing**       | View all roles with user counts     | `GET /api/v1/admin/roles` (Admin)             |
| **Moderation Actions** | Hide/unhide prompts & comments      | `ModerationController` (Admin/Moderator)      |
| **Audit Logs**         | Complete audit trail for compliance | Database logging                              |

### 🔧 Technical Features

| Feature                   | Description                                         | Implementation                         |
| ------------------------- | --------------------------------------------------- | -------------------------------------- |
| **Response Compression**  | Automatic Brotli/Gzip compression for API responses | PERF-001: 70-80% bandwidth reduction   |
| **Response Caching**      | HTTP caching for improved performance               | Middleware with configurable durations |
| **Cache Invalidation**    | Auto-invalidate on mutations                        | Service-level cache clearing           |
| **Structured Logging**    | Serilog with structured JSON logs                   | Request/response logging               |
| **Global Error Handling** | Centralized exception handling                      | `ExceptionHandlingMiddleware`          |
| **Health Checks**         | Database connectivity checks                        | `/health` endpoint                     |
| **Swagger UI**            | Interactive API documentation                       | `/swagger`                             |
| **OpenAPI Spec**          | Machine-readable API specification                  | `/swagger/v1/swagger.json`             |
| **CORS Support**          | Configurable cross-origin policies                  | `Cors:AllowedOrigins`                  |

### 📊 Database Features

| Feature              | Description                                | Implementation                    |
| -------------------- | ------------------------------------------ | --------------------------------- |
| **Multi-Database**   | SQLite (dev), PostgreSQL (prod)            | EF Core provider switching        |
| **Migrations**       | Code-first database migrations             | EF Core Migrations                |
| **Seed Data**        | Conditional seeding (only when empty)      | `DatabaseInitializer`             |
| **Indexes**          | Optimized queries with strategic indexes   | On `CopyCount`, `CreatedAt`, etc. |
| **Soft Deletes**     | Mark as hidden instead of hard delete      | `IsHidden` flags                  |
| **Audit Timestamps** | `CreatedAt`, `UpdatedAt`, `LastModifiedAt` | Automatic tracking                |

---

## 🆕 Recent Updates & Changes

### October 2025: Admin RBAC System

- ✅ Three-tier role system (Admin/Moderator/User)
- ✅ `AdminController` for user/role management
- ✅ JWT role claims for client-side authorization
- ✅ Last admin protection mechanism
- ✅ Initial admin auto-seeding from configuration

### November 2025: Content Moderation

- ✅ Flag submission for prompts and comments
- ✅ Moderation queue with filtering and pagination
- ✅ Content hiding/unhiding with reasons
- ✅ Flag analytics dashboard
- ✅ Rate limiting and duplicate prevention
- ✅ Complete audit trail

### November 2025: Performance Optimization (PERF-001, PERF-002)

- ✅ Response compression with Brotli and Gzip (81.5% bandwidth reduction)
- ✅ Automatic content negotiation based on client support
- ✅ Optimal compression level balancing speed vs size
- ✅ Database performance indexes on frequently queried columns
- ✅ 13 strategic indexes added (Prompts, Votes, Ratings, Flags, UserSuspensions)
- ✅ Expected 80-90% improvement in query performance

### Recent Enhancements

- ✅ Prompt copy counter with rate limiting
- ✅ File-based SQLite for persistent development data
- ✅ Automatic cache invalidation on mutations
- ✅ Comment count in prompt list responses
- ✅ Database-agnostic search (replaced `ILike` with `Like().ToLower()`)
- ✅ Required email validation for comments
- ✅ Response caching middleware with configurable durations

**See [CHANGELOG.md](../CHANGELOG.md) for complete version history.**

---

## 🚀 Getting Started

### Prerequisites

| Requirement    | Version                   | Purpose                        |
| -------------- | ------------------------- | ------------------------------ |
| **.NET SDK**   | 8.0+                      | Application runtime            |
| **PostgreSQL** | 14+                       | Production database (optional) |
| **SQLite**     | Bundled                   | Development database           |
| **IDE**        | VS 2022 / VS Code / Rider | Development environment        |

### Quick Start

1. **Clone the repository**:

   ```bash
   git clone https://github.com/jigiman/prompt-forge-devs.git
   cd prompt-forge-devs/backend
   ```

2. **Restore dependencies**:

   ```bash
   dotnet restore
   ```

3. **Build the solution**:

   ```bash
   dotnet build
   ```

4. **Run database migrations** (creates SQLite database):

   ```bash
   cd PromptVault.Api
   dotnet ef database update
   ```

5. **Start the API**:

   ```bash
   dotnet run --project PromptVault.Api
   ```

6. **Access Swagger UI**:
   - Open browser: `https://localhost:5001/swagger`
   - Try out endpoints interactively

### Verify Installation

```bash
# Check .NET version
dotnet --version  # Should be 8.0.x

# Run tests
dotnet test

# Check database file created
ls PromptVault.Api/promptvault.db
```

---

## ⚙️ Configuration

### appsettings.Development.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=promptvault.db",
    "PostgreSqlConnection": "Host=localhost;Database=promptvault;Username=postgres;Password=yourpassword"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-jwt-key-min-32-chars",
    "Issuer": "PromptVaultApi",
    "Audience": "PromptVaultClient",
    "ExpiryMinutes": 60,
    "RefreshTokenExpiryDays": 7
  },
  "AdminSettings": {
    "InitialAdminEmail": "admin@promptvault.com",
    "InitialAdminPassword": "Admin@123"
  },
  "CacheSettings": {
    "PromptDetailsCacheDuration": 600,
    "PromptListCacheDuration": 300,
    "CommentsCacheDuration": 120
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173", "http://localhost:8080"]
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

### Key Configuration Options

| Setting                              | Description                        | Default                      |
| ------------------------------------ | ---------------------------------- | ---------------------------- |
| `DefaultConnection`                  | SQLite connection string           | `Data Source=promptvault.db` |
| `PostgreSqlConnection`               | PostgreSQL connection (production) | See example above            |
| `JwtSettings:SecretKey`              | JWT signing key (min 32 chars)     | **Required**                 |
| `JwtSettings:ExpiryMinutes`          | Access token lifespan              | 60 minutes                   |
| `JwtSettings:RefreshTokenExpiryDays` | Refresh token lifespan             | 7 days                       |
| `AdminSettings:InitialAdminEmail`    | Admin email for auto-seeding       | **Required**                 |
| `AdminSettings:InitialAdminPassword` | Admin password for auto-seeding    | **Required**                 |
| `Cors:AllowedOrigins`                | CORS allowed origins               | `http://localhost:8080`      |

---

## 💾 Database Management

### SQLite (Development) - Recommended for Local

SQLite is used by default with **file-based persistent storage**.

```bash
cd PromptVault.Api

# First run - database is automatically created
dotnet run

# Database file: promptvault.db (persists across restarts)
# Sample data is seeded automatically if database is empty
```

**Database Files:**

- `promptvault.db` - Main database file
- `promptvault.db-shm` - Shared memory file (WAL mode)
- `promptvault.db-wal` - Write-Ahead Log file (WAL mode)

**Reset Database:**

```bash
# Delete database files
rm promptvault.db*

# Restart API - fresh database with seed data
dotnet run
```

**Or use the reset script:**

```bash
./reset-database.sh
```

**Database Location:** `backend/PromptVault.Api/promptvault.db` (ignored by git)

### PostgreSQL (Production)

1. **Install PostgreSQL** 14+

2. **Create database**:

   ```sql
   CREATE DATABASE promptvault;
   CREATE USER promptvault_user WITH PASSWORD 'your_secure_password';
   GRANT ALL PRIVILEGES ON DATABASE promptvault TO promptvault_user;
   ```

3. **Update connection string** in `appsettings.Production.json`:

   ```json
   {
     "ConnectionStrings": {
       "PostgreSqlConnection": "Host=localhost;Database=promptvault;Username=promptvault_user;Password=your_secure_password"
     }
   }
   ```

4. **Apply migrations**:
   ```bash
   cd PromptVault.Api
   dotnet ef database update --connection "Host=localhost;Database=promptvault;Username=promptvault_user;Password=your_secure_password"
   ```

### Migration Commands

```bash
# Create a new migration
dotnet ef migrations add MigrationName --project PromptVault.Infrastructure --startup-project PromptVault.Api

# Apply migrations
dotnet ef database update --project PromptVault.Infrastructure --startup-project PromptVault.Api

# Rollback last migration
dotnet ef database update PreviousMigrationName --project PromptVault.Infrastructure --startup-project PromptVault.Api

# Remove last migration (if not applied)
dotnet ef migrations remove --project PromptVault.Infrastructure --startup-project PromptVault.Api

# Generate SQL script
dotnet ef migrations script --project PromptVault.Infrastructure --startup-project PromptVault.Api --output migration.sql
```

---

## 🏃 Development Workflow

### Running the API

```bash
# Development mode (with hot reload)
dotnet watch run --project PromptVault.Api

# Production mode
dotnet run --project PromptVault.Api --configuration Release

# Specific port
dotnet run --project PromptVault.Api --urls "https://localhost:5001;http://localhost:5000"
```

### API Endpoints

Once running, access:

- **Swagger UI**: `https://localhost:5001/swagger`
- **OpenAPI JSON**: `https://localhost:5001/swagger/v1/swagger.json`
- **Health Check**: `https://localhost:5001/health`

### Default Admin Credentials

On first startup, an admin user is auto-created:

- **Email**: From `AdminSettings:InitialAdminEmail` (default: `admin@promptvault.com`)
- **Password**: From `AdminSettings:InitialAdminPassword` (default: `Admin@123`)

**⚠️ Change these in production!**

### Common Development Tasks

```bash
# Format code
dotnet format

# Run all tests
dotnet test

# Run tests with coverage
dotnet test /p:CollectCoverage=true /p:CoverageReportsDirectory=./coverage

# Build for production
dotnet publish PromptVault.Api -c Release -o ./publish

# Clean build artifacts
dotnet clean
rm -rf bin obj
```

---

## 📚 API Documentation

### Swagger UI (Interactive)

Navigate to `https://localhost:5001/swagger` for:

- 📖 Complete API reference
- 🧪 Try out endpoints directly
- 📝 Request/response examples
- 🔐 JWT authentication support

### Key Endpoint Groups

| Group          | Base Path                  | Description                        |
| -------------- | -------------------------- | ---------------------------------- |
| **Auth**       | `/api/v1/auth`             | Login, register, refresh tokens    |
| **Prompts**    | `/api/v1/prompts`          | CRUD, search, sort, filter prompts |
| **Comments**   | `/api/v1/comments`         | Threaded comments, voting          |
| **Votes**      | `/api/v1/votes`            | Upvote/downvote prompts            |
| **Ratings**    | `/api/v1/ratings`          | 1-5 star ratings                   |
| **Versions**   | `/api/v1/versions`         | Prompt version history             |
| **Bookmarks**  | `/api/v1/bookmarks`        | Save prompts for later             |
| **Ownership**  | `/api/v1/ownership`        | Claim prompt ownership             |
| **Flags**      | `/api/v1/flags`            | Report inappropriate content       |
| **Admin**      | `/api/v1/admin`            | User/role management (Admin only)  |
| **Moderation** | `/api/v1/admin/moderation` | Moderation queue (Admin/Moderator) |

### Example Requests

**Create a prompt:**

```bash
curl -X POST https://localhost:5001/api/v1/prompts \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Code Review Assistant",
    "description": "Prompt for AI code reviews",
    "content": "Review this code for best practices...",
    "tags": ["code-review", "quality"],
    "targetAiModel": "GPT-4",
    "category": "development"
  }'
```

**Search prompts:**

```bash
curl "https://localhost:5001/api/v1/prompts?search=code&tags=review&sortBy=upvotes&sortOrder=desc"
```

**Flag inappropriate content:**

```bash
curl -X POST https://localhost:5001/api/v1/flags/prompts/123 \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "reason": "Spam",
    "details": "This is clearly spam content"
  }'
```

---

## 🧪 Testing

### Run All Tests

```bash
# All tests
dotnet test

# With detailed output
dotnet test --verbosity normal

# Specific project
dotnet test PromptVault.Tests/PromptVault.Tests.csproj
```

### Test Structure

```
PromptVault.Tests/
├── UnitTests/
│   ├── Domain/              # Domain logic tests
│   ├── Application/         # Service layer tests
│   └── Api/                 # Controller tests
├── IntegrationTests/
│   ├── Controllers/         # End-to-end API tests
│   └── Database/            # Repository tests
└── TestUtilities/
    ├── TestDataBuilder.cs   # Test data factory
    └── WebApplicationFactory.cs
```

### Writing Tests

**Example: Controller Test**

```csharp
[Fact]
public async Task GetPrompt_ReturnsPrompt_WhenExists()
{
    // Arrange
    var promptId = Guid.NewGuid();
    _mockService.Setup(s => s.GetPromptByIdAsync(promptId))
        .ReturnsAsync(new PromptResponse { Id = promptId });

    // Act
    var result = await _controller.GetPrompt(promptId);

    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result);
    var prompt = Assert.IsType<PromptResponse>(okResult.Value);
    Assert.Equal(promptId, prompt.Id);
}
```

### Code Coverage

```bash
# Generate coverage report
dotnet test /p:CollectCoverage=true /p:CoverageReportsDirectory=./coverage /p:CoverageOutput=./coverage/coverage.cobertura.xml

# View HTML report (requires ReportGenerator)
reportgenerator -reports:coverage/coverage.cobertura.xml -targetdir:coverage/report
```

---

## 🚀 Deployment

### Docker Deployment

```bash
# Build image
docker build -t promptvault-api:latest .

# Run container
docker run -d -p 5000:80 \
  -e ConnectionStrings__PostgreSqlConnection="Host=db;Database=promptvault;Username=user;Password=pass" \
  -e JwtSettings__SecretKey="your-secret-key" \
  promptvault-api:latest
```

### Production Checklist

- [ ] Update `appsettings.Production.json` with production settings
- [ ] Change default admin password
- [ ] Configure PostgreSQL connection string
- [ ] Set strong JWT secret key (min 32 chars)
- [ ] Configure CORS allowed origins
- [ ] Enable HTTPS/TLS
- [ ] Set up log aggregation (Seq/ELK)
- [ ] Configure health check monitoring
- [ ] Apply database migrations
- [ ] Test all critical endpoints
- [ ] Set up automated backups
- [ ] Configure rate limiting
- [ ] Review security headers

### Environment Variables

```bash
# Required
export ConnectionStrings__PostgreSqlConnection="Host=...;Database=...;Username=...;Password=..."
export JwtSettings__SecretKey="your-super-secret-key-at-least-32-characters"

# Optional
export AdminSettings__InitialAdminEmail="admin@yourdomain.com"
export AdminSettings__InitialAdminPassword="YourSecurePassword"
export Cors__AllowedOrigins__0="https://yourdomain.com"
```

### Database Migration Script

```bash
# Use deployment script
cd deployment
./apply-migrations.sh "Host=prod;Database=promptvault;Username=user;Password=pass"
```

---

## 🤝 Contributing

### Development Guidelines

1. **Follow DDD Principles**

   - Keep domain logic in `PromptVault.Domain`
   - Use aggregate roots for consistency boundaries
   - Domain events for cross-aggregate communication

2. **Naming Conventions**

   - Controllers: `{Resource}Controller.cs` (e.g., `PromptsController`)
   - Services: `{Resource}Service.cs` / `I{Resource}Service.cs`
   - DTOs: `{Resource}{Action}Request/Response.cs`
   - Entities: PascalCase singular nouns

3. **Code Style**

   - Follow Microsoft C# coding conventions
   - Use `dotnet format` before committing
   - Async methods end with `Async`
   - Use nullable reference types

4. **Testing Requirements**

   - Unit tests for all business logic
   - Integration tests for API endpoints
   - Minimum 80% code coverage
   - Follow AAA pattern (Arrange, Act, Assert)

5. **Git Workflow**
   - Create feature branch: `feature/your-feature-name`
   - Write clear commit messages
   - Reference issue numbers in commits
   - Squash commits before merge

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
- `refactor`: Code refactoring
- `test`: Adding tests
- `chore`: Maintenance tasks

**Example:**

```
feat(moderation): add flag analytics dashboard

- Add analytics endpoint with date range filtering
- Implement flag trend calculations
- Add moderator performance metrics

Closes #123
```

### Pull Request Checklist

- [ ] Code follows style guidelines
- [ ] All tests pass
- [ ] New tests added for new features
- [ ] Documentation updated
- [ ] No breaking changes (or documented)
- [ ] Migration scripts included (if DB changes)
- [ ] Changelog updated

---

## 📖 Links & Resources

### Documentation

- [Architecture Instructions](.github/instructions/promptvault-backend-architecture.instructions.md) - Complete DDD architecture guide
- [Backend Architecture](docs/architecture/backend-architecture.md) - System design overview
- [API Specifications](specs/) - Feature specs and requirements
- [Deployment Guide](deployment/README.md) - Production deployment instructions

### Related Projects

- [Frontend Repository](../frontend/) - React TypeScript frontend
- [CHANGELOG](../CHANGELOG.md) - Version history and release notes
- [System Status](docs/SYSTEM-STATUS.md) - Current implementation status

### External Resources

- [.NET 8.0 Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/)
- [Domain-Driven Design](https://martinfowler.com/bliki/DomainDrivenDesign.html)

---

## 📊 Project Status

**Current Version:** 1.2.0  
**Status:** ✅ Active Development  
**Last Updated:** November 2025

### Completed Features

✅ Core prompt CRUD operations  
✅ Advanced search with filters  
✅ Threaded comments with voting  
✅ Star rating system  
✅ Prompt versioning  
✅ User bookmarks  
✅ Ownership claims  
✅ JWT authentication  
✅ Admin RBAC system  
✅ Content moderation  
✅ Flag submission & moderation queue  
✅ Copy tracking  
✅ Response caching

### Roadmap

🔜 Email notifications  
🔜 AI model integration  
🔜 Advanced analytics  
🔜 Export/import functionality  
🔜 API rate limiting  
🔜 WebSocket support for real-time updates

---

## 🙏 Acknowledgments

Built with:

- [.NET 8.0](https://dotnet.microsoft.com/) - Application framework
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/) - ORM
- [PostgreSQL](https://www.postgresql.org/) - Database
- [Swagger/OpenAPI](https://swagger.io/) - API documentation
- [Serilog](https://serilog.net/) - Logging
- [xUnit](https://xunit.net/) - Testing framework

---

## 📄 License

This project is licensed under the MIT License.

---

**Made with ❤️ by the PromptVault Team**

````

3. **Update connection string** in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "PostgreSqlConnection": "Host=localhost;Database=promptvault;Username=postgres;Password=yourpassword"
  }
}
````

4. **Run migrations**:

   ```bash
   # Using PostgreSQL
   cd PromptVault.Api
   dotnet ef database update -- --environment Production
   ```

5. **Verify connection**:
   ```bash
   psql -h localhost -U postgres -d promptvault -c "SELECT COUNT(*) FROM \"Prompts\";"
   ```

### Database Migrations

```bash
# Create a new migration
cd PromptVault.Data
dotnet ef migrations add MigrationName --startup-project ../PromptVault.Api

# Apply migrations
cd ../PromptVault.Api
dotnet ef database update

# Rollback migration
dotnet ef database update PreviousMigrationName

# Remove last migration (if not applied)
cd ../PromptVault.Data
dotnet ef migrations remove --startup-project ../PromptVault.Api
```

---

## 🏃 Running the Application

### Development Mode

```bash
cd PromptVault.Api
dotnet run
```

The API will be available at:

- **HTTP**: http://localhost:5118
- **HTTPS**: https://localhost:7118
- **Swagger UI**: http://localhost:5118/swagger

### Watch Mode (Hot Reload)

```bash
cd PromptVault.Api
dotnet watch run
```

### Production Mode

```bash
cd PromptVault.Api
dotnet run --environment Production
```

---

## 📚 API Documentation

### Swagger/OpenAPI

Interactive API documentation is available at:

- **Development**: http://localhost:5118/swagger
- **Production**: https://yourdomain.com/api/swagger

### Key Endpoints

#### Prompts

- `GET /api/v1/prompts` - List prompts (paginated)
- `GET /api/v1/prompts/{id}` - Get prompt by ID
- `POST /api/v1/prompts` - Create new prompt
- `PUT /api/v1/prompts/{id}` - Update prompt
- `DELETE /api/v1/prompts/{id}` - Delete prompt
- `POST /api/v1/prompts/{id}/views` - Increment view count
- `POST /api/v1/prompts/{id}/copy` - Increment copy count
  - Rate limit: 30 copies per minute per IP address
  - Returns: `{ "promptId": "uuid", "copyCount": 42, "success": true }`
  - Errors: 404 (prompt not found), 429 (rate limit exceeded)

#### Comments

- `GET /api/v1/prompts/{promptId}/comments` - List comments for a prompt (supports sorting)
  - Query parameters: `sessionId` (optional, UUID) - include user's vote status
  - Query parameters: `sortBy` (optional, default: "popular") - "popular" or "newest"
- `POST /api/v1/prompts/{promptId}/comments` - Create comment
- `DELETE /api/v1/comments/{id}` - Delete comment

#### Comment Voting

- `POST /api/v1/prompts/{promptId}/comments/{commentId}/vote` - Cast vote on comment
  - Request body: `{ "sessionId": "uuid", "voteType": "upvote" | "downvote" }`
  - Toggle behavior: Click same vote type to remove, click opposite to change
  - Rate limit: 10 votes per minute per session
  - Returns: `{ "upvotes": 5, "downvotes": 2, "netScore": 3, "userVote": "upvote" }`

#### Voting & Ratings

- `POST /api/v1/prompts/{promptId}/votes` - Submit vote (upvote/downvote)
- `DELETE /api/v1/prompts/{promptId}/votes` - Remove vote
- `POST /api/v1/prompts/{promptId}/ratings` - Submit rating (1-5 stars)
- `DELETE /api/v1/prompts/{promptId}/ratings` - Remove rating

#### Version History

- `GET /api/v1/prompts/{promptId}/versions` - List all versions
- `GET /api/v1/prompts/{promptId}/versions/{versionNumber}` - Get specific version

#### Content Moderation (Admin/Moderator)

**Flag Submission** (Authenticated users):

- `POST /api/v1/flags/prompts/{promptId}` - Flag a prompt
  - Rate limit: 10 flags per hour per user
  - Request body: `{ "reason": "Spam", "details": "Promotional content" }`
  - Returns: `FlagResponse` with flag ID and status
- `POST /api/v1/flags/comments/{commentId}` - Flag a comment
- `GET /api/v1/flags/{flagId}` - Get flag details (submitter or admin only)

**Moderation Queue** (Admin/Moderator only):

- `GET /api/v1/admin/moderation/queue` - Get moderation queue
  - Query params: `status` (pending/resolved/dismissed), `reason`, `contentType` (prompt/comment), `cursor`, `limit`
  - Returns: Paginated queue with flag details, content preview, and next cursor
- `PUT /api/v1/admin/moderation/flags/{flagId}/review` - Review flag
  - Query param: `newStatus` (resolved/dismissed/content_deleted)
  - Request body: `{ "resolutionNotes": "Handled per policy section 2.3", "rowVersion": "base64..." }`
  - Optimistic concurrency with rowVersion prevents conflicts

**Content Hiding** (Admin/Moderator only):

- `POST /api/v1/admin/moderation/prompts/{id}/hide` - Hide prompt
  - Request body: `{ "reason": "Violates community guidelines", "flagId": "optional-uuid" }`
- `POST /api/v1/admin/moderation/prompts/{id}/unhide` - Unhide prompt
- `POST /api/v1/admin/moderation/comments/{id}/hide` - Hide comment
- `POST /api/v1/admin/moderation/comments/{id}/unhide` - Unhide comment

**Analytics** (Admin/Moderator only):

- `GET /api/v1/admin/moderation/analytics` - Get moderation analytics
  - Query params: `startDate` (ISO 8601), `endDate` (ISO 8601) - defaults to last 30 days
  - Returns: Flag counts, trends, moderator activity, resolution rates

### Request/Response Examples

**Create Prompt**:

```json
POST /api/v1/prompts
{
  "title": "Unit Testing Best Practices",
  "description": "A guide to writing effective unit tests",
  "promptText": "Explain unit testing best practices...",
  "targetModels": ["GPT-4", "Claude"],
  "languages": ["C#"],
  "useCaseTags": ["Testing", "Unit Testing"]
}
```

**Response**:

```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "title": "Unit Testing Best Practices",
  "description": "A guide to writing effective unit tests",
  "promptText": "Explain unit testing best practices...",
  "targetModels": ["GPT-4", "Claude"],
  "languages": ["C#"],
  "useCaseTags": ["Testing", "Unit Testing"],
  "upvotes": 0,
  "downvotes": 0,
  "viewCount": 0,
  "averageRating": null,
  "ratingCount": 0,
  "copyCount": 0,
  "createdAt": "2025-10-21T10:00:00Z",
  "updatedAt": "2025-10-21T10:00:00Z"
}
```

**Vote on Comment**:

```json
POST /api/v1/prompts/{promptId}/comments/{commentId}/vote
{
  "sessionId": "550e8400-e29b-41d4-a716-446655440000",
  "voteType": "upvote"
}
```

**Response**:

```json
{
  "upvotes": 12,
  "downvotes": 3,
  "netScore": 9,
  "userVote": "upvote"
}
```

**Copy Prompt**:

```json
POST /api/v1/prompts/{id}/copy
```

**Response**:

```json
{
  "promptId": "550e8400-e29b-41d4-a716-446655440000",
  "copyCount": 42,
  "success": true
}
```

**Error Responses**:

- `404 Not Found` - Prompt doesn't exist
- `429 Too Many Requests` - Rate limit exceeded (>30 copies/min)
  - Header: `Retry-After: 60`

**Get Comments with Vote Status**:

```
GET /api/v1/prompts/{promptId}/comments?sessionId={uuid}&sortBy=popular
```

**Response**:

```json
[
  {
    "id": "...",
    "promptId": "...",
    "parentCommentId": null,
    "authorName": "John Doe",
    "authorEmail": "john@example.com",
    "commentText": "Great prompt!",
    "upvotes": 12,
    "downvotes": 3,
    "userVote": "upvote",
    "depth": 0,
    "isDeleted": false,
    "deletedAt": null,
    "createdAt": "2025-10-21T10:00:00Z",
    "replies": []
  }
]
```

---

## 🧪 Testing

### Run All Tests

```bash
# Run all tests
dotnet test

# Run with code coverage
dotnet test /p:CollectCoverage=true /p:CoverageReporter=lcov

# Run specific test project
dotnet test PromptVault.Tests/PromptVault.Tests.csproj
```

### Test Categories

#### Unit Tests

```bash
# Controller tests
dotnet test --filter Category=Controllers

# Service tests
dotnet test --filter Category=Services
```

#### Integration Tests

```bash
# SQLite integration tests
dotnet test --filter Category=Integration

# PostgreSQL integration tests (requires PostgreSQL)
dotnet test --filter Category=PostgreSQL
```

#### Performance Tests

```bash
dotnet test --filter Category=Performance
```

### Test Structure

- **Controllers Tests**: Test API endpoints with in-memory database
- **Services Tests**: Test business logic in isolation
- **Integration Tests**: Test full stack with real database
- **Performance Tests**: Measure API response times and query performance

---

## 🚢 Deployment

### Docker Deployment

1. **Build Docker image**:

   ```bash
   docker build -t promptvault-api -f PromptVault.Api/Dockerfile .
   ```

2. **Run container**:
   ```bash
   docker run -d \
     -p 5118:8080 \
     -e ConnectionStrings__PostgreSqlConnection="Host=db;Database=promptvault;Username=postgres;Password=yourpassword" \
     --name promptvault-api \
     promptvault-api
   ```

### Azure App Service

See [deployment/README.md](deployment/README.md) for detailed deployment instructions.

### Database Migration in Production

```bash
# Generate SQL script (safer for production)
cd PromptVault.Data
dotnet ef migrations script --startup-project ../PromptVault.Api --output migration.sql

# Review and apply manually via psql
psql -h your-server.postgres.database.azure.com -U admin -d promptvault -f migration.sql
```

---

## 🏗️ Architecture

### Design Patterns

- **Repository Pattern**: `PromptService` abstracts data access
- **Dependency Injection**: Constructor injection for all dependencies
- **Middleware Pipeline**: Session tracking, CORS, exception handling
- **Problem Details**: RFC 7807 compliant error responses
- **Optimistic Concurrency**: Prevents conflicting updates with `RowVersion`

### Session Management

Anonymous sessions are tracked using:

- Client-generated UUID stored in localStorage
- `SessionMiddleware` validates and tracks sessions
- Session IDs used for voting, rating, and authorship

### Error Handling

All errors return RFC 7807 Problem Details:

```json
{
  "type": "/errors/validation",
  "title": "Validation Failed",
  "status": 400,
  "detail": "One or more validation errors occurred",
  "instance": "/api/v1/prompts",
  "errors": {
    "Title": ["The Title field is required."]
  },
  "traceId": "00-abc123-def456-00"
}
```

### Logging

Structured logging with Serilog:

- **Console**: Development
- **File**: Production (`logs/promptvault-.log`)
- **Application Insights**: Azure (optional)

---

## 🤝 Contributing

### Code Style

- Follow Microsoft C# Coding Conventions
- Use `dotnet format` before committing
- Write XML documentation for public APIs

### Pull Request Process

1. Create feature branch from `main`
2. Write/update tests for new features
3. Ensure all tests pass: `dotnet test`
4. Update API documentation if needed
5. Submit PR with clear description

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](../LICENSE) file for details.

---

## 🔗 Links

- **Frontend**: [../frontend/README.md](../frontend/README.md)
- **Deployment Guide**: [deployment/README.md](deployment/README.md)
- **API Docs**: http://localhost:5118/swagger
- **GitHub**: https://github.com/jigiman/prompt-forge-devs

---

## 📞 Support

For issues, questions, or contributions:

- **GitHub Issues**: https://github.com/jigiman/prompt-forge-devs/issues
- **Discussions**: https://github.com/jigiman/prompt-forge-devs/discussions

---

**Built with ❤️ for the .NET community**
