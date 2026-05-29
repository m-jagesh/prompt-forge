using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Common.Responses;
using PromptVault.Contracts.Users.Requests;
using PromptVault.Contracts.Users.Responses;

namespace PromptVault.Api.Controllers;

/// <summary>
/// API endpoints for public user profiles.
/// FEATURE_026: Public user profiles.
/// </summary>
[ApiController]
[Route("api/v2/users")]
[Produces("application/json")]
public class UserProfileController : ControllerBase
{
    private readonly IUserProfileService _profileService;
    private readonly IAvatarStorageService _avatarStorage;
    private readonly IUserMentionService _mentionService;
    private readonly ILogger<UserProfileController> _logger;

    public UserProfileController(
        IUserProfileService profileService,
        IAvatarStorageService avatarStorage,
        IUserMentionService mentionService,
        ILogger<UserProfileController> logger)
    {
        _profileService = profileService;
        _avatarStorage = avatarStorage;
        _mentionService = mentionService;
        _logger = logger;
    }

    /// <summary>
    /// Search for usernames (for autocomplete in @mentions).
    /// FEATURE_026: User mention autocomplete.
    /// </summary>
    /// <param name="q">Search query (minimum 2 characters)</param>
    /// <param name="limit">Max results to return (default: 10, max: 20)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of matching usernames</returns>
    [HttpGet("search")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<string>>> SearchUsernames(
        [FromQuery] string q,
        [FromQuery] int limit = 10,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
        {
            return BadRequest(new ProblemDetails { Type = "/errors/validation", Title = "Validation Error", Status = StatusCodes.Status400BadRequest, Detail = "Query must be at least 2 characters", Instance = HttpContext.Request.Path });
        }

        if (limit < 1 || limit > 20)
        {
            return BadRequest(new ProblemDetails { Type = "/errors/validation", Title = "Validation Error", Status = StatusCodes.Status400BadRequest, Detail = "Limit must be between 1 and 20", Instance = HttpContext.Request.Path });
        }

        var usernames = await _mentionService.SearchUsernamesAsync(q, limit, cancellationToken);

        return Ok(usernames);
    }

    /// <summary>
    /// Get a user's public profile by username.
    /// </summary>
    /// <param name="username">Username to lookup</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>User's public profile or 404 if not found/private</returns>
    [HttpGet("{username}/profile")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PublicProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicProfileResponse>> GetPublicProfile(
        string username,
        CancellationToken cancellationToken)
    {
        var viewerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var profile = await _profileService.GetPublicProfileAsync(username, viewerUserId, cancellationToken);

        if (profile == null)
        {
            return NotFound(new ProblemDetails { Type = "/errors/not-found", Title = "Not Found", Status = StatusCodes.Status404NotFound, Detail = "User not found or profile is private", Instance = HttpContext.Request.Path });
        }

        return Ok(profile);
    }

    /// <summary>
    /// Get a paginated list of users following the specified user.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet("{userId}/followers")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserListResponse>> GetFollowers(
        string userId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var viewerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var result = await _profileService.GetFollowersAsync(userId, viewerUserId, page, pageSize, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Get a paginated list of users that the specified user follows.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet("{userId}/following")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserListResponse>> GetFollowing(
        string userId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var viewerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var result = await _profileService.GetFollowingAsync(userId, viewerUserId, page, pageSize, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Update the current user's profile.
    /// </summary>
    /// <param name="request">Profile update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpPut("me/profile")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            await _profileService.UpdateProfileAsync(
                userId,
                request.DisplayName,
                request.Bio,
                request.IsPublic,
                cancellationToken);

            return Ok(new MessageResponse { Message = "Profile updated successfully" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Invalid Operation",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Upload or update the current user's avatar.
    /// </summary>
    /// <param name="file">Avatar image file (max 5MB, jpg/png/webp only)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpPost("me/avatar")]
    [Authorize]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UploadAvatar(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        // Validate file is provided
        if (file == null || file.Length == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "No file uploaded",
                Instance = HttpContext.Request.Path
            });
        }

        // Validate file size (5 MB limit)
        if (!_avatarStorage.IsValidFileSize(file.Length))
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "File size exceeds 5 MB limit",
                Instance = HttpContext.Request.Path
            });
        }

        // Validate file type
        if (!_avatarStorage.IsValidContentType(file.ContentType))
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Invalid file type. Only jpg, png, and webp are allowed",
                Instance = HttpContext.Request.Path
            });
        }

        try
        {
            // Delete old avatar if exists
            var existingProfile = await _profileService.GetPublicProfileAsync(
                User.FindFirstValue(ClaimTypes.Name) ?? "",

                userId,

                cancellationToken);


            if (!string.IsNullOrEmpty(existingProfile?.AvatarUrl))
            {
                await _avatarStorage.DeleteAvatarAsync(existingProfile.AvatarUrl, cancellationToken);
            }

            // Upload new avatar
            using var stream = file.OpenReadStream();
            var avatarUrl = await _avatarStorage.UploadAvatarAsync(
                userId,
                stream,
                file.FileName,
                file.ContentType,
                cancellationToken);

            // Update user profile with new avatar URL
            await _profileService.UpdateAvatarAsync(userId, avatarUrl, cancellationToken);

            _logger.LogInformation("User {UserId} uploaded new avatar: {Url}", userId, avatarUrl);

            return Ok(new
            {

                message = "Avatar uploaded successfully",
                avatarUrl

            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload avatar for user {UserId}", userId);
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Upload Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Failed to upload avatar. Please try again.",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Delete the current user's avatar.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpDelete("me/avatar")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteAvatar(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            // Get current avatar URL
            var existingProfile = await _profileService.GetPublicProfileAsync(
                User.FindFirstValue(ClaimTypes.Name) ?? "",
                userId,

                cancellationToken);

            if (!string.IsNullOrEmpty(existingProfile?.AvatarUrl))
            {
                // Delete avatar file
                await _avatarStorage.DeleteAvatarAsync(existingProfile.AvatarUrl, cancellationToken);

                // Update user profile to remove avatar URL
                await _profileService.UpdateAvatarAsync(userId, null, cancellationToken);

                _logger.LogInformation("User {UserId} deleted avatar", userId);
            }

            return Ok(new MessageResponse { Message = "Avatar deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete avatar for user {UserId}", userId);
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Delete Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Failed to delete avatar. Please try again.",
                Instance = HttpContext.Request.Path
            });
        }
    }
}
