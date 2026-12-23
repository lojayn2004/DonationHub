using DonationHub.Application.Common.Contracts;
using DonationHub.Domain.Models.Donations;
using Hangfire;
using Microsoft.Extensions.Logging;

namespace DonationHub.Infrastructure.Jobs
{
    //public class DonationReceiptJob(IEmailService email,
    //IReceiptPdfGenerator pdf, IEmailTemplateRenderer templates, ILogger<DonationReceiptJob> log)
    //{
    //    [AutomaticRetry(Attempts = 3, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    //    public async Task SendAsync(Donation donation, CancellationToken ct)
    //    {
    //        try
    //        {
                

    //            var pdfBytes = await pdf.GenerateAsync(donation, ct);
    //            var (subject, html) = templates.DonationReceipt(donation, donation.PreferredLanguage);

    //            await email.SendAsync(donation.Donor.Email, donation.Donor.FullName, subject, html,
    //                [new EmailAttachment($"receipt-{donation.Id}.pdf", pdfBytes)], ct);
    //        }
    //        catch (Exception ex)
    //        {
    //            log.LogError(ex, "Failed to send receipt email for donation {DonationId}", donation.Id);
    //            throw; 
    //        }
    //    }
    //}

    public class DonationReceiptJob(ILogger<DonationReceiptJob> log)
    {
        public async Task SendAsync(Guid donation, CancellationToken ct)
        {
            log.LogInformation("Sending reciept");

        }
    }
}
