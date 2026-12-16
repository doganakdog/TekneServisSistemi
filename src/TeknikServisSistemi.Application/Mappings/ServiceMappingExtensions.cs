using TeknikServisSistemi.Application.Dtos;
using TeknikServisSistemi.Domain.Entities;

namespace TeknikServisSistemi.Application.Mappings;

public static class ServiceMappingExtensions
{
    public static CustomerDto ToDto(this Customer customer) =>
        new(
            customer.Id,
            customer.FullName,
            customer.Phone,
            customer.Email,
            customer.TaxNumber,
            customer.Address);

    public static BoatDto ToDto(this Boat boat) =>
        new(
            boat.Id,
            boat.CustomerId,
            boat.Name,
            boat.HullNumber,
            boat.Model,
            boat.Year,
            boat.LengthMeters,
            boat.MarinaLocation);
}
