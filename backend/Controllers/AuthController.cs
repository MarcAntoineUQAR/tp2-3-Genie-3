using backend.Core.Services;
using backend.Dtos;
using backend.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AccountResponse>> Register(Dtos.RegisterRequest request, CancellationToken ct)
    {
        try
        {
            var account = await auth.RegisterAsync(request.ToCommand(), ct);
            await SignInAsync(account);
            return Created("/account", AccountResponse.From(account));
        }
        catch (DuplicateEmailException)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "An account with this email already exists.");
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AccountResponse>> Login(Dtos.LoginRequest request, CancellationToken ct)
    {
        try
        {
            var account = await auth.LoginAsync(request.Email, request.Password, ct);
            await SignInAsync(account);
            return Ok(AccountResponse.From(account));
        }
        catch (InvalidCredentialsException)
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Email ou mot de passe incorrect");
        }
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            Id = User.FindFirstValue(ClaimTypes.NameIdentifier)
        });
    }

    private Task SignInAsync(Compte account)
    {
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, account.Id.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme);

        return HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }
}