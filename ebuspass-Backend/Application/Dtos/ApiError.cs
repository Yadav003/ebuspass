namespace ebuspass_Backend.Application.Dtos;

public sealed record ApiError(
    string Message,
    IReadOnlyDictionary<string, string[]>? Errors = null);
