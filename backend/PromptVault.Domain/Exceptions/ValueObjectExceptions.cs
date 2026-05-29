namespace PromptVault.Domain.Exceptions;

/// <summary>
/// Exception thrown when a Title value object fails validation.
/// </summary>
public sealed class InvalidTitleException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidTitleException"/> class.
    /// </summary>
    /// <param name="message">The error message</param>
    public InvalidTitleException(string message) : base(message)
    {
    }
}

/// <summary>
/// Exception thrown when a PromptText value object fails validation.
/// </summary>
public sealed class InvalidPromptTextException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidPromptTextException"/> class.
    /// </summary>
    /// <param name="message">The error message</param>
    public InvalidPromptTextException(string message) : base(message)
    {
    }
}

/// <summary>
/// Exception thrown when a Description value object fails validation.
/// </summary>
public sealed class InvalidDescriptionException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidDescriptionException"/> class.
    /// </summary>
    /// <param name="message">The error message</param>
    public InvalidDescriptionException(string message) : base(message)
    {
    }
}

/// <summary>
/// Exception thrown when a Rating value object fails validation.
/// </summary>
public sealed class InvalidRatingException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidRatingException"/> class.
    /// </summary>
    /// <param name="message">The error message</param>
    public InvalidRatingException(string message) : base(message)
    {
    }
}
