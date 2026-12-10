using backend.Core.Interfaces;
using backend.Models;
using backend.Dtos;

namespace backend.Core.Services;

public class AddressService(IAddressRepository addresses)
    : IAddressService
{
    public async Task<Adresse> GetById(
        int accountId,
        int addressId,
        CancellationToken ct = default)
    {
        var address = await addresses.GetByIdAsync(addressId, ct);

        if (address is null || address.CompteId != accountId)
            throw new KeyNotFoundException("Address not found.");

        return address;
    }

    public async Task<AccountDtos.AddressResponse> Add(
        int accountId,
        CreateAddressRequest request,
        CancellationToken ct = default)
    {
        if (request.IsPrincipal)
        {
            var accountAddresses =await addresses.GetByAccountIdAsync(accountId, ct);
            foreach (var existingAddress in accountAddresses)
            {
                existingAddress.IsPrincipal = false;

                await addresses.UpdateAsync(
                    existingAddress,
                    ct);
            }
        }
        var address = new Adresse
        {
            CompteId = accountId,
            IsPrincipal = request.IsPrincipal,
            Rue = request.Street.Trim(),
            Ville = request.City.Trim(),
            CodePostal = request.PostalCode.Trim(),
            Pays = request.Country.Trim(),
            numPorte = request.HouseNumber,
            numAppart = request.ApartmentNumber
        };

        await addresses.AddAsync(address, ct);

        return new AccountDtos.AddressResponse(
            address.Id,
            address.IsPrincipal,
            address.Rue,
            address.Ville,
            address.CodePostal,
            address.Pays,
            address.numPorte,
            address.numAppart
        );
    }

    public async Task<AccountDtos.AddressResponse> Update(
        int accountId,
        int addressId,
        UpdateAddressRequest request,
        CancellationToken ct = default)
    {
        if (request.IsPrincipal)
        {
            var accountAddresses =
                await addresses.GetByAccountIdAsync(
                    accountId,
                    ct);

            foreach (var existingAddress in accountAddresses)
            {
                existingAddress.IsPrincipal = false;

                await addresses.UpdateAsync(
                    existingAddress,
                    ct);
            }
        }
        var address = await GetById(accountId, addressId, ct);
        address.IsPrincipal = request.IsPrincipal;
        address.Rue = request.Street.Trim();
        address.Ville = request.City.Trim();
        address.CodePostal = request.PostalCode.Trim();
        address.Pays = request.Country.Trim();
        address.numPorte = request.HouseNumber;
        address.numAppart = request.ApartmentNumber;

        await addresses.UpdateAsync(address, ct);

        return new AccountDtos.AddressResponse(
                address.Id,
                address.IsPrincipal,
                address.Rue,
                address.Ville,
                address.CodePostal,
                address.Pays,
                address.numPorte,
                address.numAppart
            );
    }

    public async Task Delete(
        int accountId,
        int addressId,
        CancellationToken ct = default)
    {
        var address = await GetById(accountId, addressId, ct);

        await addresses.DeleteAsync(address, ct);
    }

/**
    public async Task SetPrincipal(
        int accountId,
        int addressId,
        CancellationToken ct = default)
    {
        var userAddresses =
            await addresses.GetByAccountIdAsync(accountId, ct);

        foreach (var address in userAddresses)
        {
            address.IsPrincipal = address.Id == addressId;
        }

        await addresses.SaveChangesAsync(ct);
    }
**/
}