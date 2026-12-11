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
    public DbSet<Commande> Commandes { get; set; }
    public DbSet<ProduitDansCommande> ProduitDansCommandes { get; set; }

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

        modelBuilder.Entity<Panier>().HasOne(p => p.Compte).WithMany(c => c.Paniers)
            .HasForeignKey(p => p.CompteId);

        modelBuilder.Entity<Panier>().HasData(
            new Panier { Id = 1, CompteId = 1 },
            new Panier { Id = 2, CompteId = 2 },
            new Panier { Id = 3, CompteId = 3 }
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

        modelBuilder.Entity<ProduitDansPanier>().HasData(

        );

        modelBuilder.Entity<ProduitDansCommande>()
            .HasOne(pdc => pdc.Commande)
            .WithMany(c => c.Produits)
            .HasForeignKey(pdc => pdc.CommandeId);

        modelBuilder.Entity<ProduitDansCommande>()
            .HasOne(pdc => pdc.Produit)
            .WithMany()
            .HasForeignKey(pdc => pdc.ProduitId);

        modelBuilder.Entity<Commande>()
            .Property(c => c.Statut)
            .HasConversion<string>();

        modelBuilder.Entity<Commande>()
            .HasOne(c => c.Compte)
            .WithMany(c => c.Commandes)
            .HasForeignKey(c => c.CompteId);

        modelBuilder.Entity<Commande>().HasData(
            new Commande
            {
                Id = 1,
                CompteId = 1,
                DateCommande = new DateTime(2026, 10, 25),
                DateLivraison = new DateTime(2026, 11, 2),
                Statut = StatutCommande.Livree,
                NumeroSuivi = "1234567890",
                ModeLivraison = "Standard",
                FraisLivraison = 8m,
                AdresseLivraison = "144 Rue des Pinsons, Saint-Isidore, Canada",
                Total = 168.94m,
                MontantPaye = 168.94m,
            },
            new Commande
            {
                Id = 2,
                CompteId = 1,
                DateCommande = new DateTime(2026, 12, 9),
                Statut = StatutCommande.EnPreparation,
                ModeLivraison = "Express",
                FraisLivraison = 15m,
                AdresseLivraison = "145 Rue des Pinsons, app. 200, Saint-Isidore, Canada",
                Total = 417.40m,
                MontantPaye = 417.40m,
            },
            new Commande
            {
                Id = 3,
                CompteId = 1,
                DateCommande = new DateTime(2026, 10, 15),
                DateLivraison = new DateTime(2026, 10, 20),
                Statut = StatutCommande.Annulee,
                ModeLivraison = "Standard",
                FraisLivraison = 8m,
                AdresseLivraison = "144 Rue des Pinsons, Saint-Isidore, Canada",
                Total = 75.84m,
                MontantPaye = 75.84m,
                MontantRembourse = 75.84m,
            },
            new Commande
            {
                    Id = 4,
                    CompteId = 1,
                    DateCommande = new DateTime(2026, 12, 10),
                    Statut = StatutCommande.Confirmee,
                    ModeLivraison = "Standard",
                    FraisLivraison = 8m,
                    AdresseLivraison = "123 Rue dans Lévis, Lévis, Canada",
                    Total = 168.94m,
                    MontantPaye = 168.94m,
            },
            new Commande
            {
                Id = 5,
                CompteId = 1,
                DateCommande = new DateTime(2026, 12, 11),
                DateLivraison = new DateTime(2026, 12, 15),
                Statut = StatutCommande.Expediee,
                NumeroSuivi = "CA987654321",
                ModeLivraison = "Express",
                FraisLivraison = 15m,
                AdresseLivraison = "123 Rue dans Lévis, Lévis, Canada",
                Total = 163.89m,
                MontantPaye = 163.89m
            },
            new Commande
            {
                Id = 6,
                CompteId = 1,
                DateCommande = new DateTime(2026, 12, 11),
                Statut = StatutCommande.AttenteClient,

                NumeroSuivi = null,
                DateLivraison = null,

                ModeLivraison = "Standard",
                FraisLivraison = 8m,

                AdresseLivraison = "Rue dans Lévis 2, Lévis, Canada",

                Total = 331.50m,
                MontantPaye = 331.50m
            }
        );

        modelBuilder.Entity<ProduitDansCommande>().HasData(
            new ProduitDansCommande
            {
                Id = 1,
                CommandeId = 1,
                ProduitId = 1,
                Quantite = 1,
                PrixUnitaire = 89.99m,
                SousTotal = 89.99m,
                EstDisponible = true
            },

            new ProduitDansCommande
            {
                Id = 2,
                CommandeId = 1,
                ProduitId = 2,
                Quantite = 1,
                PrixUnitaire = 49.99m,
                SousTotal = 49.99m,
                EstDisponible = true
            },

            new ProduitDansCommande
            {
                Id = 3,
                CommandeId = 2,
                ProduitId = 3,
                Quantite = 1,
                PrixUnitaire = 349.99m,
                SousTotal = 349.99m,
                EstDisponible = true
            },

            new ProduitDansCommande
            {
                Id = 4,
                CommandeId = 3,
                ProduitId = 5,
                Quantite = 1,
                PrixUnitaire = 59.00m,
                SousTotal = 59.00m,
                EstDisponible = true
            },

            new ProduitDansCommande
            {
                Id = 5,
                CommandeId = 4,
                ProduitId = 1,
                Quantite = 1,
                PrixUnitaire = 89.99m,
                SousTotal = 89.99m,
                EstDisponible = true
            },

            new ProduitDansCommande
            {
                Id = 6,
                CommandeId = 4,
                ProduitId = 2,
                Quantite = 1,
                PrixUnitaire = 49.99m,
                SousTotal = 49.99m,
                EstDisponible = true
            },

            new ProduitDansCommande
            {
                Id = 7,
                CommandeId = 5,
                ProduitId = 4,
                Quantite = 1,
                PrixUnitaire = 129.50m,
                SousTotal = 129.50m,
                EstDisponible = true
            },
            new ProduitDansCommande
            {
                Id = 8,
                CommandeId = 6,
                ProduitId = 1,
                Quantite = 1,
                PrixUnitaire = 89.99m,
                SousTotal = 89.99m,
                EstDisponible = false
            },

            new ProduitDansCommande
            {
                Id = 9,
                CommandeId = 6,
                ProduitId = 3,
                Quantite = 1,
                PrixUnitaire = 349.99m,
                SousTotal = 349.99m,
                EstDisponible = false
            },

            new ProduitDansCommande
            {
                Id = 10,
                CommandeId = 6,
                ProduitId = 8,
                Quantite = 1,
                PrixUnitaire = 24.99m,
                SousTotal = 24.99m,
                EstDisponible = true
            }
        );
    }
}