using CRM.Medical.Application.Exceptions;

namespace CRM.Medical.Infrastructure.Common;

internal static class InputGuard
{
    public static string Required(string? value, string fieldName) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ApplicationBadRequestException($"{fieldName} is required.")
            : value.Trim();

    public static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
