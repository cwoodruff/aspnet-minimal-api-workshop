var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseHttpsRedirection();

// BUG: wrong Produces — this endpoint returns a string, not an int.
// You fix this in Lab 1, Step 5, and watch the OpenAPI document correct itself.
app.MapGet("/health", () => "Healthy").Produces<int>(StatusCodes.Status200OK);

app.Run();
