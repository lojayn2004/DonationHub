using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Models.Donations;
using DonationHub.Infrastructure.Data;
using DonationHub.Infrastructure.Email.Templates;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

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
                var donation = await _db.Set<Donation>().FindAsync(donationId);
                var donor = await _userManager.FindByIdAsync(donation.DonorUserId.ToString());
                var campaign = await _db.Set<Campaign>().Where(c => c.Id == donation.CampaignId).Include(c => c.Category).FirstAsync();

                byte[] receipt = await GenerateAnsStoreReceipt(donation, campaign, donor);

                IEnumerable<EmailAttachment> attatchments = [ new EmailAttachment(donation.ReceiptNumber, receipt) ];

                await _emailService.SendAsync(donor.Email,
                    donor.FullName,
                    donor.PreferredLanguage == "en" ? $"Donation Succeeded": "إيصال تبرع",
                    DonationSucceededTemplate.Template, 
                    attatchments, 
                    ct);



            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Failed to send receipt email for donation {DonationId}", donationId);
                throw; 

            }


        }
      


        

    



        private async Task<byte[]> GenerateAnsStoreReceipt(Donation donation, Campaign campaign, ApplicationUser? user)
        {
            try
            {
                _logger.LogInformation($"Receipt Number: {donation.ReceiptNumber}");
                var donationReceiptDto = new DonationReceiptDto()
                {
                    CampaignTitle = user?.PreferredLanguage == "en" ? campaign.TitleEn : campaign.TitleAr,
                    Category = user?.PreferredLanguage == "en" ? campaign.Category.NameEn : campaign.Category.NameEn,
                    DonorName = user == null ? null : user.FullName,
                    TransactionDate = donation.CompletedAt ?? DateTime.UtcNow,
                    Amount = donation.Amount.Amount,
                    Currency = donation.Amount.Currency,
                    ReceiptNumber = donation.ReceiptNumber,
                    PrefferredLanguage = user == null ? "en" : user.PreferredLanguage
                };


                byte[] receipt = _pdfGen.GenerateDonationReceipt(donationReceiptDto);
                await _fileStorage.StoreFileAsync(donation.ReceiptNumber, receipt);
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
