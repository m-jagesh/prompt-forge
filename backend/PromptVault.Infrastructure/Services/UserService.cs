using Microsoft.EntityFrameworkCore;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Entities;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing Auth0 OIDC users
/// AUTH_MIGRATION Phase 2: Extended with additional user management methods
/// </summary>
public class UserService : IUserService
{
    private readonly PromptVaultDbContext _context;

    public UserService(PromptVaultDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByAuth0SubjectIdAsync(string auth0SubjectId)
    {
        return await _context.Auth0Users
            .FirstOrDefaultAsync(u => u.Auth0SubjectId == auth0SubjectId);
    }

    public async Task<User?> GetByIdAsync(string userId)
    {
        return await _context.Auth0Users.FindAsync(userId);
    }

    public async Task<User> UpsertFromAuth0ClaimsAsync(string auth0SubjectId, string email, string displayName)
    {
        // AUTH_MIGRATION: Validate Auth0 claims before processing
        if (string.IsNullOrWhiteSpace(auth0SubjectId))
            throw new ArgumentException("Auth0SubjectId cannot be null or empty", nameof(auth0SubjectId));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty", nameof(email));

        // displayName can be empty - will use email prefix as fallback

        var existingUser = await GetByAuth0SubjectIdAsync(auth0SubjectId);

        if (existingUser != null)
        {
            // Update existing user
            existingUser.Email = email;
            existingUser.DisplayName = string.IsNullOrWhiteSpace(displayName) ? email.Split('@')[0] : displayName;
            existingUser.UserName = email;
            existingUser.NormalizedUserName = email.ToUpperInvariant();
            existingUser.LastLoginAt = DateTime.UtcNow;
            existingUser.EmailConfirmed = true; // Auth0 validates email

            _context.Auth0Users.Update(existingUser);
            await _context.SaveChangesAsync();

            return existingUser;
        }

        // Create new user
        var displayNameValue = string.IsNullOrWhiteSpace(displayName) ? email.Split('@')[0] : displayName;
        var newUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            Auth0SubjectId = auth0SubjectId,
            Email = email,
            DisplayName = displayNameValue,
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Roles = "User", // Default role
            CreatedAt = DateTime.UtcNow,
            LastLoginAt = DateTime.UtcNow,
            IsActive = true,
            EmailConfirmed = true, // Auth0 validates email
            EmailVerifiedAt = DateTime.UtcNow
        };

        _context.Auth0Users.Add(newUser);
        await _context.SaveChangesAsync();

        return newUser;
    }

    public async Task UpdateLastLoginAsync(string userId)
    {
        var user = await GetByIdAsync(userId);
        if (user != null)
        {
            user.LastLoginAt = DateTime.UtcNow;
            _context.Auth0Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IList<string>> GetUserRolesAsync(string userId)
    {
        var user = await GetByIdAsync(userId);
        return user?.GetRoles() ?? new List<string>();
    }

    public async Task AddRoleAsync(string userId, string role)
    {
        var user = await GetByIdAsync(userId);
        if (user != null)
        {
            var roles = user.GetRoles();
            if (!roles.Contains(role))
            {
                roles.Add(role);
                user.SetRoles(roles);
                _context.Auth0Users.Update(user);
                await _context.SaveChangesAsync();
            }
        }
    }

    // AUTH_MIGRATION Phase 2: Additional methods

    public async Task<bool> RemoveRoleAsync(string userId, string role)
    {
        var user = await GetByIdAsync(userId);
        if (user == null) return false;

        var roles = user.GetRoles();
        if (roles.Contains(role))
        {
            roles.Remove(role);
            user.SetRoles(roles);
            _context.Auth0Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public IQueryable<User> GetAllUsersQueryable()
    {
        return _context.Auth0Users.AsQueryable();
    }

    public async Task<IList<User>> GetUsersInRoleAsync(string role)
    {
        return await _context.Auth0Users
            .Where(u => u.Roles.Contains(role))
            .ToListAsync();
    }

    public async Task<int> GetUserCountAsync(CancellationToken ct = default)
    {
        return await _context.Auth0Users.CountAsync(ct);
    }

    public async Task<int> GetUsersCountByRoleAsync(string role, CancellationToken ct = default)
    {
        return await _context.Auth0Users
            .CountAsync(u => u.Roles.Contains(role), ct);
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        _context.Auth0Users.Update(user);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<string?> GetAvatarUrlAsync(string userId, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(userId))
            return null;

        var user = await _context.Auth0Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.AvatarUrl })
            .FirstOrDefaultAsync(ct);

        return user?.AvatarUrl;
    }

    public async Task<Dictionary<string, string?>> GetAvatarUrlsAsync(
        IEnumerable<string> userIds,
        CancellationToken ct = default)
    {
        var distinctUserIds = userIds
            .Where(id => !string.IsNullOrEmpty(id))
            .Distinct()
            .ToList();

        if (!distinctUserIds.Any())
            return new Dictionary<string, string?>();

        var users = await _context.Auth0Users
            .AsNoTracking()
            .Where(u => distinctUserIds.Contains(u.Id))
            .Select(u => new { u.Id, u.AvatarUrl })
            .ToListAsync(ct);

        return users.ToDictionary(u => u.Id, u => u.AvatarUrl);
    }
}
