namespace backend.Models;

public class Adresse
{
    public int Id { get; set; }

    public bool IsPrincipal { get; set; } = false;

    public string Rue { get; set; }

    public string Ville { get; set; }

    public string CodePostal { get; set; }

    public string Pays { get; set; }

    public int numPorte { get; set; }

    public int? numAppart { get; set; }

    public Compte Compte { get; set; }

    public int CompteId { get; set; }
}