using backend.Core.Services;
using System.ComponentModel.DataAnnotations;
using backend.Models;

namespace backend.Dtos;

public record RegisterRequest(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress, StringLength(255)] string Email,
    [Required, MinLength(8)] string Password,
    [Required, StringLength(20)] string Phone)
{
    public RegisterCommand ToCommand() => new(Name, Email, Password, Phone);
}

public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);

public record AccountResponse(int Id, string Name, string Email)
{
    public static AccountResponse From(Compte account) => new(account.Id, account.Nom, account.Courriel);
}