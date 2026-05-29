using System.Resources;

namespace PromptVault.Api.Infrastructure.Localization;

/// <summary>
/// Interface for accessing localized messages from resource files.
/// </summary>
public interface IMessageProvider
{
    /// <summary>
    /// Gets an error message from the ErrorMessages resource file.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <returns>The localized error message.</returns>
    string GetErrorMessage(string key);

    /// <summary>
    /// Gets an error message with format arguments from the ErrorMessages resource file.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <param name="args">Format arguments.</param>
    /// <returns>The formatted localized error message.</returns>
    string GetErrorMessage(string key, params object[] args);

    /// <summary>
    /// Gets a log message from the LogMessages resource file.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <returns>The localized log message.</returns>
    string GetLogMessage(string key);

    /// <summary>
    /// Gets a log message with format arguments from the LogMessages resource file.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <param name="args">Format arguments.</param>
    /// <returns>The formatted localized log message.</returns>
    string GetLogMessage(string key, params object[] args);

    /// <summary>
    /// Gets a validation message from the ValidationMessages resource file.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <returns>The localized validation message.</returns>
    string GetValidationMessage(string key);

    /// <summary>
    /// Gets a validation message with format arguments from the ValidationMessages resource file.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <param name="args">Format arguments.</param>
    /// <returns>The formatted localized validation message.</returns>
    string GetValidationMessage(string key, params object[] args);
}
