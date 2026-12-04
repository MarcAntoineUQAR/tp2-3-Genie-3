namespace backend.Models;

public class ProduitDansPanier
{
    public int Id { get; set; }
    
    public int Quantite { get; set; }
    
    public decimal SousTotal { get; set; }
    
    public int ProduitId { get; set; }
    
    public Produit Produit { get; set; }
    
    public Panier Panier { get; set; }
    
    public int PanierId { get; set; }
}