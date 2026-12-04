namespace backend.Models;

public class MethodePaiement
{
    public int Id { get; set; }

    public string Type { get; set; }

    public string Nom { get; set; }

    public string Pin { get; set; }

    public string dateExpiration { get; set; }

    public int CVV { get; set; }

    public Compte Compte { get; set; }

    public int CompteId { get; set; }
}