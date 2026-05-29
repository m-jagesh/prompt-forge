using PromptVault.Application.DTOs;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Interface for user management service (admin operations).
/// Provides user search, details, suspension, and activity history.
/// Implementation is in Infrastructure layer to access ASP.NET Identity.
/// </summary>
public interface IUserManagementService
{
    /// <summary>
    /// Search and filter users with pagination.
    /// </summary>
    Task<PaginatedUsersDto> SearchUsersAsync(UserSearchQuery query, CancellationToken ct = default);

    /// <summary>
    /// Get complete user details including stats, activity, and moderation history.
    /// </summary>
    Task<UserDetailsDto> GetUserDetailsAsync(string userId, CancellationToken ct = default);

    /// <summary>
    /// Suspend a user for a specified duration.
    /// </summary>
    Task<SuspensionResultDto> SuspendUserAsync(
        string userId,
        SuspendUserCommand command,
        string moderatorId,
        CancellationToken ct = default);

    /// <summary>
    /// Remove suspension from a user.
    /// </summary>
    Task<UnsuspensionResultDto> UnsuspendUserAsync(
        string userId,
        string moderatorId,
        CancellationToken ct = default);

    /// <summary>
    /// Get paginated activity history for a user.
    /// </summary>
    Task<PaginatedUserActivityDto> GetUserActivityHistoryAsync(
        string userId,
        int page,
        int pageSize,
        CancellationToken ct = default);
}
