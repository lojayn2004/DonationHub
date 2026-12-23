using DonationHub.Application.Common.Contracts;
using DonationHub.Domain.Results.Errors;
using DonationHub.Infrastructure.ContractImplementations;
using DonationHub.Infrastructure.Data;
using DonationHub.Infrastructure.Data.Interceptors;
using DonationHub.Infrastructure.Data.Seeding.Categories;
using DonationHub.Infrastructure.Data.Seeding.Roles;
using DonationHub.Infrastructure.Data.Seeding.Users;
using DonationHub.Infrastructure.Helpers;
using DonationHub.Infrastructure.Implementations;
using DonationHub.Infrastructure.Implementations.Storage;
using DonationHub.Shared.Localization;
using DonationHub.Shared.Options;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using System.Text;


namespace DonationHub.Infrastructure
{
    public static class InfrastructureServicesRegisteration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, 
            IConfiguration configuration, IHostEnvironment environment)
        {
            var redisConfiguration = configuration["Redis:Configuration"] ?? "localhost:6379";
            services.AddStackExchangeRedisCache(options =>
                options.Configuration = redisConfiguration);
          
            services.AddSingleton<ICacheService, DistributedCacheService>();

            if (!environment.IsEnvironment("Testing"))
            {
                services.AddDbContext<ApplicationDbContext>(options =>
                    options
                         .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                         .AddInterceptors(new SoftDeleteInterceptor())
                         //.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)

                 );
            }

            services
               .AddIdentityCore<ApplicationUser>(options =>
               {
                   options.Password.RequireDigit = true;
                   options.Password.RequireLowercase = true;
                   options.Password.RequireUppercase = true;
                   options.Password.RequireNonAlphanumeric = true;
                   options.Password.RequiredLength = 8;
                   options.User.RequireUniqueEmail = true;
               })
               .AddRoles<IdentityRole<Guid>>()
        
               .AddEntityFrameworkStores<ApplicationDbContext>();
           
            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    var jwtOptions = configuration
                        .GetSection("JwtOptions")
                        .Get<JwtOptions>() ?? throw new InvalidOperationException("JWT options not configured");

                    options.TokenValidationParameters = TokenValidationHelper.GetTokenValidationParameters(jwtOptions);



                    // TODO: Refactor this to use method in extendsion class to reduce code lengthh here

                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            context.Response.ContentType = "application/problem+json";

                            var localizer = context.HttpContext.RequestServices
                                .GetRequiredService<IStringLocalizer<SharedResources>>();
                            var problemDetails = new
                            {
                                Title = localizer[AuthErrors.InValidCredentials.Code].Value,
                                Code = AuthErrors.InValidCredentials.Code,
                                Status = StatusCodes.Status401Unauthorized,
                                Type = $"https://httpstatuses.io/401"

                            };
                            await context.Response.WriteAsJsonAsync(problemDetails);
                        },
                        OnForbidden = async context =>
                        {
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            context.Response.ContentType = "application/problem+json";

                            var localizer = context.HttpContext.RequestServices
                                .GetRequiredService<IStringLocalizer<SharedResources>>();
                            var problemDetails = new 
                            {
                                Status = StatusCodes.Status403Forbidden,
                                Title = localizer[AuthErrors.UnAuthorized.Code].Value,

                                Code = AuthErrors.UnAuthorized.Code,
                                Type = $"https://httpstatuses.io/403"
                            };

                            await context.Response.WriteAsJsonAsync(problemDetails);
                        }

                    };
                });


            // =============================== REGISTER SEEDERS ===============================
            services.AddScoped<IDataSeeder, CategoriesSeeder>();
            services.AddScoped<IDataSeeder, RolesSeeder>();
            services.AddScoped<IDataSeeder, UsersSeeder>();


            // =============================== REGISTER SERVICE ===============================
            services.AddScoped(typeof(IQuery<,>), typeof(Query<,>));
            services.AddScoped(typeof(IConcurrencyHandler<>), typeof(ConcurrentHandler<>));
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IJwtUtils, JwtUtils>();
            services.AddScoped<ISequenceGenerator, SequenceGenerator>();

            services.AddHangfire(c => c.UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection")));
            services.AddHangfireServer();

            services.AddHealthChecksServices(configuration);


            services.AddScoped<IEmailService, MailKitEmailService>();
            services.AddScoped<IBackgroundJobService, HangfireBackgroundService>();
            services.AddScoped<IJobSchedular, JobSchedular>();
            services.AddScoped<IReceiptPdfGenerator, ReceiptPdfGenerator>();
            services.AddScoped<IFileStoarge, FileStorage>();

           

            return services;
        }
    
    
    
        public static async Task SeedDatabaseAsync(this IServiceProvider serviceProvider, CancellationToken ct)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await dbContext.Database.MigrateAsync();
            var seeders = scope.ServiceProvider.GetServices<IDataSeeder>();
            foreach(var seeder in seeders)
            {
                
                await seeder.SeedAllAsync(ct);
            }
        }

    }
}
