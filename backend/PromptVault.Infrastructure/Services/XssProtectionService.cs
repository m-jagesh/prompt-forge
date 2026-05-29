using Ganss.Xss;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Implementation of XSS protection using HtmlSanitizer
/// FEATURE_027: Security Enhancements - XSS Prevention
/// SPEC-029: Enhanced for Markdown support
/// </summary>
public class XssProtectionService : IXssProtectionService
{
    private readonly HtmlSanitizer _sanitizer;
    private readonly HtmlSanitizer _markdownSanitizer;
    private readonly ILogger<XssProtectionService> _logger;

    public XssProtectionService(ILogger<XssProtectionService> logger)
    {
        _logger = logger;
        _sanitizer = new HtmlSanitizer();
        _markdownSanitizer = new HtmlSanitizer();
        ConfigureSanitizer();
        ConfigureMarkdownSanitizer();
    }

    private void ConfigureSanitizer()
    {
        // Clear default allowed tags and start with a safe subset
        _sanitizer.AllowedTags.Clear();

        // Allow safe formatting tags
        _sanitizer.AllowedTags.Add("p");
        _sanitizer.AllowedTags.Add("br");
        _sanitizer.AllowedTags.Add("strong");
        _sanitizer.AllowedTags.Add("b");
        _sanitizer.AllowedTags.Add("em");
        _sanitizer.AllowedTags.Add("i");
        _sanitizer.AllowedTags.Add("u");
        _sanitizer.AllowedTags.Add("ul");
        _sanitizer.AllowedTags.Add("ol");
        _sanitizer.AllowedTags.Add("li");
        _sanitizer.AllowedTags.Add("code");
        _sanitizer.AllowedTags.Add("pre");
        _sanitizer.AllowedTags.Add("blockquote");
        _sanitizer.AllowedTags.Add("h1");
        _sanitizer.AllowedTags.Add("h2");
        _sanitizer.AllowedTags.Add("h3");
        _sanitizer.AllowedTags.Add("h4");
        _sanitizer.AllowedTags.Add("h5");
        _sanitizer.AllowedTags.Add("h6");
        _sanitizer.AllowedTags.Add("a");
        _sanitizer.AllowedTags.Add("span");
        _sanitizer.AllowedTags.Add("div");

        // Allow safe attributes
        _sanitizer.AllowedAttributes.Clear();
        _sanitizer.AllowedAttributes.Add("href"); // For links
        _sanitizer.AllowedAttributes.Add("title");
        _sanitizer.AllowedAttributes.Add("alt");
        _sanitizer.AllowedAttributes.Add("class"); // For styling

        // Allow safe URL schemes
        _sanitizer.AllowedSchemes.Clear();
        _sanitizer.AllowedSchemes.Add("http");
        _sanitizer.AllowedSchemes.Add("https");
        _sanitizer.AllowedSchemes.Add("mailto");

        // Block dangerous elements
        // These are blocked by default, but explicitly listing for clarity:
        // - script, iframe, object, embed, applet
        // - form, input, button
        // - style (inline styles)
        // - meta, link
        // - on* event handlers (onclick, onerror, etc.)

        // Additional security settings
        _sanitizer.AllowDataAttributes = false; // Block data-* attributes
        _sanitizer.KeepChildNodes = true; // Keep text content even if parent tag is removed
        _sanitizer.AllowedCssProperties.Clear(); // Block all inline CSS
    }

    /// <summary>
    /// Configure sanitizer specifically for markdown-rendered HTML.
    /// SPEC-029: Rich Text & Markdown Support.
    /// Allows only safe HTML tags produced by markdown rendering.
    /// </summary>
    private void ConfigureMarkdownSanitizer()
    {
        // Clear all and allow only markdown-safe tags
        _markdownSanitizer.AllowedTags.Clear();

        // Paragraph and line breaks
        _markdownSanitizer.AllowedTags.Add("p");
        _markdownSanitizer.AllowedTags.Add("br");

        // Text formatting
        _markdownSanitizer.AllowedTags.Add("strong");
        _markdownSanitizer.AllowedTags.Add("em");

        // Code blocks
        _markdownSanitizer.AllowedTags.Add("code");
        _markdownSanitizer.AllowedTags.Add("pre");

        // Lists
        _markdownSanitizer.AllowedTags.Add("ul");
        _markdownSanitizer.AllowedTags.Add("ol");
        _markdownSanitizer.AllowedTags.Add("li");

        // Headings
        _markdownSanitizer.AllowedTags.Add("h1");
        _markdownSanitizer.AllowedTags.Add("h2");
        _markdownSanitizer.AllowedTags.Add("h3");
        _markdownSanitizer.AllowedTags.Add("h4");
        _markdownSanitizer.AllowedTags.Add("h5");
        _markdownSanitizer.AllowedTags.Add("h6");

        // Links and quotes
        _markdownSanitizer.AllowedTags.Add("a");
        _markdownSanitizer.AllowedTags.Add("blockquote");

        // Horizontal rule
        _markdownSanitizer.AllowedTags.Add("hr");

        // Allow only safe attributes
        _markdownSanitizer.AllowedAttributes.Clear();
        _markdownSanitizer.AllowedAttributes.Add("href"); // For links
        _markdownSanitizer.AllowedAttributes.Add("title"); // For link titles
        _markdownSanitizer.AllowedAttributes.Add("class"); // For code syntax highlighting classes

        // Allow only safe URL schemes (block javascript:, data:, etc.)
        _markdownSanitizer.AllowedSchemes.Clear();
        _markdownSanitizer.AllowedSchemes.Add("http");
        _markdownSanitizer.AllowedSchemes.Add("https");
        _markdownSanitizer.AllowedSchemes.Add("mailto");

        // Security settings - be strict for markdown
        _markdownSanitizer.AllowDataAttributes = false; // Block data-* attributes
        _markdownSanitizer.KeepChildNodes = true; // Keep text content even if parent tag is removed
        _markdownSanitizer.AllowedCssProperties.Clear(); // Block all inline CSS

        // Explicitly block dangerous tags (defense in depth)
        // Note: These are already blocked by not being in AllowedTags, but explicit for clarity
        _markdownSanitizer.RemovingTag += (sender, args) =>
        {
            var dangerousTags = new[] { "script", "iframe", "object", "embed", "form", "input", "style", "meta", "link" };
            if (dangerousTags.Contains(args.Tag.TagName.ToLowerInvariant()))
            {
                _logger.LogWarning(
                    "Blocked dangerous tag in markdown HTML: {TagName}",
                    args.Tag.TagName
                );
            }
        };
    }

    public string Sanitize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return input;
        }

        try
        {
            // Check for potentially malicious content before sanitizing
            if (IsPotentiallyMalicious(input))
            {
                _logger.LogWarning(
                    "Potentially malicious content detected and sanitized. Length: {Length}, Preview: {Preview}",
                    input.Length,
                    input.Length > 100 ? input.Substring(0, 100) + "..." : input
                );
            }

            var sanitized = _sanitizer.Sanitize(input);
            return sanitized;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sanitizing input. Returning empty string.");
            return string.Empty;
        }
    }

    /// <summary>
    /// Sanitize HTML content rendered from markdown.
    /// SPEC-029: Rich Text & Markdown Support.
    /// </summary>
    public string SanitizeMarkdownHtml(string renderedHtml)
    {
        if (string.IsNullOrWhiteSpace(renderedHtml))
        {
            return renderedHtml;
        }

        try
        {
            // Check for potentially malicious content before sanitizing
            if (IsPotentiallyMalicious(renderedHtml))
            {
                _logger.LogWarning(
                    "Potentially malicious content detected in markdown HTML and sanitized. Length: {Length}",
                    renderedHtml.Length
                );
            }

            var sanitized = _markdownSanitizer.Sanitize(renderedHtml);

            // Additional validation: ensure no event handlers slipped through
            if (ContainsEventHandlers(sanitized))
            {
                _logger.LogError(
                    "Event handlers detected in sanitized markdown HTML. Stripping all attributes."
                );
                // If event handlers are detected, strip more aggressively
                sanitized = StripAllAttributes(sanitized);
            }

            return sanitized;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sanitizing markdown HTML. Returning empty string.");
            return string.Empty;
        }
    }

    /// <summary>
    /// Check if HTML contains event handler attributes.
    /// </summary>
    private bool ContainsEventHandlers(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return false;
        }

        var lowerHtml = html.ToLowerInvariant();
        var eventHandlers = new[]
        {
            "onload=", "onerror=", "onclick=", "onmouseover=", "onmouseout=",
            "onfocus=", "onblur=", "onchange=", "onsubmit=", "onkeydown=",
            "onkeyup=", "onkeypress=", "ondblclick=", "oncontextmenu="
        };

        return eventHandlers.Any(handler => lowerHtml.Contains(handler));
    }

    /// <summary>
    /// Strip all attributes from HTML (fallback sanitization).
    /// </summary>
    private string StripAllAttributes(string html)
    {
        var strictSanitizer = new HtmlSanitizer();
        strictSanitizer.AllowedTags.Clear();

        // Copy allowed tags from markdown sanitizer
        foreach (var tag in _markdownSanitizer.AllowedTags)
        {
            strictSanitizer.AllowedTags.Add(tag);
        }

        // But clear all attributes for maximum safety
        strictSanitizer.AllowedAttributes.Clear();

        return strictSanitizer.Sanitize(html);
    }

    public bool IsPotentiallyMalicious(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var lowerInput = input.ToLowerInvariant();

        // Check for common XSS patterns
        var dangerousPatterns = new[]
        {
            "<script",
            "javascript:",
            "onerror=",
            "onload=",
            "onclick=",
            "onmouseover=",
            "onfocus=",
            "<iframe",
            "<object",
            "<embed",
            "<applet",
            "eval(",
            "expression(",
            "vbscript:",
            "data:text/html",
            "<meta",
            "<link",
            "document.cookie",
            "document.write",
            "window.location",
            ".innerhtml",
            "<svg",
            "<img src=x onerror=",
        };

        foreach (var pattern in dangerousPatterns)
        {
            if (lowerInput.Contains(pattern))
            {
                return true;
            }
        }

        return false;
    }
}
