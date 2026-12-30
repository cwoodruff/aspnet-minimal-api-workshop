---
order: 3
icon: telescope
label: Architecture Review
---
# Architecture Review

**4:40 – 4:48 PM**

We walk the finished `Program.cs` from top to bottom and name every decision made during the day. Nothing in it is accidental.

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(o => o.AddServerHeader = false); // M3: don't announce the server
builder.AddServiceDefaults();                                    // M5: OTel, health, discovery, resilience

builder.Services.AddOpenApi();                                   // M1
builder.Services.AddApiVersioning(/* … */);                      // M5

builder.Services.AddDbContext<RoasteryDbContext>(/* SQLite */);  // M2
builder.Services.AddScoped<IProductCatalog, EfProductCatalog>(); // M2
builder.Services.AddSingleton(TimeProvider.System);              // M2: a clock the tests can replace

builder.Services.AddOutputCache(/* … */);                        // M4: cache public responses
builder.Services.AddHybridCache();                               // M4: cache data in handlers
builder.Services.AddScoped<IProductPricing, HybridCacheProductPricing>(); // M4
builder.Services.AddSingleton(Channel.CreateBounded<OrderReadyMessage>(/* … */)); // M4
builder.Services.AddHostedService<OrderReadyNotifier>();         // M4: slow work off the request
builder.Services.AddHttpClient<PaymentClient>(/* … */);          // M4: resilience now comes from ServiceDefaults
builder.Services.AddHealthChecks()
    .AddDbContextCheck<RoasteryDbContext>();                     // M4

builder.Services.AddValidation();                                // M2: annotations are enforced
builder.Services.AddProblemDetails();                            // M2: one error shape
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>(); // M2: binding errors → 400
builder.Services.AddExceptionHandler<DomainExceptionHandler>();  // M2: domain errors → 409

builder.Services.AddIdentityCore<RoasteryUser>(/* … */)/* … */;  // M3
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(/* … */)
    .AddBearerToken(IdentityConstants.BearerScheme);             // M3: only for Identity's /login and /refresh
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Staff", /* … */)
    .AddPolicy("OwnsOrder", /* … */);                            // M3: rules live here, not in handlers
builder.Services.AddScoped<IAuthorizationHandler, OwnsOrderHandler>(); // M3
builder.Services.AddRateLimiter(/* … */);                        // M3
builder.Services.AddCors(/* … */);                               // M3

var app = builder.Build();

if (app.Environment.IsDevelopment()) { /* migrate and seed */ }  // M2, M3

app.UseExceptionHandler();                                       // outermost: catches everything below
app.UseStatusCodePages();
app.UseHttpsRedirection();
if (!app.Environment.IsDevelopment()) app.UseHsts();
app.UseSecurityHeaders();                                        // M3
app.UseRateLimiter();                                            // before auth: cheap rejection first
app.UseCors(FrontendCors);
app.UseAuthentication();                                         // who
app.UseAuthorization();                                          // may they
app.UseOutputCache();                                            // after auth: never caches authenticated responses

app.MapDefaultEndpoints();                                       // M5: /health, /alive
var versions = app.NewApiVersionSet()/* v1, v2 */.Build();       // M5
var v1 = app.MapGroup("/api/v{version:apiVersion}").WithApiVersionSet(versions).MapToApiVersion(1);
v1.MapProductEndpoints();                                        // public GETs cached; staff group locked
v1.MapOrderEndpoints();                                          // whole group authenticated
app.MapGroup("/api/v{version:apiVersion}").WithApiVersionSet(versions).MapToApiVersion(2)
   .MapProductEndpointsV2();                                     // M5: v2 beside v1

var auth = app.MapGroup("/api/auth").WithTags("Auth").RequireRateLimiting("auth");
auth.MapIdentityApi<RoasteryUser>();                             // M3
auth.MapTokenEndpoint();                                         // M3: issues our JWT

app.MapOpenApi();
// Hide Scalar's toolbar, its sign-up popup and the link to its hosted API client.
app.MapScalarApiReference(options => options
    .HideDeveloperTools()
    .HideClientButton());

app.Run();

public partial class Program { }                                 // M4: lets the tests see us
```

## The decisions, named

**Why endpoints are grouped by feature.** A group is the unit you apply policy to: a tag, a filter, an authorization rule, a cache policy, a version. Feature folders keep `Program.cs` readable and make the policy surface visible in one place.

**Why authorization is on groups rather than endpoints.** A rule on the group means the next endpoint someone adds is protected by default. A rule per endpoint means it is open by default. Fail safe.

**Why entities never leave the API.** DTOs decouple the schema from the contract, prevent JSON cycles, and close OWASP API3 by making it impossible for a client to set `Total` or `Status`.

**Why errors have one shape.** Clients write one error handler. Binding failures, validation failures, domain rule violations, and unhandled exceptions all arrive as `application/problem+json`.

**Why identity comes from the token, never the body.** OWASP API1, Broken Object Level Authorization, is the most common API vulnerability there is, and the fix is to refuse to read who-you-are from what-you-sent.

**Why caching lives at two layers.** Output caching serves public responses without running a handler and refuses to cache authenticated ones. `HybridCache` speeds up lookups inside the handlers that do run. They use the same `products` tag but are separate stores, so a product change makes two calls: `EvictByTagAsync` for the output cache and `RemoveByTagAsync` for `HybridCache`.

**Why the notifier runs outside the request.** The barista pressing "Ready" should not wait for an email provider. The handler puts a message on a channel, and a `BackgroundService` inside the API sends the notification, so the request finishes without waiting for it.

**Why the pipeline is in that order.** The exception handler is outermost so it catches everything. Rate limiting is before authentication so abusive traffic is rejected cheaply. Output caching is after authorization so it can honor the rule about authenticated responses.

**Why the tests go through HTTP.** A test that calls a handler method directly skips binding, validation, filters, and authorization, which is most of what can go wrong.
