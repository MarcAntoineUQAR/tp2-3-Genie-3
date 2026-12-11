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
}