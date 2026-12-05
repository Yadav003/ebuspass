using Microsoft.AspNetCore.Identity;

namespace ebuspass_Backend.Domain;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; private set; } = string.Empty;
    public string FatherName { get; private set; } = string.Empty;
    public string MobileNumber { get; private set; } = string.Empty;
    public string CollegeName { get; private set; } = string.Empty;
    public string CollegeLocation { get; private set; } = string.Empty;
    public int StateId { get; private set; }
    public State State { get; private set; } = null!;
    public int DistrictId { get; private set; }
    public District District { get; private set; } = null!;
    public int CityId { get; private set; }
    public City City { get; private set; } = null!;
    public string FullAddress { get; private set; } = string.Empty;
    public string PinCode { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? UpdatedAtUtc { get; private set; }

    private ApplicationUser()
    {
    }

    public ApplicationUser(
        Guid id,
        string fullName,
        string fatherName,
        string email,
        string mobileNumber,
        string collegeName,
        string collegeLocation,
        int stateId,
        int districtId,
        int cityId,
        string fullAddress,
        string pinCode)
    {
        Id = id;
        UserName = email;
        NormalizedUserName = email.ToUpperInvariant();
        Email = email;
        NormalizedEmail = email.ToUpperInvariant();
        FullName = fullName;
        FatherName = fatherName;
        MobileNumber = mobileNumber;
        CollegeName = collegeName;
        CollegeLocation = collegeLocation;
        StateId = stateId;
        DistrictId = districtId;
        CityId = cityId;
        FullAddress = fullAddress;
        PinCode = pinCode;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void MarkUpdated()
    {
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}
