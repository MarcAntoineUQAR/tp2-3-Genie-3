namespace backend.Models;

public class Compte
{
    public int Id { get; set; }

    public string Nom { get; set; } = string.Empty;

    public string MotDePasse { get; set; } = string.Empty;
    
    public string Courriel { get; set; }
    
    public string Telephone { get; set; }
    
    public ICollection<Adresse> Adresses { get; set; } = new List<Adresse>();

    public ICollection<MethodePaiement> MethodePaiements { get; set; } = new List<MethodePaiement>();
    
    public ICollection<Panier> Paniers { get; set; } = new List<Panier>();

    public List<Commande> Commandes { get; set; } = [];
}