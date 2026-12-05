namespace ebuspass_Backend.Application.Dtos;

public sealed record RegisterUserRequest(
    string FullName,
    string FatherName,
    string Email,
    string MobileNumber,
    string CollegeName,
    string CollegeLocation,
    int StateId,
    int DistrictId,
    int CityId,
    string FullAddress,
    string PinCode);
