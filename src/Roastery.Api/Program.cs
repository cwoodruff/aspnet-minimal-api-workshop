using Microsoft.EntityFrameworkCore;
using Roastery.Api.Data;
using Roastery.Api.Endpoints;
using Roastery.Api.Errors;
using Roastery.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<RoasteryDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Roastery")));
builder.Services.AddScoped<IProductCatalog, EfProductCatalog>();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<RoasteryDbContext>();
    await db.Database.MigrateAsync();
    await Seed.RunAsync(db);
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();

app.MapGet("/health", () => "Healthy").ExcludeFromDescription();
app.MapProductEndpoints();
app.MapOrderEndpoints();

app.MapOpenApi();
app.MapScalarApiReference();

app.Run();
