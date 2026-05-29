namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for storing and retrieving user avatar images.
/// FEATURE_026: Avatar upload and management.
/// </summary>
public interface IAvatarStorageService
{
    /// <summary>
    /// Uploads an avatar image and returns the URL.
    /// </summary>
    /// <param name="userId">User ID for file naming</param>
    /// <param name="fileStream">Image file stream</param>
    /// <param name="fileName">Original filename</param>
    /// <param name="contentType">MIME type (image/jpeg, image/png, image/webp)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>URL of the uploaded avatar</returns>
    Task<string> UploadAvatarAsync(string userId, Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an avatar image.
    /// </summary>
    /// <param name="avatarUrl">URL of the avatar to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task DeleteAvatarAsync(string avatarUrl, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if the file type is allowed for avatars.
    /// </summary>
    /// <param name="contentType">MIME type to validate</param>
    /// <returns>True if allowed</returns>
    bool IsValidContentType(string contentType);

    /// <summary>
    /// Validates file size.
    /// </summary>
    /// <param name="fileSize">File size in bytes</param>
    /// <returns>True if within size limit</returns>
    bool IsValidFileSize(long fileSize);
}
