
using DonationHub.Application.Common.Contracts;
using DonationHub.Shared.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace DonationHub.Infrastructure.Implementations
{
    internal class MailKitEmailService(IOptions<EmailOptions> options) : IEmailService
    {
        private readonly EmailOptions _o = options.Value;

        public async Task SendAsync(string toEmail, string toName, 
            string subject, string htmlBody, 
            IEnumerable<EmailAttachment>? attachments = null, CancellationToken ct = default)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_o.SenderName, _o.SenderEmail));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = subject;


            var body = new BodyBuilder { HtmlBody = htmlBody };
            foreach (var a in attachments ?? [])
                body.Attachments.Add(a.FileName, a.Content, ContentType.Parse(a.ContentType));
            message.Body = body.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_o.Host, _o.Port,
            _o.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.None, ct);

            if (!string.IsNullOrEmpty(_o.Username))
                await client.AuthenticateAsync(_o.Username, _o.Password, ct);

            await client.SendAsync(new FormatOptions(), new SmtpSendRequest(message), ct);
            await client.DisconnectAsync(true, ct);

        }
    }
}

