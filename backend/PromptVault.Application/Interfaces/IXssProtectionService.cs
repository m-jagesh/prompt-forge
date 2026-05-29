namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for protecting against XSS (Cross-Site Scripting) attacks
/// FEATURE_027: Security Enhancements - XSS Prevention
/// SPEC-029: Enhanced for Markdown support
/// </summary>
public interface IXssProtectionService
{
    /// <summary>
    /// Sanitize HTML content, removing potentially dangerous scripts and tags.
    /// Used for plain text content.
    /// </summary>
    string Sanitize(string input);

    /// <summary>
    /// Sanitize HTML content rendered from markdown, allowing safe formatting tags.
    /// Permits: p, strong, em, code, pre, ul, ol, li, a, blockquote, h1-h6, br.
    /// Blocks: script, iframe, object, embed, event handlers.
    /// SPEC-029: Rich Text & Markdown Support.
    /// </summary>
    /// <param name="renderedHtml">The HTML output from markdown rendering</param>
    /// <returns>Sanitized HTML safe for display</returns>
    string SanitizeMarkdownHtml(string renderedHtml);

    /// <summary>
    /// Check if input contains potentially malicious content
    /// </summary>
    bool IsPotentiallyMalicious(string input);
}
