using ebuspass_Backend.Application.Dtos;

namespace ebuspass_Backend.Application;

public interface IUserRegistrationService
{
    Task<IReadOnlyDictionary<string, string[]>> ValidateAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken);

    Task<RegistrationResponse> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<string, string[]>> ValidateActivationAsync(
        ActivateAccountRequest request,
        CancellationToken cancellationToken);

    Task ActivateAsync(
        ActivateAccountRequest request,
        CancellationToken cancellationToken);
}
