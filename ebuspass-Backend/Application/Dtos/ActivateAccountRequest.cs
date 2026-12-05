namespace ebuspass_Backend.Application.Dtos;

public sealed record ActivateAccountRequest(
    string Email,
    string Token,
    string Password,
    string ConfirmPassword);
