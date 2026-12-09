using backend.Core.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructures
{
    public class ProductRepository(AppDbContext db): IProductRepository
    {
        public async Task<IReadOnlyList<Produit>> GetAllWithFilterAsync(ProductFilter filter, CancellationToken ct = default)
        {
            var query = db.Produits
                .Include(p => p.Categorie)
                .AsQueryable();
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
            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategorieId == filter.CategoryId.Value);
            }
            return await query.ToListAsync(ct);
        }

        public async Task<Produit?> GetProductById(int id, CancellationToken ct = default)
        {
            return await db.Produits
                .Include(p => p.Categorie)
                .FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public async Task<IEnumerable<Categorie>> GetCategoriesAsync(CancellationToken ct = default)
        {
            return await db.Categories.ToListAsync(ct);
        }
    }
}
