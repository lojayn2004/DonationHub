using Asp.Versioning;
using DonationHub.API.Authorization;
using DonationHub.API.Extensions;
using DonationHub.API.Factories;
using DonationHub.API.HealthChecks;
using DonationHub.API.Middleware;
using DonationHub.API.RateLimiting;
using DonationHub.Application;
using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Campaigns;
using DonationHub.Shared.Localization;
using DonationHub.Shared.Options;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using Serilog;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddLocalization();
builder.Services.AddControllers()
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = 
        (_, factory) => factory.Create(typeof(SharedResources));
    });

builder.Services.AddHealthChecks();
// =============================================== Add Serilog ===================================================
builder.Services.AddSerilog((services, config) => config
    .ReadFrom.Configuration(builder.Configuration));

// =============================================== CONFIGURATIONS FROM appsettings.json ===============================================
builder.Services.AddOptionsConfiguration(builder.Configuration);

// =============================================== RATE LIMITING ===============================================
builder.Services.AddDonationHubRateLimiting(builder.Configuration);


// =============================================== INFRASTRUCTURE AND APPLICATION SERVICES ===============================================
builder.Services.AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration, 
                               builder.Environment);


// =============================================== API VERSIONING ===============================================
// Register API versioning services into the DI container
builder.Services.AddApiVersioning(options =>
{
    // Sets the default API version to 1.0 when no version is explicitly specified by the client.
    options.DefaultApiVersion = new ApiVersion(1, 0);

    // Enables the API to report supported and deprecated API versions
    // via the 'api-supported-versions' and 'api-deprecated-versions' response headers.
    options.ReportApiVersions = true;

    // Configures the API version to be read from the URL segment
    
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
// Integrates API versioning with MVC (controllers/actions) so that
.AddMvc()
// Extends API versioning to work with API Explorer (OpenAPI/Swagger)
// for generating versioned API documentation.
.AddApiExplorer(options =>
{

    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddOpenApi();


// configure cutom validation problem response factory to return localized error messages
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = ValidationProblemFactory.Create;
});


builder.Services.AddHttpContextAccessor();

// =============================================== CORS ===============================================

var corsSettings = builder.Configuration
    .GetSection(CorsOptions.SectionName)
    .Get<CorsOptions>()
    ?? throw new InvalidOperationException(
        $"Configuration section '{CorsOptions.SectionName}' is required.");

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontendApp", policy =>
    {
        policy.WithOrigins(corsSettings.AllowedOrigins)
              .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
              .WithHeaders("Accept", "Authorization", "Content-Type");
    });

   
});

// =============================================== EXCEPTION HANDLING ===============================================
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


// =============================================== CUSTOM SERVICES ===============================================
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

// ==================================================== AUTHORIZATION ====================================================
builder.Services.AddScoped<IAuthorizationHandler, CampaignOwnershipHandler>();


builder.Services.AddAuthorization(options =>
{
    // for creating campaigns, only the role is checked, not the ownership
    options.AddPolicy(Policies.CanManageCampaigns,
          p => p.RequireRole(Roles.CampaignManager, Roles.Admin));

    // for updating/deleting campaigns, both the role and the ownership are checked
    options.AddPolicy(Policies.CampaignOwner,
       p => p.AddRequirements(new CampaignOwnershipRequirement()));
});



var app = builder.Build();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false,                       // run zero checks → always Healthy if process responds
    ResponseWriter = HealthCheckResponseWriter.WriteAsync
}).AllowAnonymous();

// Readiness: SQL Server + Redis + file storage
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = HealthCheckResponseWriter.WriteAsync
}).AllowAnonymous();

app.UseHealthChecks("/health");

var dashboardOpts = app.Services.GetRequiredService<IOptions<HangfireDashboardOptions>>().Value;

var dashboardOptions = new DashboardOptions
{
    Authorization = new[]
    {
        new Hangfire.Dashboard.BasicAuthorization.BasicAuthAuthorizationFilter(new Hangfire.Dashboard.BasicAuthorization.BasicAuthAuthorizationFilterOptions
        {
            RequireSsl = false, 
            Users = new[]
            {
                new Hangfire.Dashboard.BasicAuthorization.BasicAuthAuthorizationUser
                {
                    Login = dashboardOpts.Username,
                    PasswordClear = dashboardOpts.Password
                }
            }
        })
    }
};

app.UseHangfireDashboard("/hangfire", dashboardOptions);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi("/openapi/{documentName}.json");
    app.MapScalarApiReference(options =>
        options.AddDocument("v1", "DonationHub API v1"));
   
    var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
    await app.Services.SeedDatabaseAsync(lifetime.ApplicationStopping);
}


//    "en" = English, "ar" = Arabic.
var supportedCultures = new[] { "en", "ar" };

// middleware runs on every request and decides which language the user wants
app.UseRequestLocalization(options =>
{
    
    //    If the middleware can't detect a language from the request,
    //    it falls back to this one ("en").
    options.SetDefaultCulture("en")
           .AddSupportedCultures(supportedCultures)
           .AddSupportedUICultures(supportedCultures);

    // Define HOW the middleware detects the user's language.
    //    By default, ASP.NET checks 3 places in this order:
    //      1. Query string  (?culture=ar)
    //      2. Cookie        (.AspNetCore.Culture)
    //      3. Accept-Language HTTP header (sent by the browser)
    //
    //    We REPLACE the default list with ONLY ONE provider: AcceptLanguageHeaderRequestCultureProvider
    //    And it ignores the rest (query string, cookie) and only looks at the Accept-Language header.
    options.RequestCultureProviders =
    [
        new AcceptLanguageHeaderRequestCultureProvider()
    ];

    // Write the detected culture back into the RESPONSE headers.
    //    - SEO , Caching  , Debugging 
    options.ApplyCurrentCultureToResponseHeaders = true;
});




app.UseExceptionHandler();

app.UseRouting();

app.UseSerilogRequestLogging(opts =>
{
    opts.MessageTemplate =
        "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";

    opts.EnrichDiagnosticContext = (diag, http) =>
    {
        diag.Set("TraceId", http.TraceIdentifier);
        diag.Set("UserId", http.User.Identity?.IsAuthenticated == true
            ? http.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            : null);
    };
});



app.UseCors("AllowFrontendApp");

//app.UseHttpsRedirection();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers();

app.Run();


