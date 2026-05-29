using Microsoft.AspNetCore.Authorization;

namespace PromptVault.Api.Authorization;

/// <summary>
/// Authorization requirement for content creation actions.
/// Ensures only non-admin users can create prompts, comments, ratings, and votes.
/// Enforces the VERSION_1_3.md principle: "No Content Authorship - Admins cannot create prompts or comments"
/// </summary>
public class ContentCreationRequirement : IAuthorizationRequirement
{
    // Marker interface - no properties needed
    // Policy enforcement logic is handled by ContentCreationHandler
}
