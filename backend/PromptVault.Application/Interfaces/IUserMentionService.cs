using PromptVault.Domain.ValueObjects;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for detecting and processing user mentions in text.
/// FEATURE_026: User mentions (@username) in comments.
/// </summary>
public interface IUserMentionService
{
    Task<List<UserMention>> DetectMentionsAsync(string text, CancellationToken cancellationToken = default);
    Task<List<string>> SearchUsernamesAsync(string query, int limit = 10, CancellationToken cancellationToken = default);
}
