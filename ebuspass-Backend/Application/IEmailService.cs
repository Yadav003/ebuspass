namespace ebuspass_Backend.Application;

public interface IEmailService
{
    Task SendAccountActivationAsync(
        string email,
        string fullName,
        string activationLink,
        CancellationToken cancellationToken);
}
