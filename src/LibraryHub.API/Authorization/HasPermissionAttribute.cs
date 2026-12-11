using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace LibraryHub.API.Authorization;

[AttributeUsage(
    AttributeTargets.Class | AttributeTargets.Method,
    AllowMultiple = true,
    Inherited = true)]
public sealed class HasPermissionAttribute
    : AuthorizeAttribute
{
    public const string PolicyPrefix = "Permission:";

    public HasPermissionAttribute(
        string menuCode,
        PermissionAction action)
    {
        if (string.IsNullOrWhiteSpace(menuCode))
        {
            throw new ArgumentException(
                "Menu code is required.",
                nameof(menuCode));
        }

        if (menuCode.Contains(':'))
        {
            throw new ArgumentException(
                "Menu code cannot contain a colon.",
                nameof(menuCode));
        }

        if (!Enum.IsDefined(action))
        {
            throw new ArgumentOutOfRangeException(
                nameof(action));
        }

        Policy =
            $"{PolicyPrefix}{menuCode.Trim().ToUpperInvariant()}:{action}";
    }
}