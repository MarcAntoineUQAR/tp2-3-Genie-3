using backend.Core.Interfaces;
using backend.Models;

namespace backend.Core.Services;

public class EmptyCartException()
    : Exception("The cart is empty.");

public class OrderService(
    IOrderRepository orders,
    ICartService carts,
    IAccountRepository accounts,
    IOrderPublisher publisher,
    IEmailSender emails) : IOrderService
{
    public Task<List<Commande>> GetOrdersAsync(int accountId, CancellationToken ct = default) =>
        orders.GetByAccountAsync(accountId, ct);

    public async Task<Commande> CheckoutAsync(int accountId, CheckoutCommand command, CancellationToken ct = default)
    {
        var summary = await carts.GetCartAsync(accountId, ct);

        if (summary.Cart.ProduitDansPaniers.Count == 0)
            throw new EmptyCartException();

        var order = CreateOrder(accountId, command, summary);

        summary.Cart.Commande = order;
        await orders.AddAsync(order, ct);
        await publisher.PublishAsync(order, ct);

        var account = await accounts.GetByIdAsync(accountId, ct);
        await emails.SendAsync(CreateConfirmation(account, order), ct);

        return order;
    }

    public async Task UpdateStatusAsync(int orderId, StatutCommande status, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(orderId, ct);

        if (order is null)
        {
            throw new Exception("Commande introuvable");
        }

        order.Statut = status;

        if (status == StatutCommande.Expediee || status == StatutCommande.Livree)
        {
            order.NumeroSuivi = GenerateTrackingNumber();

            order.DateLivraison = DateTime.Today.AddDays(Random.Shared.Next(2, 8));
        }

        await orders.SaveChangesAsync(ct);
    }

    private static Email CreateConfirmation(Compte account, Commande order)
    {
        var lines = order.Produits.Select(p => $"{p.Quantite} x {p.Produit.Nom} : {p.SousTotal:0.00} $");

        var body = $"""
            Bonjour {account.Nom},

            Votre commande #{order.Id} est confirmée.

            {string.Join(Environment.NewLine, lines)}

            Frais de livraison ({order.ModeLivraison}) : {order.FraisLivraison:0.00} $
            Total payé, taxes incluses : {order.MontantPaye:0.00} $
            Adresse de livraison : {order.AdresseLivraison}
            """;

        return new Email(account.Courriel, $"Confirmation de la commande #{order.Id}", body);
    }

    private static Commande CreateOrder(int accountId, CheckoutCommand command, CartSummary summary)
    {
        var deliveryFee = command.DeliveryMode == DeliveryMode.Express ? 15m : 8m;

        return new Commande
        {
            CompteId = accountId,
            DateCommande = DateTime.Now,
            Statut = StatutCommande.EnPreparation,
            ModeLivraison = command.DeliveryMode.ToString(),
            FraisLivraison = deliveryFee,
            AdresseLivraison = command.Address,
            Total = summary.Total + deliveryFee,
            MontantPaye = summary.Total + deliveryFee,
            Produits = summary.Cart.ProduitDansPaniers
                .Select(l => new ProduitDansCommande
                {
                    ProduitId = l.ProduitId,
                    Produit = l.Produit,
                    Quantite = l.Quantite,
                    PrixUnitaire = l.Produit.Prix,
                    SousTotal = l.SousTotal,
                    EstDisponible = true
                })
                .ToList()
        };
    }

    private static string GenerateTrackingNumber()
    {
        return Random.Shared
            .NextInt64(1000000000, 9999999999)
            .ToString();
    }
}