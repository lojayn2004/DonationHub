using DonationHub.Shared.Options;

namespace DonationHub.API.Extensions
{
    public static class AddOptions
    {
        public static IServiceCollection AddOptionsConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<JwtOptions>()
                    .BindConfiguration("JwtOptions")
                    .ValidateDataAnnotations()
                    .ValidateOnStart();


            services.AddOptions<DonationOptions>()
                .BindConfiguration("DonationOptions")
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddOptions<SeedAdminOptions>()
                .BindConfiguration("AdminSeedOptions")
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddOptions<CorsOptions>()
              .BindConfiguration("CorsOptions")
              .ValidateDataAnnotations()
              .ValidateOnStart();

            services.AddOptions<RateLimitOptions>()
                .BindConfiguration(RateLimitOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddOptions<CacheOptions>()
                .BindConfiguration(CacheOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddOptions<HangfireDashboardOptions>()
                    .BindConfiguration(HangfireDashboardOptions.SectionName)
                    .ValidateDataAnnotations()
                    .ValidateOnStart();

            services.AddOptions<FileStorageOptions>()
                  .BindConfiguration(FileStorageOptions.SectionName)
                  .ValidateDataAnnotations()
                  .ValidateOnStart();

            services.AddOptions<EmailOptions>()
                  .BindConfiguration(EmailOptions.SectionName)
                  .ValidateDataAnnotations()
                  .ValidateOnStart();
            return services;
        }
    }
}
