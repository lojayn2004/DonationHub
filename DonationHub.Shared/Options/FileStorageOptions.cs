

namespace DonationHub.Shared.Options
{
    public sealed class FileStorageOptions
    {
        public const string SectionName = "FileStorage";
        public string BasePath { get; set; } = "/app/uploads";
    }
}
