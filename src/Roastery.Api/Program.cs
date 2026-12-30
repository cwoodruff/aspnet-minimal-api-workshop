using System.Text;
using System.Threading.Channels;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Roastery.Api.Auth;
using Roastery.Api.Background;
using Roastery.Api.Observability;
using Roastery.Api.Payments;
using Roastery.Api.Data;
using Roastery.Api.Endpoints;
using Roastery.Api.Errors;
using Roastery.Api.Models;
using Roastery.Api.Options;
using Roastery.Api.Services;
using Asp.Versioning;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
// Kestrel writes the Server header after middleware runs, so it has to be turned off here.
builder.WebHost.ConfigureKestrel(o => o.AddServerHeader = false);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

builder.Services.AddDbContext<RoasteryDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Roastery")));
builder.Services.AddScoped<IProductCatalog, EfProductCatalog>();
builder.Services.AddSingleton(TimeProvider.System);

// ----- Caching, background work, resilient payments, health -----
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy("Products", policy => policy
        .Expire(TimeSpan.FromMinutes(5))
        .SetVaryByQuery("roast", "inStock")
        .Tag("products"));
});
builder.Services.AddHybridCache();
builder.Services.AddScoped<IProductPricing, HybridCacheProductPricing>();

builder.Services.AddSingleton(Channel.CreateBounded<OrderReadyMessage>(
    new BoundedChannelOptions(100) { FullMode = BoundedChannelFullMode.Wait }));
builder.Services.AddHostedService<OrderReadyNotifier>();

// ServiceDefaults already gives every HttpClient the standard resilience handler.
builder.Services.AddHttpClient<PaymentClient>(client =>
        client.BaseAddress = new Uri(builder.Configuration["Payments:BaseUrl"] ?? "https+http://payments"));

builder.Services.AddHealthChecks()
    .AddDbContextCheck<RoasteryDbContext>();

builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

// ----- Identity -----
builder.Services.AddIdentityCore<RoasteryUser>(o => o.User.RequireUniqueEmail = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<RoasteryDbContext>()
    .AddApiEndpoints();

// ----- Authentication (JWT) -----
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ClockSkew = TimeSpan.FromSeconds(30),
        };
    })
    // MapIdentityApi's /login signs in through Identity's own bearer-token scheme. JWT stays the
    // default, so those opaque tokens are not accepted by our endpoints; /api/auth/token issues ours.
    .AddBearerToken(IdentityConstants.BearerScheme);

// ----- Authorization -----
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Staff", p => p.RequireRole("Staff"))
    .AddPolicy("OwnsOrder", p => p.AddRequirements(new OwnsOrderRequirement()));
builder.Services.AddScoped<IAuthorizationHandler, OwnsOrderHandler>();

// ----- Rate limiting -----
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("auth", o =>
    {
        o.Window = TimeSpan.FromMinutes(1);
        o.PermitLimit = 5;
        o.QueueLimit = 0;
    });
    // UseRateLimiter runs before UseAuthentication, so there is no user yet: partition by client IP.
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetSlidingWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new SlidingWindowRateLimiterOptions
            {
                Window = TimeSpan.FromSeconds(10), PermitLimit = 100, SegmentsPerWindow = 5, QueueLimit = 0
            }));
});

// ----- CORS -----
const string FrontendCors = "Frontend";
builder.Services.AddCors(options => options.AddPolicy(FrontendCors, policy =>
    policy.WithOrigins("https://localhost:5173").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<RoasteryDbContext>();
    await db.Database.MigrateAsync();
    await Seed.RunAsync(db);
    await IdentitySeed.RunAsync(scope.ServiceProvider);
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
if (!app.Environment.IsDevelopment()) app.UseHsts();
app.UseSecurityHeaders();
app.UseRateLimiter();
app.UseCors(FrontendCors);
app.UseAuthentication();
app.UseAuthorization();
app.UseOutputCache();

app.MapDefaultEndpoints();
var versions = app.NewApiVersionSet()
    .HasApiVersion(new ApiVersion(1))
    .HasApiVersion(new ApiVersion(2))
    .ReportApiVersions()
    .Build();

var v1 = app.MapGroup("/api/v{version:apiVersion}").WithApiVersionSet(versions).MapToApiVersion(1);
v1.MapProductEndpoints();
v1.MapOrderEndpoints();

// v2 adds an Origin field to a single product endpoint to demonstrate side-by-side versions.
app.MapGroup("/api/v{version:apiVersion}").WithApiVersionSet(versions).MapToApiVersion(2)
   .MapProductEndpointsV2();

// Identity's register/login/refresh endpoints, plus our claims-carrying token endpoint.
var auth = app.MapGroup("/api/auth").WithTags("Auth").RequireRateLimiting("auth");
auth.MapIdentityApi<RoasteryUser>();
auth.MapTokenEndpoint();

app.MapOpenApi();
// Hide Scalar's toolbar, its sign-up popup and the link to its hosted API client.
app.MapScalarApiReference(options => options
    .HideDeveloperTools()
    .HideClientButton());

app.Run();

public partial class Program { }
