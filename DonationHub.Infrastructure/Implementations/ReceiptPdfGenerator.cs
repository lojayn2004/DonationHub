using System.Globalization;
using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Donations.Common;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DonationHub.Infrastructure.Implementations
{
    internal class ReceiptPdfGenerator (ILogger<ReceiptPdfGenerator> _logger): IReceiptPdfGenerator
    {
        private const string OrganizationName = "DonationHub";

        static ReceiptPdfGenerator()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.UseSystemFonts = true;
        }

        public byte[] GenerateDonationReceipt(DonationReceiptDto donationDto)
        {

            var isArabic = (donationDto.PrefferredLanguage == "ar") ? true : false;

            _logger.LogInformation($"Prefferred Langauge: {donationDto.PrefferredLanguage}");
            _logger.LogInformation($"Is Arabic: {isArabic}");

            var labels = isArabic ? ReceiptLabels.Arabic : ReceiptLabels.English;
            var culture = CultureInfo.GetCultureInfo(isArabic ? "ar-EG" : "en-US");

            var donorName = string.IsNullOrWhiteSpace(donationDto.DonorName)
                ? labels.AnonymousDonor
                : donationDto.DonorName;

            var amount = $"{donationDto.Amount.ToString("N2", culture)} {donationDto.Currency}";
            var date = donationDto.TransactionDate.ToString("dd MMMM yyyy, HH:mm 'UTC'", culture);

            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);

                    //                page.DefaultTextStyle(style => style
                    //.FontFamily("Cairo")
                    //.FontSize(12));
                    page.DefaultTextStyle(style => style
                        .FontFamily("Lato", "Arial")
                        .FontSize(12));

                    if (isArabic)
                        page.ContentFromRightToLeft();

                    page.Header().Element(header => ComposeHeader(header, labels));

                    page.Content().PaddingVertical(25).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(150);
                            columns.RelativeColumn();
                        });

                        AddRow(table, labels.ReceiptNumber, donationDto.ReceiptNumber, isArabic, forceLtr: true);
                        AddRow(table, labels.TransactionDate, date, isArabic);
                        AddRow(table, labels.CampaignTitle, donationDto.CampaignTitle, isArabic);
                        AddRow(table, labels.Category, donationDto.Category, isArabic);
                        AddRow(table, labels.DonorName, donorName, isArabic);
                        AddRow(table, labels.Amount, amount, isArabic, forceLtr: true);
                    });

                    page.Footer().Element(footer => ComposeFooter(footer, labels));
                });
            }).GeneratePdf();
        }

        private static void ComposeHeader(IContainer container, ReceiptLabels labels)
        {
            container
                .BorderBottom(2)
                .BorderColor(Colors.Blue.Darken2)
                .PaddingBottom(10)
                .Column(column =>
                {
                    column.Item().AlignCenter().Text(OrganizationName)
                        .FontSize(22).Bold().FontColor(Colors.Blue.Darken2);
                    column.Item().AlignCenter().Text(labels.Title).FontSize(16).SemiBold();
                    column.Item().AlignCenter().Text(labels.VerifiedHeader)
                        .FontSize(10).FontColor(Colors.Grey.Darken1);
                });
        }

        private static void ComposeFooter(IContainer container, ReceiptLabels labels)
        {
            container
                .BorderTop(1)
                .BorderColor(Colors.Grey.Lighten1)
                .PaddingTop(10)
                .Column(column =>
                {
                    column.Item().AlignCenter().Text(labels.ThankYou).SemiBold();
                    column.Item().AlignCenter().Text(labels.VerifiedFooter)
                        .FontSize(9).FontColor(Colors.Grey.Darken1);
                });
        }

        private static void AddRow(
            TableDescriptor table,
            string label,
            string value,
            bool isArabic,
            bool forceLtr = false)
        {
            table.Cell().Element(CellStyle).Text(label).SemiBold();

            var cell = table.Cell().Element(CellStyle);

            // Keeps receipt numbers and amounts from being reordered on RTL pages.
            if (forceLtr)
            {
                cell = cell.ContentFromLeftToRight();
                cell = isArabic ? cell.AlignRight() : cell.AlignLeft();
            }

            cell.Text(value ?? string.Empty);

            static IContainer CellStyle(IContainer container) => container
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2)
                .PaddingVertical(8);
        }

        private sealed record ReceiptLabels(
            string Title,
            string VerifiedHeader,
            string ReceiptNumber,
            string TransactionDate,
            string CampaignTitle,
            string Category,
            string DonorName,
            string Amount,
            string AnonymousDonor,
            string ThankYou,
            string VerifiedFooter)
        {
            public static readonly ReceiptLabels English = new(
                Title: "Donation Receipt",
                VerifiedHeader: "Verified Organization",
                ReceiptNumber: "Receipt Number",
                TransactionDate: "Transaction Date",
                CampaignTitle: "Campaign",
                Category: "Category",
                DonorName: "Donor Name",
                Amount: "Amount",
                AnonymousDonor: "Anonymous Donor",
                ThankYou: "Thank you for your generosity.",
                VerifiedFooter: "This receipt was issued electronically by DonationHub.");

            public static readonly ReceiptLabels Arabic = new(
                Title: "إيصال تبرع",
                VerifiedHeader: "مؤسسة موثقة",
                ReceiptNumber: "رقم الإيصال",
                TransactionDate: "تاريخ المعاملة",
                CampaignTitle: "الحملة",
                Category: "الفئة",
                DonorName: "اسم المتبرع",
                Amount: "المبلغ",
                AnonymousDonor: "متبرع مجهول",
                ThankYou: "شكرًا لكرمكم.",
                VerifiedFooter: "تم إصدار هذا الإيصال إلكترونيًا بواسطة DonationHub.");
        }
    }
}