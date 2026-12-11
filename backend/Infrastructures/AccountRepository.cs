using backend.Core.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Repositories;

public class AccountRepository(AppDbContext db) : IAccountRepository
{
    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) =>
        db.Comptes.AnyAsync(a => a.Courriel == email, ct);

    public Task<Compte?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        db.Comptes.FirstOrDefaultAsync(a => a.Courriel == email, ct);

    public async Task AddAsync(Compte account, CancellationToken ct = default)
    {
        db.Comptes.Add(account);

        await db.SaveChangesAsync(ct);

        db.Paniers.Add(new Panier
        {
            CompteId = account.Id
        });

        await db.SaveChangesAsync(ct);
    }

    public async Task<Compte> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await db.Comptes.Include(c => c.Adresses).FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<int> UpdateAsync(Compte account, CancellationToken ct = default)
    {
        db.Comptes.Update(account);
        var result = await db.SaveChangesAsync();
        return result;
    }
}