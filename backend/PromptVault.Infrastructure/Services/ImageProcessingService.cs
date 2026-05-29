using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for processing and optimizing avatar images.
/// FEATURE_026: Avatar upload - Image processing and optimization.
/// </summary>
public class ImageProcessingService
{
    private readonly ILogger<ImageProcessingService> _logger;
    private static readonly int[] ThumbnailSizes = { 64, 128, 256 }; // Small, Medium, Large

    public ImageProcessingService(ILogger<ImageProcessingService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Processes an uploaded avatar image: validates, resizes, and optimizes.
    /// </summary>
    /// <param name="inputStream">Original image stream</param>
    /// <param name="outputStream">Stream to write processed image to</param>
    /// <param name="format">Image format (jpeg, png, webp)</param>
    /// <param name="maxSize">Maximum dimension in pixels (default 512)</param>
    /// <returns>True if processing succeeded</returns>
    public async Task<bool> ProcessAvatarAsync(
        Stream inputStream,
        Stream outputStream,
        string format,
        int maxSize = 512)
    {
        try
        {
            using var image = await Image.LoadAsync(inputStream);

            // Resize if larger than maxSize
            if (image.Width > maxSize || image.Height > maxSize)
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(maxSize, maxSize),
                    Mode = ResizeMode.Max, // Maintain aspect ratio
                    Sampler = KnownResamplers.Lanczos3 // High quality
                }));
            }

            // Ensure square crop for avatars (centered)
            var minDimension = Math.Min(image.Width, image.Height);
            if (image.Width != image.Height)
            {
                image.Mutate(x => x.Crop(new Rectangle(
                    (image.Width - minDimension) / 2,
                    (image.Height - minDimension) / 2,
                    minDimension,
                    minDimension
                )));
            }

            // Save with appropriate format and quality
            await SaveImageAsync(image, outputStream, format);

            _logger.LogDebug("Processed avatar image. Final size: {Width}x{Height}, Format: {Format}",
                image.Width, image.Height, format);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process avatar image");
            return false;
        }
    }

    /// <summary>
    /// Generates multiple thumbnail sizes from a source image.
    /// </summary>
    /// <param name="sourceStream">Source image stream</param>
    /// <param name="outputPath">Base output path (without size suffix)</param>
    /// <param name="format">Image format</param>
    /// <returns>Dictionary of size to file path</returns>
    public async Task<Dictionary<int, string>> GenerateThumbnailsAsync(
        Stream sourceStream,
        string outputPath,
        string format)
    {
        var thumbnails = new Dictionary<int, string>();

        try
        {
            using var image = await Image.LoadAsync(sourceStream);

            foreach (var size in ThumbnailSizes)
            {
                var thumbnailPath = $"{outputPath}_{size}.{GetExtension(format)}";

                using var thumbnail = image.Clone(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(size, size),
                    Mode = ResizeMode.Crop,
                    Sampler = KnownResamplers.Lanczos3
                }));

                await using var fileStream = File.Create(thumbnailPath);
                await SaveImageAsync(thumbnail, fileStream, format);

                thumbnails[size] = thumbnailPath;

                _logger.LogDebug("Generated thumbnail: {Size}x{Size} -> {Path}", size, size, thumbnailPath);
            }

            return thumbnails;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate thumbnails");
            return thumbnails;
        }
    }

    /// <summary>
    /// Validates that a stream contains a valid image.
    /// </summary>
    /// <param name="stream">Image stream to validate</param>
    /// <returns>True if valid image</returns>
    public async Task<bool> ValidateImageAsync(Stream stream)
    {
        try
        {
            var info = await Image.IdentifyAsync(stream);
            
            // Reset stream position for subsequent reads
            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            // Check dimensions (min 64x64, max 4096x4096)
            if (info.Width < 64 || info.Height < 64)
            {
                _logger.LogWarning("Image too small: {Width}x{Height}", info.Width, info.Height);
                return false;
            }

            if (info.Width > 4096 || info.Height > 4096)
            {
                _logger.LogWarning("Image too large: {Width}x{Height}", info.Width, info.Height);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Invalid image file");
            return false;
        }
    }

    /// <summary>
    /// Saves an image to a stream with appropriate encoder settings.
    /// </summary>
    private static async Task SaveImageAsync(Image image, Stream outputStream, string format)
    {
        switch (format.ToLowerInvariant())
        {
            case "image/jpeg":
            case "jpeg":
            case "jpg":
                await image.SaveAsJpegAsync(outputStream, new JpegEncoder
                {
                    Quality = 85 // Good balance of quality and size
                });
                break;

            case "image/png":
            case "png":
                await image.SaveAsPngAsync(outputStream, new PngEncoder
                {
                    CompressionLevel = PngCompressionLevel.BestCompression
                });
                break;

            case "image/webp":
            case "webp":
                await image.SaveAsWebpAsync(outputStream, new WebpEncoder
                {
                    Quality = 85,
                    FileFormat = WebpFileFormatType.Lossy
                });
                break;

            default:
                // Default to JPEG
                await image.SaveAsJpegAsync(outputStream, new JpegEncoder { Quality = 85 });
                break;
        }
    }

    /// <summary>
    /// Gets file extension for image format.
    /// </summary>
    private static string GetExtension(string format)
    {
        return format.ToLowerInvariant() switch
        {
            "image/jpeg" or "jpeg" => "jpg",
            "image/png" or "png" => "png",
            "image/webp" or "webp" => "webp",
            _ => "jpg"
        };
    }
}
