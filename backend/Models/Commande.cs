namespace backend.Models;

public enum StatutCommande
{
    Confirmee,
    EnPreparation,
    Expediee,
    Livree,
    Annulee,
    AttenteClient
}

public class Commande
{
    public int Id { get; set; }

    public int CompteId { get; set; }

    public Compte Compte { get; set; } = null!;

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

    public List<ProduitDansCommande> Produits { get; set; } = [];
}