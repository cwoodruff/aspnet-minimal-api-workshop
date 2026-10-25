var builder = DistributedApplication.CreateBuilder(args);

var payments = builder.AddProject<Projects.Roastery_Payments>("payments");

builder.AddProject<Projects.Roastery_Api>("api")
       .WithReference(payments)
       .WaitFor(payments)
       // Environment variables beat appsettings.json, so this replaces the
       // standalone localhost URL with the service-discovery name.
       .WithEnvironment("Payments__BaseUrl", "https+http://payments")
       .WithExternalHttpEndpoints();

builder.Build().Run();
