namespace backend.Core.Interfaces;

public record Email(string To, string Subject, string Body);

public interface IEmailSender
{
    Task SendAsync(Email email, CancellationToken ct = default);
}