using backend.Core.Interfaces;

namespace backend.Infrastructures;

public class FileEmailSender(IConfiguration configuration) : IEmailSender
{
    public async Task SendAsync(Email email, CancellationToken ct = default)
    {
        var folder = configuration["Folders:Emails"]
            ?? throw new InvalidOperationException("Setting 'Folders:Emails' is missing.");

        var content = $"""
            To: {email.To}
            Subject: {email.Subject}
            Date: {DateTimeOffset.UtcNow:r}
            MIME-Version: 1.0
            Content-Type: text/plain; charset=utf-8

            {email.Body}
            """;

        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, $"{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.eml");
        await File.WriteAllTextAsync(path, content, ct);
    }
}