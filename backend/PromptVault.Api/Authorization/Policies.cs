using Microsoft.AspNetCore.Authorization;

namespace PromptVault.Api.Authorization;

public static class Policies
{
    public const string ViewAuditEvents = "ViewAuditEvents";
    public const string MetricsAccess = "MetricsAccess";
    public const string PromptOwnership = "PromptOwnership";
    public const string AdminOnly = "AdminOnly";

    public static void AddPolicies(AuthorizationOptions options)
    {
        options.AddPolicy(ViewAuditEvents, p => p.RequireRole(Roles.Admin, Roles.Auditor));
        options.AddPolicy(MetricsAccess, p => p.RequireRole(Roles.Admin));
        options.AddPolicy(AdminOnly, p => p.RequireRole(Roles.Admin));

        // Phase 3: Task 3.3 - Re-enabled PromptOwnership policy (Nov 4, 2025)
        // PromptOwnership policy: Allows both authenticated users and anonymous sessions
        // The handler will verify ownership via either user ID or session ID
        options.AddPolicy(
            PromptOwnership,
            p =>
            {
                p.Requirements.Add(new PromptOwnershipRequirement());
                // Allow anonymous access - the handler will validate ownership
                p.RequireAssertion(context => true); // This allows the policy to run for anonymous users
            }
        );
    }
}
