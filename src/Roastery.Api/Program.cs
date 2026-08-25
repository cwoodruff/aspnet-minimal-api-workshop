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
app.MapScalarApiReference();

app.Run();
