namespace ebuspass_Backend.Application.Dtos;

public sealed record RegistrationResponse(
    Guid UserId,
    string Status,
    string Message);
