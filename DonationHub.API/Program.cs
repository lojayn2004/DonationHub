using DonationHub.API;
using DonationHub.API.Authorization;
using DonationHub.API.Extensions;
using DonationHub.API.Factories;
using DonationHub.API.Middleware;
using DonationHub.API.RateLimiting;
using DonationHub.Application;
using DonationHub.Application.Common.Contracts;
using DonationHub.Shared.Options;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();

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
var supportedCultures = new[] { "en", "ar" };
app.UseRequestLocalization(options =>
{
    options.SetDefaultCulture("en")
           .AddSupportedCultures(supportedCultures)
           .AddSupportedUICultures(supportedCultures);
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


