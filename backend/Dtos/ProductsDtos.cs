using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Dtos
{
    public record GetProductsRequest(
        string? search,
        decimal? minPrice,
        decimal? maxPrice,
        int? categoryId 
    )
    {
        public GetProductCommand ToCommand()
        {
            return new GetProductCommand(
                search: search,
                minPrice: minPrice,
                maxPrice: maxPrice,
                categoryId: categoryId
            );
        }
    }

    public record CategorieDto(int Id, string Nom)
    {
        public static CategorieDto From(Categorie categorie) => new(categorie.Id, categorie.Nom);
    }

    public record ProductDto(
        int Id,
        string Name,
        string Description,
        decimal Price,
        int Quantity,
        string? Image,
        CategorieDto Category,
        bool IsAvailable
    )
    {
        public static ProductDto From(Produit product) => new(
            Id: product.Id,
            Name: product.Nom,
            Description: product.Description,
            Price: product.Prix,
            Quantity: product.Quantite,
            Image: product.Image,
            Category: CategorieDto.From(product.Categorie),
            IsAvailable: product.IsAvailable
        );
    }
}
