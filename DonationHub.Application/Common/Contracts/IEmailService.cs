

namespace DonationHub.Application.Common.Contracts
{
    public record EmailAttachment(string FileName, 
        byte[] Content,
        string ContentType = "application/pdf");

    public interface IEmailService
    {
        Task SendAsync(string toEmail, string toName, string subject, string htmlBody,
                       IEnumerable<EmailAttachment>? attachments = null,
                       CancellationToken ct = default);
    }
}
