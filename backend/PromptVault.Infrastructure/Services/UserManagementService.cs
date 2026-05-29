using Microsoft.EntityFrameworkCore;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Aggregates.Moderation;
using PromptVault.Domain.Entities;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Implementation of user management service for admin operations.
/// Handles user search, suspension, activity tracking, and moderation history.
/// AUTH_MIGRATION Phase 2: Updated to use Auth0Users instead of ASP.NET Identity
/// </summary>
public class UserManagementService : IUserManagementService
{
    private readonly PromptVaultDbContext _context;
    private readonly IUserService _userService;

    public UserManagementService(
        PromptVaultDbContext context,
        IUserService userService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
    }

    /// <summary>
    /// Search and filter users with pagination.
    /// </summary>
    public async Task<PaginatedUsersDto> SearchUsersAsync(UserSearchQuery query, CancellationToken ct = default)
    {
        // Start with all users from Auth0Users table
        var usersQuery = _context.Auth0Users.AsQueryable();

        // Apply search filter (username or email)
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var searchLower = query.Search.ToLower();
            usersQuery = usersQuery.Where(u =>
                u.DisplayName.ToLower().Contains(searchLower) ||
                u.Email.ToLower().Contains(searchLower));
        }

        // Apply status filter
        if (!string.IsNullOrWhiteSpace(query.Status) && query.Status != "all")
        {
            if (query.Status.Equals("suspended", StringComparison.OrdinalIgnoreCase))
            {
                usersQuery = usersQuery.Where(u => u.IsSuspended);
            }
            else if (query.Status.Equals("active", StringComparison.OrdinalIgnoreCase))
            {
                usersQuery = usersQuery.Where(u => !u.IsSuspended);
            }
        }

        // Apply role filter if specified
        if (!string.IsNullOrWhiteSpace(query.Role) && query.Role != "all")
        {
            usersQuery = usersQuery.Where(u => u.Roles.Contains(query.Role));
        }

        // Get total count before pagination
        var totalCount = await usersQuery.CountAsync(ct);

        // Apply sorting
        usersQuery = query.SortBy.ToLower() switch
        {
            "username" => query.SortOrder == "asc"
                ? usersQuery.OrderBy(u => u.DisplayName)
                : usersQuery.OrderByDescending(u => u.DisplayName),
            "activity" => query.SortOrder == "asc"
                ? usersQuery.OrderBy(u => u.LastLoginAt)
                : usersQuery.OrderByDescending(u => u.LastLoginAt),
            _ => query.SortOrder == "asc"
                ? usersQuery.OrderBy(u => u.CreatedAt)
                : usersQuery.OrderByDescending(u => u.CreatedAt)
        };

        // Apply pagination
        var users = await usersQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        // Map to DTOs
        var userDtos = new List<UserSummaryDto>();
        foreach (var user in users)
        {
            // Get activity counts
            int promptCount = 0;
            int commentCount = 0;

            try
            {
                promptCount = await _context.Prompts.CountAsync(p => p.Ownership.OwnerUserId == user.Id, ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error counting prompts for user {user.Id}: {ex.Message}");
            }

            try
            {
                commentCount = await _context.Comments.CountAsync(c => c.AuthorUserId == user.Id, ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error counting comments for user {user.Id}: {ex.Message}");
            }

            // Get active suspension if any
            UserSuspension? activeSuspension = null;
            try
            {
                activeSuspension = await _context.UserSuspensions
                    .Where(s => s.UserId == user.Id && s.IsActive)
                    .OrderByDescending(s => s.SuspendedAt)
                    .FirstOrDefaultAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting suspension for user {user.Id}: {ex.Message}");
            }

            userDtos.Add(new UserSummaryDto
            {
                Id = user.Id,
                Username = !string.IsNullOrWhiteSpace(user.DisplayName)
                    ? user.DisplayName
                    : user.Email?.Split('@')[0] ?? "Unknown",
                Email = user.Email ?? "",
                Roles = user.GetRoles().ToList(),
                EmailConfirmed = user.EmailConfirmed,
                EmailVerifiedAt = user.EmailVerifiedAt,
                RegisteredAt = user.CreatedAt,
                LastActiveAt = user.LastLoginAt,
                IsSuspended = user.IsSuspended,
                SuspendedUntil = activeSuspension?.ExpiresAt,
                SuspensionReason = activeSuspension?.Reason,
                Stats = new UserActivitySummaryDto
                {
                    Prompts = promptCount,
                    Comments = commentCount
                }
            });
        }

        // Calculate pagination
        var totalPages = (int)Math.Ceiling((double)totalCount / query.PageSize);

        return new PaginatedUsersDto
        {
            Users = userDtos,
            Pagination = new PaginationDto
            {
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = query.Page < totalPages,
                HasPrevious = query.Page > 1
            }
        };
    }

    /// <summary>
    /// Get complete user details including stats, activity, and moderation history.
    /// </summary>
    public async Task<UserDetailsDto> GetUserDetailsAsync(string userId, CancellationToken ct = default)
    {
        var user = await _userService.GetByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {userId} not found");
        }

        var roles = user.GetRoles();

        // Get active suspension if any
        var activeSuspension = await _context.UserSuspensions
            .Where(s => s.UserId == userId && s.IsActive)
            .OrderByDescending(s => s.SuspendedAt)
            .FirstOrDefaultAsync(ct);

        // Get detailed stats
        var promptCount = await _context.Prompts.CountAsync(p => p.Ownership.OwnerUserId == userId, ct);
        var commentCount = await _context.Comments.CountAsync(c => c.AuthorUserId == userId, ct);
        var totalViews = await _context.Prompts
            .Where(p => p.Ownership.OwnerUserId == userId)
            .SumAsync(p => p.ViewCount, ct);
        var avgRating = await _context.Ratings
            .Where(r => _context.Prompts.Any(p => p.Id == r.PromptId && p.Ownership.OwnerUserId == userId))
            .AverageAsync(r => (double?)r.RatingValue, ct) ?? 0;

        // Get recent activity (last 20 items)
        var recentPrompts = await _context.Prompts
            .Where(p => p.Ownership.OwnerUserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .Take(10)
            .Select(p => new UserActivityItemDto
            {
                Type = "PromptCreated",
                Timestamp = p.CreatedAt,
                TargetId = p.Id.Value,
                TargetTitle = p.Title.Value
            })
            .ToListAsync(ct);

        var recentComments = await _context.Comments
            .Where(c => c.AuthorUserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(10)
            .Select(c => new UserActivityItemDto
            {
                Type = "CommentPosted",
                Timestamp = c.CreatedAt,
                TargetId = c.Id,
                TargetTitle = "Comment"
            })
            .ToListAsync(ct);

        var recentActivity = recentPrompts
            .Concat(recentComments)
            .OrderByDescending(a => a.Timestamp)
            .Take(20)
            .ToList();

        // Get moderation history
        var moderationHistory = await _context.ModerationActions
            .Where(a => a.TargetId == userId ||
                       _context.Prompts.Any(p => p.Id.Value.ToString() == a.TargetId && p.Ownership.OwnerUserId == userId) ||
                       _context.Comments.Any(c => c.Id.ToString() == a.TargetId && c.AuthorUserId == userId))
            .OrderByDescending(a => a.PerformedAt)
            .Take(20)
            .ToListAsync(ct);

        var moderationHistoryDtos = moderationHistory.Select(a => new ModerationHistoryItemDto
        {
            Action = a.ActionType,
            TargetType = a.TargetType,
            TargetId = Guid.TryParse(a.TargetId, out var tid) ? tid : null,
            Reason = a.Reason,
            ModeratorId = a.PerformedByUserId,
            Timestamp = a.PerformedAt
        }).ToList();

        return new UserDetailsDto
        {
            Id = user.Id,
            Username = !string.IsNullOrWhiteSpace(user.DisplayName)
                ? user.DisplayName
                : user.Email?.Split('@')[0] ?? "Unknown",
            Email = user.Email ?? "",
            Roles = roles.ToList(),
            EmailConfirmed = user.EmailConfirmed,
            EmailVerifiedAt = user.EmailVerifiedAt,
            RegisteredAt = user.CreatedAt,
            LastActiveAt = user.LastLoginAt,
            IsSuspended = user.IsSuspended,
            SuspendedUntil = activeSuspension?.ExpiresAt,
            SuspensionReason = activeSuspension?.Reason,
            Stats = new UserDetailedStatsDto
            {
                Prompts = promptCount,
                Comments = commentCount,
                TotalViews = totalViews,
                AverageRating = avgRating
            },
            RecentActivity = recentActivity,
            ModerationHistory = moderationHistoryDtos
        };
    }

    /// <summary>
    /// Suspend a user for a specified duration.
    /// </summary>
    public async Task<SuspensionResultDto> SuspendUserAsync(
        string userId,
        SuspendUserCommand command,
        string moderatorId,
        CancellationToken ct = default)
    {
        var user = await _userService.GetByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {userId} not found");
        }

        if (user.IsSuspended)
        {
            throw new InvalidOperationException($"User {user.DisplayName} is already suspended");
        }

        var now = DateTime.UtcNow;
        var expiresAt = command.DurationDays > 0 ? now.AddDays(command.DurationDays) : (DateTime?)null;

        // Update user suspension status
        user.IsSuspended = true;
        user.SuspensionCount++;
        await _userService.UpdateAsync(user, ct);

        // Create suspension record using DDD aggregate
        var suspension = command.DurationDays > 0
            ? Domain.Aggregates.Moderation.UserSuspension.SuspendTemporary(
                userId,
                moderatorId,
                command.Reason,
                TimeSpan.FromDays(command.DurationDays),
                null)
            : Domain.Aggregates.Moderation.UserSuspension.SuspendPermanent(
                userId,
                moderatorId,
                command.Reason,
                null);

        await _context.UserSuspensions.AddAsync(suspension, ct);

        // Create audit event
        var auditEvent = new AuditEvent
        {
            EventType = "UserSuspended",
            UserId = moderatorId,
            OccurredAt = now,
            Metadata = System.Text.Json.JsonSerializer.Serialize(new
            {
                TargetUserId = userId,
                TargetUsername = user.DisplayName,
                Reason = command.Reason,
                DurationDays = command.DurationDays,
                ExpiresAt = expiresAt
            })
        };
        _context.AuditEvents.Add(auditEvent);

        await _context.SaveChangesAsync(ct);

        return new SuspensionResultDto
        {
            UserId = userId,
            SuspendedAt = now,
            SuspendedUntil = expiresAt,
            Reason = command.Reason,
            ModeratorId = moderatorId
        };
    }

    /// <summary>
    /// Remove suspension from a user.
    /// </summary>
    public async Task<UnsuspensionResultDto> UnsuspendUserAsync(
        string userId,
        string moderatorId,
        CancellationToken ct = default)
    {
        var user = await _userService.GetByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {userId} not found");
        }

        if (!user.IsSuspended)
        {
            throw new InvalidOperationException($"User {user.DisplayName} is not suspended");
        }

        var now = DateTime.UtcNow;

        // Update user suspension status
        user.IsSuspended = false;
        await _userService.UpdateAsync(user, ct);

        // Deactivate active suspensions using DDD aggregate method
        var activeSuspensions = await _context.UserSuspensions
            .Where(s => s.UserId == userId && s.IsActive)
            .ToListAsync(ct);

        foreach (var suspension in activeSuspensions)
        {
            suspension.Unsuspend(moderatorId);
        }

        // Create audit event
        var auditEvent = new AuditEvent
        {
            EventType = "UserUnsuspended",
            UserId = moderatorId,
            OccurredAt = now,
            Metadata = System.Text.Json.JsonSerializer.Serialize(new
            {
                TargetUserId = userId,
                TargetUsername = user.DisplayName
            })
        };
        _context.AuditEvents.Add(auditEvent);

        await _context.SaveChangesAsync(ct);

        return new UnsuspensionResultDto
        {
            UserId = userId,
            UnsuspendedAt = now,
            ModeratorId = moderatorId
        };
    }

    /// <summary>
    /// Get paginated activity history for a user.
    /// </summary>
    public async Task<PaginatedUserActivityDto> GetUserActivityHistoryAsync(
        string userId,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        // Validate user exists
        var user = await _userService.GetByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {userId} not found");
        }

        // Get all prompts
        var prompts = await _context.Prompts
            .Where(p => p.Ownership.OwnerUserId == userId)
            .Select(p => new UserActivityItemDto
            {
                Type = "PromptCreated",
                Timestamp = p.CreatedAt,
                TargetId = p.Id.Value,
                TargetTitle = p.Title.Value
            })
            .ToListAsync(ct);

        // Get all comments
        var comments = await _context.Comments
            .Where(c => c.AuthorUserId == userId)
            .Select(c => new UserActivityItemDto
            {
                Type = "CommentPosted",
                Timestamp = c.CreatedAt,
                TargetId = c.Id,
                TargetTitle = "Comment"
            })
            .ToListAsync(ct);

        // Combine and sort
        var allActivity = prompts
            .Concat(comments)
            .OrderByDescending(a => a.Timestamp)
            .ToList();

        var totalCount = allActivity.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        var pagedActivity = allActivity
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PaginatedUserActivityDto
        {
            UserId = userId,
            Activities = pagedActivity,
            Pagination = new PaginationDto
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = page < totalPages,
                HasPrevious = page > 1
            }
        };
    }
}
