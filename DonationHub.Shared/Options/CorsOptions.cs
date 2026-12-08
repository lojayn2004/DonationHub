
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Shared.Options
{
    public class CorsOptions
    {

        public readonly static string SectionName = "CorsOptions";

        [Required]
        [MinLength(1, ErrorMessage = "Cors:AllowedOrigins must contain at least one origin.")]
        public string[] AllowedOrigins { get; set; } = [];
    }
}
