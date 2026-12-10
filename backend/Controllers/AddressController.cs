using System.Security.Claims;
using backend.Core.Services;
using backend.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[Authorize]
[ApiController]
[Route("address")]
public class AddressController(IAddressService addressService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AccountDtos.AddressResponse>> AddAddress(CreateAddressRequest request,CancellationToken cancellationToken)
    {
        var idString = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idString, out var id))
            return Unauthorized();

        var address = await addressService.Add(
            id,
            request,
            cancellationToken);

        return Ok(address);
    }

    [HttpDelete]
    public async Task<ActionResult> DeleteAddress(int addressId, CancellationToken cancellationToken)
    {
        var idString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idString, out var id))
                    return Unauthorized();

        await addressService.Delete(id, addressId, cancellationToken);
        return NoContent();
    }

    [HttpPut]
    public async Task<ActionResult<AccountDtos.AddressResponse>> UpdateAddress(
        int addressId,
        UpdateAddressRequest request,
        CancellationToken cancellationToken)
    {
        var idString = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idString, out var id))
            return Unauthorized();

        var address = await addressService.Update(
            id,
            addressId,
            request,
            cancellationToken);

        return Ok(address);
    }
}