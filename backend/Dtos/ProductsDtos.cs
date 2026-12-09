using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Dtos
{
    public record GetProductsRequest(
        [FromQuery] string? search,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice
    )
    {
        public GetProductCommand ToCommand()
        {
            return new GetProductCommand(
                search: search,
                minPrice: minPrice,
                maxPrice: maxPrice
            );
        }
    }

    public record GetProductRequest([FromRoute] int id);

    public record ProductDto(
        int Id,
        string Name,
        string Description,
        decimal Price,
        int Quantity,
        string? Image,
        Categorie Category,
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
            Category: product.Categorie,
            IsAvailable: product.IsAvailable
        );
    }

    public record GetProductsResponse(IEnumerable<ProductDto> Products) 
    {
        public static GetProductsResponse From(IEnumerable<Produit> products) => new(products.Select(ProductDto.From));
    };

    public record GetProductResponse(ProductDto Product)
    {
        public static GetProductResponse From(Produit product) => new(ProductDto.From(product));
    }
}
