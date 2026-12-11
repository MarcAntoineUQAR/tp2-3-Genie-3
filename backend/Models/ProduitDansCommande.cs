namespace backend.Models;

public class ProduitDansCommande
{
    public int Id { get; set; }

    public int CommandeId { get; set; }
    public Commande Commande { get; set; } = null!;

    public int ProduitId { get; set; }
    public Produit Produit { get; set; } = null!;

    public int Quantite { get; set; }

    public decimal PrixUnitaire { get; set; }

    public decimal SousTotal { get; set; }

    public bool EstDisponible { get; set; }
}
