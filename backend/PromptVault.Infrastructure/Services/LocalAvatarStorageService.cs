using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Local file system implementation of avatar storage.
/// FEATURE_026: Avatar upload and management.
/// Stores avatars in wwwroot/avatars directory for local/development deployments.
/// For production, consider using cloud storage (Azure Blob, AWS S3).
/// </summary>
public class LocalAvatarStorageService : IAvatarStorageService
{
    private readonly ILogger<LocalAvatarStorageService> _logger;
    private readonly ImageProcessingService _imageProcessor;
    private readonly string _storagePath;
    private readonly string _baseUrl;
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/webp" };

    public LocalAvatarStorageService(
        IConfiguration configuration,
        ILogger<LocalAvatarStorageService> logger,
        ImageProcessingService imageProcessor)
    {
        _logger = logger;
        _imageProcessor = imageProcessor;
        
        // Get storage path from configuration or use default
        _storagePath = configuration["AvatarStorage:LocalPath"] ?? 
                       Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "avatars");
        
        // Get base URL for serving avatars
        _baseUrl = configuration["AvatarStorage:BaseUrl"] ?? "/avatars";
        
        // Ensure storage directory exists
        Directory.CreateDirectory(_storagePath);
        
        _logger.LogInformation("LocalAvatarStorageService initialized. Storage path: {Path}", _storagePath);
    }

    public async Task<string> UploadAvatarAsync(
        string userId, 
        Stream fileStream, 
        string fileName, 
        string contentType, 
        CancellationToken cancellationToken = default)
    {
        if (!IsValidContentType(contentType))
        {
            throw new ArgumentException($"Invalid content type: {contentType}. Allowed types: {string.Join(", ", AllowedContentTypes)}", nameof(contentType));
        }

        // Validate image before processing
        if (!await _imageProcessor.ValidateImageAsync(fileStream))
        {
            throw new ArgumentException("Invalid or unsupported image file", nameof(fileStream));
        }

        // Generate unique filename: userId_timestamp.extension
        var extension = GetExtension(contentType);
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var uniqueFileName = $"{userId}_{timestamp}{extension}";
        var filePath = Path.Combine(_storagePath, uniqueFileName);

        try
        {
            // Delete old avatars for this user to save space
            await DeleteOldAvatarsForUserAsync(userId, cancellationToken);

            // Process and save the avatar (resize, optimize, crop to square)
            using (var outputStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true))
            {
                // Reset stream position after validation
                if (fileStream.CanSeek)
                {
                    fileStream.Position = 0;
                }

                var success = await _imageProcessor.ProcessAvatarAsync(
                    fileStream,
                    outputStream,
                    contentType,
                    maxSize: 512 // Maximum 512x512 pixels
                );

                if (!success)
                {
                    throw new InvalidOperationException("Failed to process avatar image");
                }
            }

            var avatarUrl = $"{_baseUrl}/{uniqueFileName}";
            
            _logger.LogInformation("Avatar uploaded and processed successfully for user {UserId}: {Url}", userId, avatarUrl);
            
            return avatarUrl;
        }
        catch (Exception ex)
        {
            // Clean up file if it was created
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            _logger.LogError(ex, "Failed to upload avatar for user {UserId}", userId);
            throw;
        }
    }

    public async Task DeleteAvatarAsync(string avatarUrl, CancellationToken cancellationToken = default)
    {
        try
        {
            // Extract filename from URL
            var fileName = avatarUrl.Split('/').LastOrDefault();
            if (string.IsNullOrEmpty(fileName))
            {
                _logger.LogWarning("Could not extract filename from avatar URL: {Url}", avatarUrl);
                return;
            }

            var filePath = Path.Combine(_storagePath, fileName);
            
            if (File.Exists(filePath))
            {
                await Task.Run(() => File.Delete(filePath), cancellationToken);
                _logger.LogInformation("Avatar deleted: {FileName}", fileName);
            }
            else
            {
                _logger.LogWarning("Avatar file not found: {FilePath}", filePath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete avatar: {Url}", avatarUrl);
            throw;
        }
    }

    public bool IsValidContentType(string contentType)
    {
        return AllowedContentTypes.Contains(contentType.ToLowerInvariant());
    }

    public bool IsValidFileSize(long fileSize)
    {
        return fileSize > 0 && fileSize <= MaxFileSizeBytes;
    }

    /// <summary>
    /// Deletes old avatar files for a user to save disk space.
    /// Keeps only the most recent avatar.
    /// </summary>
    private async Task DeleteOldAvatarsForUserAsync(string userId, CancellationToken cancellationToken)
    {
        try
        {
            var userAvatars = Directory.GetFiles(_storagePath, $"{userId}_*.*")
                .OrderByDescending(f => File.GetCreationTimeUtc(f))
                .Skip(0) // Keep 0 old avatars (delete all before uploading new one)
                .ToList();

            foreach (var oldAvatar in userAvatars)
            {
                await Task.Run(() => File.Delete(oldAvatar), cancellationToken);
                _logger.LogDebug("Deleted old avatar: {FileName}", Path.GetFileName(oldAvatar));
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete old avatars for user {UserId}", userId);
            // Don't throw - this is cleanup, shouldn't fail the upload
        }
    }

    /// <summary>
    /// Gets file extension based on content type.
    /// </summary>
    private static string GetExtension(string contentType)
    {
        return contentType.ToLowerInvariant() switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            _ => ".jpg"
        };
    }
}
