using Roastery.Api.Endpoints;
using Roastery.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IProductCatalog, InMemoryProductCatalog>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/health", () => "Healthy").ExcludeFromDescription();
app.MapProductEndpoints();

app.MapOpenApi();
// Hide Scalar's toolbar, its sign-up popup and the link to its hosted API client.
app.MapScalarApiReference(options => options
    .HideDeveloperTools()
    .HideClientButton());

app.Run();
