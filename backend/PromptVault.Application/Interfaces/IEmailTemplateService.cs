namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for rendering email templates using Razor syntax.
/// </summary>
public interface IEmailTemplateService
{
    /// <summary>
    /// Renders an email template with the specified model.
    /// </summary>
    /// <typeparam name="TModel">The type of the view model.</typeparam>
    /// <param name="templateName">The name of the template (e.g., "Welcome", "CommentNotification").</param>
    /// <param name="model">The model to pass to the template.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The rendered HTML string.</returns>
    Task<string> RenderTemplateAsync<TModel>(
        string templateName,
        TModel model,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Renders an email template and returns both HTML and plain text versions.
    /// </summary>
    /// <typeparam name="TModel">The type of the view model.</typeparam>
    /// <param name="templateName">The name of the template (e.g., "Welcome", "CommentNotification").</param>
    /// <param name="model">The model to pass to the template.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A tuple containing (htmlBody, textBody).</returns>
    Task<(string HtmlBody, string TextBody)> RenderEmailTemplateAsync<TModel>(
        string templateName,
        TModel model,
        CancellationToken cancellationToken = default);
}
