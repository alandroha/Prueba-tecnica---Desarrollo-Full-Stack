namespace Logistics.Application.DTOs.Cities;

public sealed record CityResponse(
    string Code,
    string Name,
    string Department);
