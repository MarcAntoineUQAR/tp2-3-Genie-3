using backend.Core.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Repositories;

public class OrderRepository(AppDbContext db) : IOrderRepository
{
    public Task<List<Commande>> GetByAccountAsync(
        int accountId,
        CancellationToken ct = default) =>
        db.Commandes
            .AsNoTracking()
            .Include(c => c.Produits)
                .ThenInclude(pdc => pdc.Produit)
            .Where(c => c.CompteId == accountId)
            .OrderByDescending(c => c.DateCommande)
            .ThenByDescending(c => c.Id)
            .ToListAsync(ct);

    public async Task<Commande?> GetByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        return await db.Commandes
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task AddAsync(
        Commande order,
        CancellationToken ct = default)
    {
        await db.Commandes.AddAsync(order, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(
        CancellationToken ct = default)
    {
        await db.SaveChangesAsync(ct);
    }
}