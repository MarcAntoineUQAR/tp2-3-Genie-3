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
    public async Task<ActionResult<AccountResponse>> GetById(CancellationToken cancellationToken)
    {
        var idString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idString, out var id))
            return Unauthorized();

        var account = await accountService.GetByIdAsync(id, cancellationToken);
        return Ok(account);
    }
}