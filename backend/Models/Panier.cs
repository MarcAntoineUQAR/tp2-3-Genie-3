namespace backend.Models;

public class Panier
{
    public int Id { get; set; }
    
    public decimal? SousTotalPanier { get; set; }
    
    public decimal? TotalPanier { get; set; }
    
    public Compte Compte { get; set; }
    
    public int CompteId { get; set; }

    public Commande? Commande { get; set; }

    public List<ProduitDansPanier> ProduitDansPaniers { get; set; } = new();
}