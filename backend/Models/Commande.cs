namespace backend.Models;

public enum StatutCommande
{
    Confirmee,
    EnPreparation,
    Expediee,
    Livree,
    Annulee
}

public class Commande
{
    public int Id { get; set; }

    public DateTime DateCommande { get; set; }

    public DateTime? DateLivraison { get; set; }

    public StatutCommande Statut { get; set; }

    public string? NumeroSuivi { get; set; }

    public string ModeLivraison { get; set; } = string.Empty;

    public decimal FraisLivraison { get; set; }

    public string AdresseLivraison { get; set; } = string.Empty;

    public decimal Total { get; set; }

    public decimal MontantPaye { get; set; }

    public decimal? MontantRembourse { get; set; }

    public Panier Panier { get; set; }

    public int PanierId { get; set; }
}