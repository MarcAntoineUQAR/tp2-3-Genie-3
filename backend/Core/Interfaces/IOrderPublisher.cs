using backend.Models;

namespace backend.Core.Interfaces;

public interface IOrderPublisher
{
    Task PublishAsync(Commande order, CancellationToken ct = default);
}