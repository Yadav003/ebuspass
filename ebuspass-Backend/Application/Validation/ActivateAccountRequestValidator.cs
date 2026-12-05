using ebuspass_Backend.Application.Dtos;
using FluentValidation;

namespace ebuspass_Backend.Application.Validation;

public sealed class ActivateAccountRequestValidator : AbstractValidator<ActivateAccountRequest>
{
    public ActivateAccountRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.ConfirmPassword).Equal(x => x.Password)
            .WithMessage("Password and confirmation password must match.");
    }
}
