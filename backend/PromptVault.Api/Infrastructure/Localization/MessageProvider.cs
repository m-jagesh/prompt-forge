using System.Globalization;
using System.Resources;

namespace PromptVault.Api.Infrastructure.Localization;

/// <summary>
/// Provides access to localized messages from resource files.
/// </summary>
public class MessageProvider : IMessageProvider
{
    private readonly ResourceManager _errorMessages;
    private readonly ResourceManager _logMessages;
    private readonly ResourceManager _validationMessages;
    private readonly ILogger<MessageProvider> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="MessageProvider"/> class.
    /// </summary>
    /// <param name="logger">Logger instance.</param>
    public MessageProvider(ILogger<MessageProvider> logger)
    {
        _logger = logger;
        
        // Initialize ResourceManagers for each resource file
        _errorMessages = new ResourceManager(
            "PromptVault.Api.Resources.ErrorMessages",
            typeof(MessageProvider).Assembly
        );
        
        _logMessages = new ResourceManager(
            "PromptVault.Api.Resources.LogMessages",
            typeof(MessageProvider).Assembly
        );
        
        _validationMessages = new ResourceManager(
            "PromptVault.Api.Resources.ValidationMessages",
            typeof(MessageProvider).Assembly
        );
    }

    /// <inheritdoc />
    public string GetErrorMessage(string key)
    {
        return GetMessage(_errorMessages, key, "ErrorMessages");
    }

    /// <inheritdoc />
    public string GetErrorMessage(string key, params object[] args)
    {
        var message = GetErrorMessage(key);
        return string.Format(message, args);
    }

    /// <inheritdoc />
    public string GetLogMessage(string key)
    {
        return GetMessage(_logMessages, key, "LogMessages");
    }

    /// <inheritdoc />
    public string GetLogMessage(string key, params object[] args)
    {
        var message = GetLogMessage(key);
        return string.Format(message, args);
    }

    /// <inheritdoc />
    public string GetValidationMessage(string key)
    {
        return GetMessage(_validationMessages, key, "ValidationMessages");
    }

    /// <inheritdoc />
    public string GetValidationMessage(string key, params object[] args)
    {
        var message = GetValidationMessage(key);
        return string.Format(message, args);
    }

    /// <summary>
    /// Gets a message from the specified ResourceManager.
    /// </summary>
    /// <param name="resourceManager">The ResourceManager to query.</param>
    /// <param name="key">The resource key.</param>
    /// <param name="resourceName">The resource file name (for logging).</param>
    /// <returns>The localized message, or the key if not found.</returns>
    private string GetMessage(ResourceManager resourceManager, string key, string resourceName)
    {
        try
        {
            var message = resourceManager.GetString(key, CultureInfo.CurrentCulture);
            
            if (message == null)
            {
                _logger.LogWarning(
                    "Resource key '{Key}' not found in {ResourceName}. Returning key as fallback.",
                    key,
                    resourceName
                );
                return key;
            }

            return message;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error retrieving resource key '{Key}' from {ResourceName}. Returning key as fallback.",
                key,
                resourceName
            );
            return key;
        }
    }
}
