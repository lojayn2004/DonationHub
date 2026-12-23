using DonationHub.Application.Common.Contracts;
using Microsoft.Extensions.Hosting;

namespace DonationHub.Infrastructure.Implementations.Storage
{
    internal class FileStorage(IHostEnvironment env) : IFileStoarge
    {
        public async Task StoreFileAsync(string fileName, byte[] file)
        {
            var folder = Path.Combine(env.ContentRootPath, "uploads");
            Directory.CreateDirectory(folder); 

            await File.WriteAllBytesAsync(Path.Combine(folder, fileName), file);
        }
    }
}
