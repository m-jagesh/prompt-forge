using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for detecting and processing user mentions in text.
/// FEATURE_026: User mentions (@username) in comments.
/// </summary>
public class UserMentionService : IUserMentionService
{
    private readonly PromptVaultDbContext _context;
    
    // Matches @username (letters, numbers, underscores, 3-30 chars)
    private static readonly Regex MentionRegex = new(@"@([a-zA-Z0-9_]{3,30})\b", RegexOptions.Compiled);

    public UserMentionService(PromptVaultDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Detects all @username mentions in the provided text and validates them against real users.
    /// </summary>
    public async Task<List<UserMention>> DetectMentionsAsync(string text, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
            return new List<UserMention>();

        var matches = MentionRegex.Matches(text);
        if (matches.Count == 0)
            return new List<UserMention>();

        // Extract unique usernames
        var usernames = matches
            .Select(m => m.Groups[1].Value.ToLower())
            .Distinct()
            .ToList();

        // Validate usernames against database (only public profiles)
        // CS-41246: Only include users with public profiles to prevent 404 on click
        var validUsers = await _context.Auth0Users
            .Where(u => usernames.Contains(u.NormalizedUserName!.ToLower()) && u.IsPublic)
            .Select(u => new { u.Id, u.UserName })
            .ToListAsync(cancellationToken);

        var userLookup = validUsers.ToDictionary(
            u => u.UserName!.ToLower(),
            u => (Id: u.Id, Username: u.UserName!)
        );

        // Create UserMention objects for valid mentions
        var mentions = new List<UserMention>();
        foreach (Match match in matches)
        {
            var username = match.Groups[1].Value;
            if (userLookup.TryGetValue(username.ToLower(), out var user))
            {
                mentions.Add(UserMention.Create(
                    user.Id,
                    user.Username,
                    match.Index,
                    match.Length
                ));
            }
        }

        return mentions;
    }

    /// <summary>
    /// Searches for usernames matching the query (for autocomplete).
    /// </summary>
    public async Task<List<string>> SearchUsernamesAsync(string query, int limit = 10, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            return new List<string>();

        var normalizedQuery = query.ToLower();

        var usernames = await _context.Auth0Users
            .Where(u => u.NormalizedUserName!.ToLower().StartsWith(normalizedQuery))
            .OrderBy(u => u.UserName)
            .Take(limit)
            .Select(u => u.UserName!)
            .ToListAsync(cancellationToken);

        return usernames;
    }
}
