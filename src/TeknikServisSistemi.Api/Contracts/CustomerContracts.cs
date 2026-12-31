namespace TeknikServisSistemi.Api.Contracts;

public sealed record CustomerDto(
    int Id,
    string FullName,
    string? Phone,
    string? Email,
    string? TaxNumber,
    DateTime CreatedAtUtc);

public sealed record CreateCustomerRequest(
    string FullName,
    string? Phone,
    string? Email,
    string? TaxNumber);

public sealed record UpdateCustomerRequest(
    string FullName,
    string? Phone,
    string? Email,
    string? TaxNumber);
