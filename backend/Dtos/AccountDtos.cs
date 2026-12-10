using System.ComponentModel.DataAnnotations;
using backend.Models;

namespace backend.Dtos;

public class AccountDtos
{
    public record AccountResponse(
        [Required] int Id,
        [Required] string Name,
        [Required] string Email,
        [Required] string Telephone,
        List<AddressResponse> Locations);

    public record AddressResponse(
        int Id,
        bool IsPrincipal,
        string Street,
        string City,
        string PostalCode,
        string Country,
        int HouseNumber,
        int? ApartmentNumber
    );
}