using backend.Core.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructures
{
    public class ProductRepository(AppDbContext db): IProductRepository
    {
        public async Task<IReadOnlyList<Produit>> GetAllWithFilterAsync(ProductFilter filter, CancellationToken ct = default)
        {
            var query = db.Produits.AsQueryable();
            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(p => p.Nom.Contains(filter.Search));
            }
            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p => p.Prix >= filter.MinPrice.Value);
            }
            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Prix <= filter.MaxPrice.Value);
            }
            return await query.ToListAsync<Produit>(ct);
        }

        public async Task<Produit?> GetProductById(int id, CancellationToken ct = default)
        {
            return await db.Produits.FirstOrDefaultAsync(p => p.Id == id, ct);
        }
    }
}
