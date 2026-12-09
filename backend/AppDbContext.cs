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
                Description = "Clavier sans fil avec rétroéclairage et interrupteurs silencieux",
                Prix = 89.99m,
                Image = "/images/clavier.jpg",
                Quantite = 10,
                IsAvailable = true,
                CategorieId = 1
            },
            new Produit
            {
                Id = 2,
                Nom = "Souris ergonomique",
                Description = "Souris verticale rechargeable pour réduire la fatigue du poignet",
                Prix = 49.99m,
                Image = "/images/souris.jpg",
                Quantite = 10,
                IsAvailable = true,
                CategorieId = 1
            },
            new Produit
            {
                Id = 3,
                Nom = "Écran 27 pouces",
                Description = "Moniteur QHD avec dalle IPS et taux de rafraîchissement de 144 Hz",
                Prix = 349.99m,
                Image = "/images/ecran.jpg",
                Quantite = 10,
                IsAvailable = true,
                CategorieId = 1
            },
            new Produit
            {
                Id = 4,
                Nom = "Casque audio Bluetooth",
                Description = "Casque à réduction de bruit active avec 30 heures d'autonomie",
                Prix = 129.50m,
                Image = "/images/casque.jpg",
                Quantite = 10,
                IsAvailable = true,
                CategorieId = 1
            },
            new Produit
            {
                Id = 5,
                Nom = "Webcam HD",
                Description = "Webcam 1080p avec microphone intégré et couvercle de confidentialité",
                Prix = 59.00m,
                Image = "/images/webcam.jpg",
                Quantite = 10,
                IsAvailable = true,
                CategorieId = 1
            },
            new Produit
            {
                Id = 6,
                Nom = "Support pour ordinateur portable",
                Description = "Support en aluminium réglable en hauteur et pliable",
                Prix = 34.99m,
                Image = "/images/support.jpg",
                Quantite = 10,
                IsAvailable = true,
                CategorieId = 1
            },
            new Produit
            {
                Id = 7,
                Nom = "Hub USB-C 7 en 1",
                Description = "Hub avec HDMI, ports USB-A, lecteur de cartes SD et recharge 100 W",
                Prix = 44.95m,
                Image = "/images/hub.jpg",
                Quantite = 10,
                IsAvailable = true,
                CategorieId = 1
            },
            new Produit
            {
                Id = 8,
                Nom = "Tapis de bureau XL",
                Description = "Grand tapis antidérapant en tissu pour clavier et souris",
                Prix = 24.99m,
                Image = "/images/tapis.jpg",
                Quantite = 10,
                IsAvailable = true,
                CategorieId = 1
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