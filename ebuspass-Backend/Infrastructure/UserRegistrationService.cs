using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using ebuspass_Backend.Application;
using ebuspass_Backend.Application.Dtos;
using ebuspass_Backend.Application.Validation;
using ebuspass_Backend.Data;
using ebuspass_Backend.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ebuspass_Backend.Infrastructure;

public sealed class UserRegistrationService : IUserRegistrationService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<UserRegistrationService> _logger;
    private readonly RegisterUserRequestValidator _registrationValidator = new();
    private readonly ActivateAccountRequestValidator _activationValidator = new();

    public UserRegistrationService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IEmailService emailService,
        IConfiguration configuration,
        ILogger<UserRegistrationService> logger)
    {
        _context = context;
        _userManager = userManager;
        _emailService = emailService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<IReadOnlyDictionary<string, string[]>> ValidateAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _registrationValidator.ValidateAsync(request, cancellationToken);
        var errors = result.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).Distinct().ToArray());

        if (await _userManager.FindByEmailAsync(request.Email.Trim()) is not null)
            AddError(errors, nameof(request.Email), "Email is already registered.");

        if (await _context.Users.AsNoTracking()
                .AnyAsync(x => x.MobileNumber == request.MobileNumber.Trim(), cancellationToken))
            AddError(errors, nameof(request.MobileNumber), "Mobile number is already registered.");

        var state = await _context.States.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.StateId, cancellationToken);
        var district = await _context.Districts.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.DistrictId, cancellationToken);
        var city = await _context.Cities.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.CityId, cancellationToken);

        if (state is null)
            AddError(errors, nameof(request.StateId), "State does not exist.");
        if (district is null)
            AddError(errors, nameof(request.DistrictId), "District does not exist.");
        else if (district.StateId != request.StateId)
            AddError(errors, nameof(request.DistrictId), "District does not belong to the selected state.");
        if (city is null)
            AddError(errors, nameof(request.CityId), "City does not exist.");
        else if (city.DistrictId != request.DistrictId)
            AddError(errors, nameof(request.CityId), "City does not belong to the selected district.");

        return errors;
    }

    public async Task<RegistrationResponse> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedRequest = Normalize(request);
        var validationErrors = await ValidateAsync(normalizedRequest, cancellationToken);
        if (validationErrors.Count > 0)
            throw new Application.ValidationException(validationErrors);

        var user = new ApplicationUser(
            Guid.NewGuid(),
            normalizedRequest.FullName,
            normalizedRequest.FatherName,
            normalizedRequest.Email,
            normalizedRequest.MobileNumber,
            normalizedRequest.CollegeName,
            normalizedRequest.CollegeLocation,
            normalizedRequest.StateId,
            normalizedRequest.DistrictId,
            normalizedRequest.CityId,
            normalizedRequest.FullAddress,
            normalizedRequest.PinCode);

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                var identityErrors = createResult.Errors
                    .GroupBy(x => x.Code)
                    .ToDictionary(x => x.Key, x => x.Select(e => e.Description).Distinct().ToArray());
                throw new Application.ValidationException(identityErrors);
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var activationBaseUrl = _configuration["AccountActivation:BaseUrl"]
                ?? throw new InvalidOperationException("AccountActivation:BaseUrl is not configured.");
            var activationLink = $"{activationBaseUrl.TrimEnd('/')}?email={WebUtility.UrlEncode(user.Email)}&token={WebUtility.UrlEncode(token)}";

            await _emailService.SendAccountActivationAsync(
                user.Email!,
                user.FullName,
                activationLink,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation(
                "Registration account created and activation email requested for user {UserId}",
                user.Id);

            return new RegistrationResponse(
                user.Id,
                "PendingEmailVerification",
                "Registration successful. Email verification is required.");
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogWarning(ex, "A database constraint prevented duplicate or invalid registration");
            throw new ConflictException("Email or mobile number is already registered.");
        }
    }

    public async Task<IReadOnlyDictionary<string, string[]>> ValidateActivationAsync(
        ActivateAccountRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _activationValidator.ValidateAsync(request, cancellationToken);
        return result.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).Distinct().ToArray());
    }

    public async Task ActivateAsync(
        ActivateAccountRequest request,
        CancellationToken cancellationToken)
    {
        var errors = await ValidateActivationAsync(request, cancellationToken);
        if (errors.Count > 0)
            throw new Application.ValidationException(errors);

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
            throw new ConflictException("The activation link is invalid.");

        var confirmation = await _userManager.ConfirmEmailAsync(user, request.Token);
        if (!confirmation.Succeeded)
            throw new ConflictException("The activation link is invalid or has expired.");

        var passwordResult = await _userManager.AddPasswordAsync(user, request.Password);
        if (!passwordResult.Succeeded)
        {
            var passwordErrors = passwordResult.Errors
                .GroupBy(x => x.Code)
                .ToDictionary(x => x.Key, x => x.Select(e => e.Description).Distinct().ToArray());
            throw new Application.ValidationException(passwordErrors);
        }

        user.MarkUpdated();
        await _userManager.UpdateAsync(user);
        _logger.LogInformation("Account activated for user {UserId}", user.Id);
    }

    private static RegisterUserRequest Normalize(RegisterUserRequest request) =>
        request with
        {
            FullName = request.FullName.Trim(),
            FatherName = request.FatherName.Trim(),
            Email = request.Email.Trim(),
            MobileNumber = request.MobileNumber.Trim(),
            CollegeName = request.CollegeName.Trim(),
            CollegeLocation = request.CollegeLocation.Trim(),
            FullAddress = request.FullAddress.Trim(),
            PinCode = request.PinCode.Trim()
        };

    private static void AddError(
        Dictionary<string, string[]> errors,
        string field,
        string message)
    {
        if (errors.TryGetValue(field, out var existing))
            errors[field] = existing.Append(message).Distinct().ToArray();
        else
            errors[field] = [message];
    }
}
