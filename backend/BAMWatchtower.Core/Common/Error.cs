namespace BAMWatchtower.Core.Common;

public record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error NotFound(string resource, object id) =>
        new($"{resource}.NotFound", $"{resource} with id '{id}' was not found.");

    public static Error Forbidden(string message = "You are not authorized to perform this action.") =>
        new("Auth.Forbidden", message);

    public static Error Validation(string field, string message) =>
        new($"Validation.{field}", message);

    public static Error Conflict(string message) =>
        new("Conflict", message);

    public static Error Unexpected(string context, string details) =>
        new($"{context}.Unexpected", details);
}
