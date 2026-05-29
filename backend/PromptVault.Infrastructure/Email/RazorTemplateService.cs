using System.Text;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;
using RazorLight;

namespace PromptVault.Infrastructure.Email;

/// <summary>
/// Service for rendering email templates using RazorLight engine.
/// Implements template compilation, caching, and HTML-to-text conversion.
/// </summary>
public class RazorTemplateService : IEmailTemplateService
{
    private readonly RazorLightEngine _engine;
    private readonly ILogger<RazorTemplateService> _logger;

    public RazorTemplateService(ILogger<RazorTemplateService> logger)
    {
        _logger = logger;

        // Initialize RazorLight engine with embedded resources
        var engineBuilder = new RazorLightEngineBuilder()
            .UseEmbeddedResourcesProject(typeof(RazorTemplateService).Assembly, "PromptVault.Infrastructure.Templates.Emails")
            .UseMemoryCachingProvider()
            .Build();

        _engine = engineBuilder;
    }

    /// <summary>
    /// Renders an email template with the specified model.
    /// </summary>
    public async Task<string> RenderTemplateAsync<TModel>(
        string templateName,
        TModel model,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var templateKey = $"{templateName}.cshtml";
            var result = await _engine.CompileRenderAsync(templateKey, model);
            
            _logger.LogDebug("Successfully rendered template {TemplateName}", templateName);
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to render template {TemplateName}", templateName);
            throw new InvalidOperationException($"Failed to render email template '{templateName}'. See inner exception for details.", ex);
        }
    }

    /// <summary>
    /// Renders an email template and returns both HTML and plain text versions.
    /// </summary>
    public async Task<(string HtmlBody, string TextBody)> RenderEmailTemplateAsync<TModel>(
        string templateName,
        TModel model,
        CancellationToken cancellationToken = default)
    {
        var htmlBody = await RenderTemplateAsync(templateName, model, cancellationToken);
        var textBody = ConvertHtmlToPlainText(htmlBody);

        return (htmlBody, textBody);
    }

    /// <summary>
    /// Converts HTML to plain text by removing tags and decoding entities.
    /// Simple implementation - for production, consider using HtmlAgilityPack or AngleSharp.
    /// </summary>
    private string ConvertHtmlToPlainText(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        // Remove script and style tags with their content
        html = System.Text.RegularExpressions.Regex.Replace(html, @"<script[^>]*?>.*?</script>", string.Empty, System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Singleline);
        html = System.Text.RegularExpressions.Regex.Replace(html, @"<style[^>]*?>.*?</style>", string.Empty, System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Singleline);

        // Replace <br> and <p> tags with newlines
        html = System.Text.RegularExpressions.Regex.Replace(html, @"<br\s*/?>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        html = System.Text.RegularExpressions.Regex.Replace(html, @"</p>", "\n\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        // Remove all remaining HTML tags
        html = System.Text.RegularExpressions.Regex.Replace(html, @"<[^>]+>", string.Empty);

        // Decode HTML entities
        html = System.Net.WebUtility.HtmlDecode(html);

        // Clean up excessive whitespace
        html = System.Text.RegularExpressions.Regex.Replace(html, @"[ \t]+", " "); // Multiple spaces to single space
        html = System.Text.RegularExpressions.Regex.Replace(html, @"\n\s*\n\s*\n", "\n\n"); // Multiple newlines to double newline

        return html.Trim();
    }
}
