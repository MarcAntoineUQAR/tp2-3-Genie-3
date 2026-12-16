using System.Xml.Linq;
using backend.Core.Interfaces;
using backend.Models;

namespace backend.Infrastructures;

public class XmlOrderPublisher(IConfiguration configuration) : IOrderPublisher
{
    public async Task PublishAsync(Commande order, CancellationToken ct = default)
    {
        var folder = configuration["Folders:Xml"]
            ?? throw new InvalidOperationException("Setting 'Folders:Xml' is missing.");

        var document = new XDocument(
            new XElement("Preparation",
                new XElement("NumeroCommande", order.Id),
                new XElement("Produits",
                    order.Produits.Select(p => new XElement("Produit",
                        new XElement("ProduitId", p.ProduitId),
                        new XElement("Nom", p.Produit.Nom),
                        new XElement("Quantite", p.Quantite))))));

        Directory.CreateDirectory(folder);
        await using var file = File.Create(Path.Combine(folder, $"commande-{order.Id}.xml"));
        await document.SaveAsync(file, SaveOptions.None, ct);
    }
}