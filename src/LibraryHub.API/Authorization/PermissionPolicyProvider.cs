using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace LibraryHub.API.Authorization;

public sealed class PermissionPolicyProvider
    : DefaultAuthorizationPolicyProvider
{
    public PermissionPolicyProvider(
        IOptions<AuthorizationOptions> options)
        : base(options)
    {
    }

    public override Task<AuthorizationPolicy?>
        GetPolicyAsync(string policyName)
    {
        if (!policyName.StartsWith(
            HasPermissionAttribute.PolicyPrefix,
            StringComparison.Ordinal))
        {
            return base.GetPolicyAsync(policyName);
        }

        var permissionName = policyName[
            HasPermissionAttribute.PolicyPrefix.Length..];

        var parts = permissionName.Split(':');

        if (parts.Length != 2 ||
            string.IsNullOrWhiteSpace(parts[0]) ||
            !Enum.TryParse<PermissionAction>(
                parts[1],
                ignoreCase: true,
                out var action) ||
            !Enum.IsDefined(action))
        {
            // Invalid permission policies must deny access.
            var denyPolicy =
                new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .RequireAssertion(_ => false)
                    .Build();

            return Task.FromResult<AuthorizationPolicy?>(
                denyPolicy);
        }

        var menuCode = parts[0];

        var policy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireClaim(
                "must_change_password",
                "false")
            .AddRequirements(
                new PermissionRequirement(
                    menuCode,
                    action))
            .Build();

        return Task.FromResult<AuthorizationPolicy?>(
            policy);
    }
}