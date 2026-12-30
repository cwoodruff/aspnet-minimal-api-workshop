var builder = DistributedApplication.CreateBuilder(args);

var payments = builder.AddDotnetProject("payments", "../Roastery.Payments/Roastery.Payments.csproj");

builder.AddDotnetProject("api", "../Roastery.Api/Roastery.Api.csproj")
       .WithReference(payments)
       .WaitFor(payments)
       // Environment variables beat appsettings.json, so this replaces the
       // standalone localhost URL with the service-discovery name.
       .WithEnvironment("Payments__BaseUrl", "https+http://payments")
       .WithExternalHttpEndpoints();

builder.Build().Run();
