
namespace DonationHub.Shared.Options
{
    public class EmailOptions
    {
        public const string SectionName = "Email";
        public string Host { get; set; } = "";
        public int Port { get; set; }
        public string SenderEmail { get; set; } = "";
        public string SenderName { get; set; } = "";
        public string? Username { get; set; }  
        public string? Password { get; set; }   
        public bool UseStartTls { get; set; }
    }
}
