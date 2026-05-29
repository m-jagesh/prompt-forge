using PromptVault.Domain.Common;
using PromptVault.Domain.Enums;
using PromptVault.Domain.Events;
using PromptVault.Domain.Exceptions;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Prompts;

/// <summary>
/// Represents a user-submitted AI prompt aggregate root with rich domain behavior.
/// Encapsulates all business rules related to prompt creation, modification, voting, rating, and moderation.
/// </summary>
public sealed class Prompt : AggregateRoot<PromptId>
{
    private Title _title;
    private PromptText _promptText;
    private Description _description;
    private PromptMetadata _metadata;
    private PromptOwnership _ownership;
    private ModerationInfo _moderationInfo;
    private ContentFormat _contentFormat;
    private string? _ownerEmail;
    private int _viewCount;
    private int _copyCount;
    private int _commentCount;
    private decimal? _averageRating;
    private int _ratingCount;

    /// <summary>
    /// Gets the prompt title.
    /// </summary>
    public Title Title => _title;

    /// <summary>
    /// Gets the actual prompt content.
    /// </summary>
    public PromptText PromptText => _promptText;

    /// <summary>
    /// Gets the optional detailed description.
    /// </summary>
    public Description Description => _description;

    /// <summary>
    /// Gets the optional metadata (prompt type, target models, languages, tags).
    /// </summary>
    public PromptMetadata Metadata => _metadata;

    /// <summary>
    /// Gets the ownership information (author session, owner user, owner name).
    /// </summary>
    public PromptOwnership Ownership => _ownership;

    /// <summary>
    /// Gets the content format type (PlainText or Markdown).
    /// SPEC-029: Rich Text &amp; Markdown Support.
    /// </summary>
    public ContentFormat ContentFormat => _contentFormat;

    /// <summary>
    /// Gets the email address of the owner (optional, for authenticated users).
    /// </summary>
    public string? OwnerEmail => _ownerEmail;

    /// <summary>
    /// Gets the moderation information (hidden status, reason, moderator).
    /// </summary>
    public ModerationInfo ModerationInfo => _moderationInfo;

    /// <summary>
    /// Gets the number of times this prompt has been viewed.
    /// </summary>
    public int ViewCount => _viewCount;

    /// <summary>
    /// Gets the number of times this prompt has been copied.
    /// </summary>
    public int CopyCount => _copyCount;

    /// <summary>
    /// Gets the number of comments on this prompt.
    /// </summary>
    public int CommentCount => _commentCount;

    /// <summary>
    /// Gets the average star rating (1-5 scale).
    /// </summary>
    public decimal? AverageRating => _averageRating;

    /// <summary>
    /// Gets the total number of star ratings submitted.
    /// </summary>
    public int RatingCount => _ratingCount;

    // Private constructor for EF Core
    private Prompt() : base(PromptId.NewId())
    {
        _title = null!;
        _promptText = null!;
        _description = null!;
        _metadata = null!;
        _ownership = null!;
        _moderationInfo = null!;
        _contentFormat = ContentFormat.PlainText; // Default to plain text
    }

    private Prompt(
        PromptId id,
        Title title,
        PromptText promptText,
        Description description,
        PromptMetadata metadata,
        PromptOwnership ownership,
        ContentFormat contentFormat = ContentFormat.PlainText)
        : base(id)
    {
        _title = title ?? throw new ArgumentNullException(nameof(title));
        _promptText = promptText ?? throw new ArgumentNullException(nameof(promptText));
        _description = description ?? throw new ArgumentNullException(nameof(description));
        _metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
        _ownership = ownership ?? throw new ArgumentNullException(nameof(ownership));
        _moderationInfo = ModerationInfo.NotModerated();
        _contentFormat = contentFormat;
        _viewCount = 0;
        _copyCount = 0;
        _averageRating = null;
        _ratingCount = 0;
    }

    #region Factory Methods

    /// <summary>
    /// Creates a new prompt from an authenticated user.
    /// </summary>
    /// <param name="title">The prompt title.</param>
    /// <param name="promptText">The prompt content.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="metadata">Optional metadata.</param>
    /// <param name="ownerUserId">The user ID of the creator.</param>
    /// <param name="ownerName">The display name of the creator.</param>
    /// <param name="ownerEmail">The email address of the creator.</param>
    /// <param name="contentFormat">The content format (default: PlainText).</param>
    /// <returns>New prompt instance.</returns>
    public static Prompt CreateByUser(
        Title title,
        PromptText promptText,
        Description description,
        PromptMetadata metadata,
        string ownerUserId,
        string? ownerName = null,
        string? ownerEmail = null,
        ContentFormat contentFormat = ContentFormat.PlainText)
    {
        var ownership = PromptOwnership.FromUser(ownerUserId, ownerName);
        var prompt = new Prompt(PromptId.NewId(), title, promptText, description, metadata, ownership, contentFormat);
        prompt._ownerEmail = ownerEmail;

        prompt.AddDomainEvent(new PromptCreatedEvent(
            prompt.Id,
            title,
            ownerUserId));

        return prompt;
    }

    #endregion

    #region Content Update Methods

    /// <summary>
    /// Updates the prompt's content. Only the owner can update.
    /// </summary>
    /// <param name="newTitle">The new title (if changed).</param>
    /// <param name="newPromptText">The new prompt text (if changed).</param>
    /// <param name="newDescription">The new description (if changed).</param>
    /// <param name="newMetadata">The new metadata (if changed).</param>
    /// <param name="requestorUserId">The user ID of the requestor.</param>
    /// <param name="newContentFormat">The new content format (if changed).</param>
    /// <exception cref="PromptEditNotAllowedException">Thrown if requestor is not the owner.</exception>
    public void Update(
        Title? newTitle,
        PromptText? newPromptText,
        Description? newDescription,
        PromptMetadata? newMetadata,
        string requestorUserId,
        ContentFormat? newContentFormat = null)
    {
        // Verify ownership
        if (!IsOwnedBy(requestorUserId))
            throw new PromptEditNotAllowedException(Id, "Only the owner can edit this prompt.");

        var hasContentChange = false;
        var titleChanged = newTitle != null && !_title.Equals(newTitle);
        var textChanged = newPromptText != null && !_promptText.Equals(newPromptText);
        var formatChanged = newContentFormat.HasValue && _contentFormat != newContentFormat.Value;

        if (titleChanged)
        {
            _title = newTitle!;
            hasContentChange = true;
        }

        if (textChanged)
        {
            _promptText = newPromptText!;
            hasContentChange = true;
        }

        if (formatChanged)
        {
            _contentFormat = newContentFormat!.Value;
            hasContentChange = true;
        }

        if (newDescription != null && !_description.Equals(newDescription))
        {
            _description = newDescription;
        }

        if (newMetadata != null && !_metadata.Equals(newMetadata))
        {
            _metadata = newMetadata;
        }

        if (hasContentChange || newDescription != null || newMetadata != null)
        {
            MarkAsUpdated();
            AddDomainEvent(new PromptUpdatedEvent(Id, newTitle, newPromptText, titleChanged || textChanged || formatChanged));
        }
    }

    #endregion

    #region Rating Methods

    /// <summary>
    /// Adds or updates a star rating for this prompt.
    /// </summary>
    /// <param name="ratingValue">The rating value (1-5).</param>
    /// <param name="isNewRating">Whether this is a new rating (vs. updating existing).</param>
    public void Rate(Rating ratingValue, bool isNewRating)
    {
        if (isNewRating)
            _ratingCount++;

        // Note: The actual average calculation will be done by the repository
        // after querying all ratings. This method just raises the event.

        AddDomainEvent(new PromptRatedEvent(
            Id,
            ratingValue,
            _averageRating ?? 0,
            _ratingCount));
    }

    /// <summary>
    /// Updates the cached average rating. Called by application service after recalculation.
    /// </summary>
    /// <param name="newAverage">The new average rating.</param>
    /// <param name="newCount">The new rating count.</param>
    public void UpdateAverageRating(decimal? newAverage, int newCount)
    {
        _averageRating = newAverage;
        _ratingCount = newCount;
    }

    #endregion

    #region Engagement Methods

    /// <summary>
    /// Records a view of this prompt (anonymous users allowed).
    /// </summary>
    /// <param name="viewerSessionId">The session ID of the viewer.</param>
    public void RecordView(Guid viewerSessionId)
    {
        _viewCount++;

        AddDomainEvent(new PromptViewedEvent(Id, viewerSessionId, _viewCount));
    }

    /// <summary>
    /// Records a copy of this prompt to clipboard (authenticated users only).
    /// </summary>
    public void RecordCopy()
    {
        _copyCount++;

        AddDomainEvent(new PromptCopiedEvent(Id, _copyCount));
    }

    #endregion

    #region Ownership Methods

    /// <summary>
    /// Checks if this prompt is owned by the specified user.
    /// </summary>
    /// <param name="userId">The user ID to check.</param>
    /// <returns>True if owned, false otherwise.</returns>
    public bool IsOwnedBy(string userId)
    {
        return !string.IsNullOrWhiteSpace(userId) && _ownership.IsOwnedByUser(userId);
    }

    #endregion

    #region Moderation Methods

    /// <summary>
    /// Hides this prompt from public view. Only moderators/admins can hide.
    /// </summary>
    /// <param name="reason">The reason for hiding.</param>
    /// <param name="moderatorUserId">The user ID of the moderator.</param>
    /// <exception cref="InvalidOperationException">Thrown if prompt is already hidden.</exception>
    public void Hide(string reason, string moderatorUserId)
    {
        _moderationInfo = _moderationInfo.Hide(reason, moderatorUserId);

        AddDomainEvent(new PromptHiddenEvent(Id, reason, moderatorUserId, DateTime.UtcNow));
    }

    /// <summary>
    /// Unhides this prompt, making it visible again. Only moderators/admins can unhide.
    /// </summary>
    /// <param name="moderatorUserId">The user ID of the moderator.</param>
    /// <exception cref="InvalidOperationException">Thrown if prompt is not hidden.</exception>
    public void Unhide(string moderatorUserId)
    {
        _moderationInfo = _moderationInfo.Unhide();

        AddDomainEvent(new PromptUnhiddenEvent(Id, moderatorUserId));
    }

    /// <summary>
    /// Checks if this prompt is visible (not hidden).
    /// </summary>
    /// <returns>True if visible, false if hidden.</returns>
    public bool IsVisible() => !_moderationInfo.IsHidden;

    #endregion

    #region Comment Tracking Methods

    /// <summary>
    /// Increments the comment count when a new comment is added to this prompt.
    /// Called by domain event handler when CommentCreatedEvent is raised.
    /// Note: UpdatedAt is NOT modified for counter-only changes (handled by AuditInterceptor exclusion list).
    /// </summary>
    public void IncrementCommentCount()
    {
        _commentCount++;
    }

    /// <summary>
    /// Decrements the comment count when a comment is deleted from this prompt.
    /// Called by domain event handler when CommentDeletedEvent is raised.
    /// Note: UpdatedAt is NOT modified for counter-only changes (handled by AuditInterceptor exclusion list).
    /// </summary>
    public void DecrementCommentCount()
    {
        if (_commentCount > 0)
        {
            _commentCount--;
        }
    }

    #endregion
}
