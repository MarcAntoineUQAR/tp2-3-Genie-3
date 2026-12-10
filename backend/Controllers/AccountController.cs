using System.Security.Claims;
using backend.Core.Services;
using backend.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[Authorize]
[ApiController]
[Route("account")]
public class AccountController(IAccountService accountService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<AccountDtos.AccountResponse>> GetById(CancellationToken cancellationToken)
    {
        var idString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idString, out var id))
            return Unauthorized();

        var account = await accountService.GetByIdAsync(id, cancellationToken);
        return Ok(
            new AccountDtos.AccountResponse(
                account.Id,
                account.Nom,
                account.Courriel,
                account.Telephone,
                account.Adresses
                        .Select(a => new AccountDtos.AddressResponse(
                            a.Id,
                            a.IsPrincipal,
                            a.Rue,
                            a.Ville,
                            a.CodePostal,
                            a.Pays,
                            a.numPorte,
                            a.numAppart
                        )).ToList()
            )
        );
    }

    [Authorize]
    [HttpPut]
    public async Task<ActionResult<AccountResponse>> EditAccount([FromBody] EditAccountRequest request, CancellationToken cancellationToken)
    {
        try {
            var idString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idString, out var id))
                return Unauthorized();

            var account = await accountService.EditAccount(
                id,
                request,
                cancellationToken);

            return Ok(AccountResponse.From(account));
        }

        catch (DuplicateEmailException ex)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict,title: ex.Message);
        }
    }
}