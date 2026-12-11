using backend.Core.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Repositories;

public class CartRepository(AppDbContext db) : ICartRepository
{
    public async Task<Panier> GetOrCreateByAccountAsync(int accountId, CancellationToken ct = default)
    {
        var cart = await db.Paniers
            .Include(p => p.ProduitDansPaniers.OrderBy(l => l.Id))
            .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(p => p.CompteId == accountId && p.Commande == null, ct);

        if (cart is not null)
            return cart;

        cart = new Panier { CompteId = accountId };
        db.Paniers.Add(cart);
        await db.SaveChangesAsync(ct);
        return cart;
    }

    public Task<Produit?> GetProductAsync(int productId, CancellationToken ct = default) =>
        db.Produits.FirstOrDefaultAsync(p => p.Id == productId, ct);

    public Task<List<Taxe>> GetTaxesAsync(CancellationToken ct = default) =>
        db.Taxes.AsNoTracking().ToListAsync(ct);

    public Task SaveAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}