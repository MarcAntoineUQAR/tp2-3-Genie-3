using backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace backend;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Compte> Comptes { get; set; }
    public DbSet<Adresse> Adresses { get; set; }
    public DbSet<MethodePaiement> MethodePaiements { get; set; }
    public DbSet<Panier> Paniers { get; set; }
    public DbSet<Taxe> Taxes { get; set; }
    public DbSet<Categorie> Categories { get; set; }
    public DbSet<Produit> Produits { get; set; }
    public DbSet<ProduitDansPanier> ProduitDansPaniers { get; set; }

    private static string HashSha256(string value)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Compte>().HasData(
            new Compte
            {
                Id = 1,
                Nom = "MarcAntoine",
                MotDePasse = HashSha256("marc123*"),
                Courriel = "maleblond@hotmail.fr",
                Telephone = "4188828636"
            },
            new Compte
            {
                Id = 2,
                Nom = "Simon",
                MotDePasse = HashSha256("simon123*"),
                Courriel = "simondrolet@hotmail.com",
                Telephone = "41098828636"
            },
            new Compte
            {
                Id = 3,
                Nom = "Julien",
                MotDePasse = HashSha256("julien123*"),
                Courriel = "juvadeboncoeur@hotmail.com",
                Telephone = "4188828626"
            });
        modelBuilder.Entity<Adresse>()
            .HasOne(a => a.Compte)
            .WithMany(c => c.Adresses)
            .HasForeignKey(a => a.CompteId);
        
        modelBuilder.Entity<Adresse>()
            .HasData(
            new Adresse
            {
                Id = 1,
                IsPrincipal = true,
                Rue = "Rue des Pinsons",
                Ville = "Saint-Isidore",
                CodePostal = "G0S 2S0",
                Pays = "Canada",
                numPorte = 144,
                CompteId = 1
            },
            new Adresse
            {
                Id = 2,
                IsPrincipal = false,
                Rue = "Rue des Pinsons",
                Ville = "Saint-Isidore",
                CodePostal = "G0S 2S0",
                Pays = "Canada",
                numPorte = 145,
                numAppart = 200,
                CompteId = 1
            },
            new Adresse
            {
                Id = 3,
                IsPrincipal = true,
                Rue = "Rue dans Lévis",
                Ville = "Lévis",
                CodePostal = "G90 LO2",
                Pays = "Canada",
                numPorte = 123,
                numAppart = 201,
                CompteId = 2
            },
            new Adresse
            {
                Id = 4,
                IsPrincipal = true,
                Rue = "Rue dans Lévis 2",
                Ville = "Lévis",
                CodePostal = "G90 LO2",
                Pays = "Canada",
                numPorte = 688,
                numAppart = 207,
                CompteId = 3
            }
        );
        
        modelBuilder.Entity<MethodePaiement>()
            .HasOne(a => a.Compte)
            .WithMany(c => c.MethodePaiements)
            .HasForeignKey(a => a.CompteId);
        
        modelBuilder.Entity<MethodePaiement>().HasData(
            new MethodePaiement
            {
                Id = 1,
                Nom = "MarcAntoine Leblond",
                Pin = "1232 1211 8494 9022",
                dateExpiration = "01/27",
                CVV = 988,
                Type = "Debit",
                CompteId = 1
            },
            new MethodePaiement
            {
                Id = 2,
                Nom = "Simon Drolet",
                Pin = "1232 1211 8494 9032",
                dateExpiration = "01/27",
                CVV = 931,
                Type = "Credit",
                CompteId = 2
            },
            new MethodePaiement
            {
                Id = 3,
                Nom = "Julien Vadeboncoeur",
                Pin = "1232 1211 8494 9032",
                dateExpiration = "09/11",
                CVV = 822,
                Type = "Debit",
                CompteId = 3
            }
        );

        modelBuilder.Entity<Panier>().HasOne(p => p.Compte).WithOne(c => c.Panier)
            .HasForeignKey<Panier>(p => p.CompteId);

        modelBuilder.Entity<Panier>().HasData(
            new Panier
            {
                Id = 1,
                CompteId = 1
            },
            new Panier
            {
                Id = 2,
                CompteId = 2
            },
            new Panier
            {
                Id = 3,
                CompteId = 3
            }
        );
        modelBuilder.Entity<Taxe>().HasData(
            new Taxe
            {
                Id = 1,
                Nom = "TPS",
                Taux = 0.05
            },
            new Taxe
            {
                Id = 2,
                Nom = "TVQ",
                Taux = 0.09975
            }
        );
        
        modelBuilder.Entity<Produit>()
            .HasOne(p => p.Categorie)
            .WithMany(c => c.Produits)
            .HasForeignKey(p => p.CategorieId);
        
        modelBuilder.Entity<Categorie>().HasData(
            new Categorie
            {
                Id = 1,
                Nom = "Électronique"
            },
            new Categorie
            {
                Id = 2,
                Nom = "Vêtements"
            }
        );

        modelBuilder.Entity<Produit>().HasData(
            new Produit
            {
                Id = 1,
                Nom = "Clavier mécanique",
                Description = "Clavier RGB",
                Prix = 99.99m,
                Quantite = 10,
                IsAvailable = true,
                CategorieId = 1
            },
            new Produit
            {
                Id = 2,
                Nom = "T-Shirt",
                Description = "T-Shirt de couleur rouge",
                Prix = 29.99m,
                Quantite = 20,
                IsAvailable = true,
                CategorieId = 2
            }
        );
        
        modelBuilder.Entity<ProduitDansPanier>()
            .HasOne(pdp => pdp.Panier)
            .WithMany(p => p.ProduitDansPaniers)
            .HasForeignKey(pdp => pdp.PanierId);

        modelBuilder.Entity<ProduitDansPanier>()
            .HasOne(pdp => pdp.Produit)
            .WithMany(p => p.ProduitDansPaniers)
            .HasForeignKey(pdp => pdp.ProduitId);
    }
}