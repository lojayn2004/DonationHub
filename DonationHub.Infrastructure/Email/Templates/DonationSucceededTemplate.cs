using System.Globalization;
using System.Net;
using DonationHub.Application.Features.Donations.Common;

namespace DonationHub.Infrastructure.Email.Templates
{
    internal static class DonationSucceededTemplate
    {
        public static string GetHtml(DonationReceiptDto donationDetails)
        {
            var isArabic = donationDetails.PrefferredLanguage == "ar";
            var culture = CultureInfo.GetCultureInfo(isArabic ? "ar-EG" : "en-US");
            var direction = isArabic ? "rtl" : "ltr";
            var title = isArabic ? "تأكيد نجاح التبرع" : "Donation Succeeded";
            var greeting = isArabic ? "شكرًا لك على كرمك." : "Thank you for your generosity.";
            var anonymousDonor = isArabic ? "متبرع مجهول" : "Anonymous Donor";
            var donorName = string.IsNullOrWhiteSpace(donationDetails.DonorName)
                ? anonymousDonor
                : donationDetails.DonorName;
            var amount = $"{donationDetails.Amount.ToString("N2", culture)} {donationDetails.Currency}";
            var transactionDate = donationDetails.TransactionDate.ToString("dd MMMM yyyy, HH:mm 'UTC'", culture);
            var receiptNumberLabel = isArabic ? "رقم الإيصال" : "Receipt Number";
            var transactionDateLabel = isArabic ? "تاريخ المعاملة" : "Transaction Date";
            var campaignLabel = isArabic ? "الحملة" : "Campaign";
            var categoryLabel = isArabic ? "الفئة" : "Category";
            var donorLabel = isArabic ? "اسم المتبرع" : "Donor";
            var amountLabel = isArabic ? "المبلغ" : "Amount";

            return $"""
                <!DOCTYPE html>
                <html lang="{(isArabic ? "ar" : "en")}" dir="{direction}">
                <head>
                    <meta charset="utf-8">
                    <meta name="viewport" content="width=device-width, initial-scale=1">
                    <title>{title}</title>
                </head>
                <body style="margin:0;padding:24px;background-color:#f4f6f8;font-family:Arial,sans-serif;color:#263238;">
                    <main style="max-width:600px;margin:0 auto;padding:32px;background-color:#ffffff;border-radius:8px;">
                        <h1 style="margin-top:0;color:#1565c0;">{title}</h1>
                        <p>{greeting}</p>
                        <table style="width:100%;border-collapse:collapse;margin-top:24px;">
                            <tr><th style="padding:12px;border-bottom:1px solid #e0e0e0;text-align:start;">{receiptNumberLabel}</th><td style="padding:12px;border-bottom:1px solid #e0e0e0;">{WebUtility.HtmlEncode(donationDetails.ReceiptNumber)}</td></tr>
                            <tr><th style="padding:12px;border-bottom:1px solid #e0e0e0;text-align:start;">{transactionDateLabel}</th><td style="padding:12px;border-bottom:1px solid #e0e0e0;">{WebUtility.HtmlEncode(transactionDate)}</td></tr>
                            <tr><th style="padding:12px;border-bottom:1px solid #e0e0e0;text-align:start;">{campaignLabel}</th><td style="padding:12px;border-bottom:1px solid #e0e0e0;">{WebUtility.HtmlEncode(donationDetails.CampaignTitle)}</td></tr>
                            <tr><th style="padding:12px;border-bottom:1px solid #e0e0e0;text-align:start;">{categoryLabel}</th><td style="padding:12px;border-bottom:1px solid #e0e0e0;">{WebUtility.HtmlEncode(donationDetails.Category)}</td></tr>
                            <tr><th style="padding:12px;border-bottom:1px solid #e0e0e0;text-align:start;">{donorLabel}</th><td style="padding:12px;border-bottom:1px solid #e0e0e0;">{WebUtility.HtmlEncode(donorName)}</td></tr>
                            <tr><th style="padding:12px;text-align:start;">{amountLabel}</th><td style="padding:12px;">{WebUtility.HtmlEncode(amount)}</td></tr>
                        </table>
                    </main>
                </body>
                </html>
                """;
        }
    }
}
