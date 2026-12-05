using ebuspass_Backend.Application.Dtos;
using FluentValidation;

namespace ebuspass_Backend.Application.Validation;

public sealed class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.FatherName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.MobileNumber).Matches(@"^[6-9]\d{9}$");
        RuleFor(x => x.CollegeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CollegeLocation).NotEmpty().MaximumLength(200);
        RuleFor(x => x.FullAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.PinCode).Matches(@"^\d{6}$");
        RuleFor(x => x.StateId).GreaterThan(0);
        RuleFor(x => x.DistrictId).GreaterThan(0);
        RuleFor(x => x.CityId).GreaterThan(0);
    }
}
