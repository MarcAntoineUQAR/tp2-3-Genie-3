using backend.Core.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Repositories;

public class AddressRepository(AppDbContext db)
    : IAddressRepository
{
    public async Task<Adresse?> GetByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        return await db.Adresses
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<List<Adresse>> GetByAccountIdAsync(
        int accountId,
        CancellationToken ct = default)
    {
        return await db.Adresses
            .Where(a => a.CompteId == accountId)
            .ToListAsync(ct);
    }

    public async Task AddAsync(
        Adresse address,
        CancellationToken ct = default)
    {
        await db.Adresses.AddAsync(address, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task<int> UpdateAsync(
        Adresse address,
        CancellationToken ct = default)
    {
        db.Adresses.Update(address);
        return await db.SaveChangesAsync(ct);
    }

    public async Task<int> DeleteAsync(
        Adresse address,
        CancellationToken ct = default)
    {
        db.Adresses.Remove(address);
        return await db.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(
        CancellationToken ct = default)
    {
        await db.SaveChangesAsync(ct);
    }
}