using backend.Core.Services;
using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public record AddCartItemRequest(int ProductId, [Range(1, 1000)] int Quantity);

public record UpdateCartItemRequest([Range(1, 1000)] int Quantity);

public record CartItemResponse(
    int ProductId,
    string Name,
    string? ImageUrl,
    decimal UnitPrice,
    int Quantity,
    decimal Subtotal,
    int Stock,
    bool IsAvailable);

public record CartResponse(List<CartItemResponse> Items, decimal Subtotal, decimal Taxes, decimal Total)
{
    public static CartResponse From(CartSummary summary) => new(
        summary.Cart.ProduitDansPaniers
            .Select(l => new CartItemResponse(
                l.ProduitId,
                l.Produit.Nom,
                l.Produit.Image,
                l.Produit.Prix,
                l.Quantite,
                l.SousTotal,
                l.Produit.Quantite,
                l.Produit.IsAvailable))
            .ToList(),
        summary.Subtotal,
        summary.Taxes,
        summary.Total);
}