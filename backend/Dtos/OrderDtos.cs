using backend.Core.Services;
using backend.Models;
using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public record CheckoutRequest([Required] string Address, DeliveryMode DeliveryMode)
{
    public CheckoutCommand ToCommand() => new(Address, DeliveryMode);
}

public record OrderItemResponse(int ProductId, string Name, decimal UnitPrice, int Quantity, bool IsAvailable);

public record UpdateOrderStatusRequest(StatutCommande Status);

public record OrderResponse(
    int Id,
    DateTime OrderDate,
    DateTime? DeliveryDate,
    string Status,
    string? TrackingNumber,
    string DeliveryMode,
    decimal DeliveryFee,
    string Address,
    decimal Total,
    decimal AmountPaid,
    decimal? RefundAmount,
    List<OrderItemResponse> Items)
{
    public static OrderResponse From(Commande order) => new(
        order.Id,
        order.DateCommande,
        order.DateLivraison,
        order.Statut.ToString(),
        order.NumeroSuivi,
        order.ModeLivraison,
        order.FraisLivraison,
        order.AdresseLivraison,
        order.Total,
        order.MontantPaye,
        order.MontantRembourse,
        order.Produits
            .Select(p => new OrderItemResponse(
                p.ProduitId,
                p.Produit.Nom,
                p.PrixUnitaire,
                p.Quantite,
                p.EstDisponible))
            .ToList());
}