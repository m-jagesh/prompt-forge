namespace PromptVault.Domain.Enums;

/// <summary>
/// Defines the format type for prompt content.
/// SPEC-029: Rich Text &amp; Markdown Support.
/// </summary>
public enum ContentFormat
{
    /// <summary>
    /// Plain text content with no formatting (default).
    /// Displayed in monospace font without rendering.
    /// </summary>
    PlainText = 0,

    /// <summary>
    /// Markdown-formatted content.
    /// Rendered client-side with safe HTML output.
    /// </summary>
    Markdown = 1
}
