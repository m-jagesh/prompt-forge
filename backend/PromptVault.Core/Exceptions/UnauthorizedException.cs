namespace PromptVault.Core.Exceptions;

/// <summary>
/// Exception thrown when an operation is not authorized.
/// </summary>
public class UnauthorizedException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthorizedException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public UnauthorizedException(string message)
        : base(message, "UNAUTHORIZED")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthorizedException"/> class with a default message.
    /// </summary>
    public UnauthorizedException()
        : base("You are not authorized to perform this operation.", "UNAUTHORIZED")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthorizedException"/> class.
    /// </summary>
    /// <param name="resource">The resource being accessed.</param>
    /// <param name="operation">The operation being performed.</param>
    public UnauthorizedException(string resource, string operation)
        : base($"You are not authorized to {operation} {resource}.", "UNAUTHORIZED")
    {
    }
}
