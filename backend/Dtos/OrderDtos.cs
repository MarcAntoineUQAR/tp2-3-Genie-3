using backend.Models;

namespace backend.Dtos;

public record OrderItemResponse(int ProductId, string Name, decimal UnitPrice, int Quantity);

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
        order.Panier.ProduitDansPaniers
            .Select(l => new OrderItemResponse(l.ProduitId, l.Produit.Nom, l.SousTotal / l.Quantite, l.Quantite))
            .ToList());
}