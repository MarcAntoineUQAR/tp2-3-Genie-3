using System.ComponentModel.DataAnnotations;
using backend.Models;

namespace backend.Dtos;

public class AccountDtos
{
    public record AccountResponse(
        [Required] int Id,
        [Required] string Name,
        [Required] string Email,
        [Required] string Password,
        [Required] string Telephone);
}