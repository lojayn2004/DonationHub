using DonationHub.API;
using DonationHub.API.Authorization;
using DonationHub.API.Extensions;
using DonationHub.API.Factories;
using DonationHub.API.Middleware;
using DonationHub.API.RateLimiting;
using DonationHub.Application;
using DonationHub.Application.Common.Contracts;
using DonationHub.Shared.Localization;
using DonationHub.Shared.Options;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

using Scalar.AspNetCore;
using DonationHub.Application.Features.Campaigns;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddLocalization();
builder.Services.AddControllers()
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = 
        (_, factory) => factory.Create(typeof(SharedResources));
    });

builder.Services.AddOptionsConfiguration(builder.Configuration);
builder.Services.AddDonationHubRateLimiting(builder.Configuration);

builder.Services.AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration, 
    builder.Environment);

builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.ReportApiVersions = true;
        options.ApiVersionReader = new UrlSegmentApiVersionReader();
    })
    .AddMvc()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

builder.Services.AddOpenApi("v1", options =>
{
    options.ShouldInclude = description => description.GroupName == "v1";
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = ValidationProblemFactory.Create;
});


var corsSettings = builder.Configuration
    .GetSection(CorsOptions.SectionName)
    .Get<CorsOptions>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontendApp", policy =>
    {
        policy.WithOrigins(corsSettings.AllowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

// ==================================================== AUTHORIZATION ====================================================

builder.Services.AddAuthorization(options =>
{
    // for creating campaigns, only the role is checked, not the ownership
    options.AddPolicy(Policies.CanManageCampaigns,
          p => p.RequireRole(Roles.CampaignManager, Roles.Admin));

    // for updating/deleting campaigns, both the role and the ownership are checked
    options.AddPolicy(Policies.CampaignOwner,
       p => p.AddRequirements(new CampaignOwnershipRequirement()));
});

builder.Services.AddScoped<IAuthorizationHandler, CampaignOwnershipHandler>();

var app = builder.Build();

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
app.UseCors("AllowFrontendApp");

//app.UseHttpsRedirection();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers();

app.Run();


