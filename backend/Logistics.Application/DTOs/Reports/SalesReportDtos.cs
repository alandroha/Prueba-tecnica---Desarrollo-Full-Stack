namespace Logistics.Application.DTOs.Reports;

public sealed record SalesReportItemDto(
    long WaybillNumber,
    DateTime CreatedAt,
    string SenderCityCode,
    string SenderCityName,
    string SenderDepartment,
    string SenderAddress,
    string RecipientCityCode,
    string RecipientCityName,
    string RecipientDepartment,
    string RecipientAddress,
    decimal WeightKg,
    decimal DeclaredValue,
    decimal TotalAmount);
