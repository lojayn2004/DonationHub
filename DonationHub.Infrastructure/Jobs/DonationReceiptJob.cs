using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Models.Donations;
using DonationHub.Infrastructure.Data;
using DonationHub.Infrastructure.Email.Templates;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Hangfire;

namespace DonationHub.Infrastructure.Jobs
{
   
    public class DonationReceiptJob(ApplicationDbContext _db, 
                                    UserManager<ApplicationUser> _userManager,
                                    IReceiptPdfGenerator _pdfGen, 
                                    IFileStoarge  _fileStorage,
                                    IEmailService _emailService,
                                    ILogger<DonationReceiptJob> _logger)
    {
        [AutomaticRetry(Attempts = 3, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
        public async Task SendAsync(Guid donationId, CancellationToken ct)
        {
            try
            {
                _logger.LogInformation("Sending reciept");
                var donation = await _db.Set<Donation>().FindAsync(donationId)
                    ?? throw new InvalidOperationException($"Donation {donationId} was not found.");
                var donor = await _userManager.FindByIdAsync(donation.DonorUserId.ToString())
                    ?? throw new InvalidOperationException($"Donor for donation {donationId} was not found.");
                var donorEmail = donor.Email
                    ?? throw new InvalidOperationException($"Donor for donation {donationId} has no email address.");
                var campaign = await _db.Set<Campaign>().Where(c => c.Id == donation.CampaignId).Include(c => c.Category).FirstAsync();
                var receiptNumber = donation.ReceiptNumber
                    ?? throw new InvalidOperationException($"Donation {donationId} has no receipt number.");

                var donationReceiptDto = new DonationReceiptDto()
                {
                    CampaignTitle = donor.PreferredLanguage == "en" ? campaign.TitleEn : campaign.TitleAr,
                    Category = donor.PreferredLanguage == "en" ? campaign.Category.NameEn : campaign.Category.NameAr,
                    DonorName = donor.FullName,
                    TransactionDate = donation.CompletedAt ?? DateTime.UtcNow,
                    Amount = donation.Amount.Amount,
                    Currency = donation.Amount.Currency,
                    ReceiptNumber = receiptNumber,
                    PrefferredLanguage = donor.PreferredLanguage
                };

                byte[] receipt = await GenerateAnsStoreReceipt(donationReceiptDto, receiptNumber);

                IEnumerable<EmailAttachment> attatchments = [ new EmailAttachment(receiptNumber, receipt) ];

                await _emailService.SendAsync(donorEmail,
                    donor.FullName,
                    donor.PreferredLanguage == "en" ? $"Donation Succeeded": "إيصال تبرع",
                    DonationSucceededTemplate.GetHtml(donationReceiptDto),
                    attatchments, 
                    ct);



            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Failed to send receipt email for donation {DonationId}", donationId);
                throw; 

            }


        }
      


        

    



        private async Task<byte[]> GenerateAnsStoreReceipt(DonationReceiptDto donationReceiptDto, string receiptNumber)
        {
            try
            {
                _logger.LogInformation("Receipt Number: {ReceiptNumber}", receiptNumber);
                byte[] receipt = _pdfGen.GenerateDonationReceipt(donationReceiptDto);
                await _fileStorage.StoreFileAsync(receiptNumber, receipt);
                return receipt;
            }
            catch(Exception ex)
            {
                _logger.LogError($"Error while generating and storing receipt {ex.Message}");
                throw; // to retry job 
            }

        }
    }
}
