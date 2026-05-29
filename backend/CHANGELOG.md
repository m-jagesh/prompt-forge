# Changelog

All notable changes to the PromptVault Backend API will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- **EPIC-02**: Upgraded from .NET 8.0 to .NET 10.0 LTS (November 21, 2025)
  - Updated target framework to net10.0 across all projects
  - Updated C# language version to 14
  - Upgraded all NuGet packages to .NET 10.0 compatible versions
  - Migrated Entity Framework Core from 8.0 to 10.0
  - Updated ASP.NET Core Identity to 10.0
  - Updated SignalR to 10.0
  - All automated tests passing (100+ unit, 50+ integration)
  - Manual testing completed across all features
  - Performance validated - no regressions detected
  - CI/CD pipeline updated for .NET 10.0 SDK
  - Database migrations tested on SQLite and PostgreSQL
  - Documentation updated
  - Email notification system fully functional with domain event dispatching

### Added

- **PERF-001**: Response compression with Brotli and Gzip support (November 14, 2025)

  - Automatic compression for JSON, HTML, CSS, and JavaScript responses
  - 81.5% bandwidth reduction for API responses (Brotli)
  - 80.6% bandwidth reduction (Gzip fallback)
  - Compression level set to `Optimal` for balance between speed and size
  - Content negotiation based on `Accept-Encoding` header
  - Test scripts for validating compression: `scripts/test-compression.ps1` and `scripts/test-compression.sh`

- **PERF-002**: Database performance indexes (November 14, 2025)
  - Added 13 strategic indexes on frequently queried columns
  - Indexes on `Prompts` table: ViewCount, CopyCount, AverageRating, RatingCount
  - Composite indexes on `Votes` table for duplicate prevention and lookup optimization
  - Composite indexes on `Ratings` table for prompt ratings and duplicate prevention
  - Composite indexes on `Flags` table for moderation queue optimization
  - Composite index on `UserSuspensions` table for active suspension checks
  - Expected 80-90% improvement in query performance for sorted lists

### Changed

### Deprecated

### Removed

### Fixed

### Security

---

## [1.5.0] - November 2025

### Added

- Public user profiles with privacy controls
- User following system
- Badge system with 20 initial badges
- Activity feed for followed users
- Reputation system with 6 tiers
- Leaderboard with tier filtering
- User mentions (@username) in comments
- Content moderation system with flag management
- Admin RBAC with three-tier role system

### Changed

- Improved comment system with threaded replies
- Enhanced search with advanced filters
- Optimized database queries

---

## [1.0.0] - October 2025

### Added

- Initial release
- REST API with Clean Architecture and DDD
- JWT authentication and authorization
- Prompt CRUD operations
- Star rating system (1-5 stars)
- Comment system with voting
- SQLite (development) and PostgreSQL (production) support
- Swagger/OpenAPI documentation
- Audit logging
- Rate limiting

---

[Unreleased]: https://github.com/jigiman/prompt-forge-devs/compare/v1.5.0...HEAD
[1.5.0]: https://github.com/jigiman/prompt-forge-devs/compare/v1.0.0...v1.5.0
[1.0.0]: https://github.com/jigiman/prompt-forge-devs/releases/tag/v1.0.0
