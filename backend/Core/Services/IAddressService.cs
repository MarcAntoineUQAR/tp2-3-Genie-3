using backend.Core.Interfaces;
using backend.Models;
using backend.Dtos;

namespace backend.Core.Services;

public record CreateAddressRequest(
    bool IsPrincipal,
    string Street,
    string City,
    string PostalCode,
    string Country,
    int HouseNumber,
    int? ApartmentNumber
);

public record UpdateAddressRequest(
    bool IsPrincipal,
    string Street,
    string City,
    string PostalCode,
    string Country,
    int HouseNumber,
    int? ApartmentNumber
);

public interface IAddressService
{
    Task<AccountDtos.AddressResponse> Add(
        int accountId,
        CreateAddressRequest request,
        CancellationToken ct = default);

    Task<AccountDtos.AddressResponse> Update(
        int accountId,
        int addressId,
        UpdateAddressRequest request,
        CancellationToken ct = default);

    Task Delete(
        int accountId,
        int addressId,
        CancellationToken ct = default);

/**
    Task SetPrincipal(
        int accountId,
        int addressId,
        CancellationToken ct = default);
        **/
}