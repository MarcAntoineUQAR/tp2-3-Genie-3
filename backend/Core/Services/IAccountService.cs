using backend.Core.Interfaces;
using backend.Models;

namespace backend.Core.Services;

public interface IAccountService
{
    Task<Compte> GetByIdAsync(int id, CancellationToken ct = default);
}