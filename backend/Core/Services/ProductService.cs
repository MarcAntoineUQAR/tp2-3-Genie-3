using backend.Core.Interfaces;
using backend.Models;

namespace backend.Core.Services
{
    public class ProductService(IProductRepository products): IProductService
    {
        public async Task<IEnumerable<Produit>> GetProductsAsync(GetProductCommand command, CancellationToken ct = default)
        {
            var filter = new ProductFilter(command.search, 
                command.minPrice, 
                command.maxPrice, 
                command.categoryId
            );
            return await products.GetAllWithFilterAsync(filter, ct);
        }

        public async Task<Produit?> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            return await products.GetProductById(id, ct);
        }

        public async Task<IEnumerable<Categorie>> GetCategoriesAsync(CancellationToken ct = default)
        {
            return await products.GetCategoriesAsync(ct);
        }
    }
}
