using backend.Core.Interfaces;
using backend.Models;

namespace backend.Core.Services;

public record EditAccountRequest(
    string Name,
    string Email,
    string Phone
);


public interface IAccountService
{
    Task<Compte> GetByIdAsync(int id, CancellationToken ct = default);

    Task<Compte> EditAccount(int id, EditAccountRequest request, CancellationToken ct = default);
}