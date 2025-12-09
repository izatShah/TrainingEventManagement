using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using System.IO;
using Data;

var builder = WebApplication.CreateBuilder(args);

// --------------------------
// SERVICES
// --------------------------

// Minimal API OpenAPI generation (built-in)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
// Add controllers support (required for attribute routed controllers)
builder.Services.AddControllers();


// Register PostgreSQL DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
           .UseSnakeCaseNamingConvention());

var app = builder.Build();

// --------------------------
// DATABASE MIGRATION + SEED
// --------------------------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate();
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

// --------------------------
// LOG ENVIRONMENT
// --------------------------
var loggerEnv = app.Services.GetRequiredService<ILogger<Program>>();
loggerEnv.LogInformation("Application running in environment: {env}", app.Environment.EnvironmentName);

// --------------------------
// HTTPS REDIRECTION
// --------------------------
app.UseHttpsRedirection();

// --------------------------
// SERVE VUE FRONTEND
// --------------------------
var clientDistPath = Path.Combine(Directory.GetCurrentDirectory(), "client", "dist");
if (Directory.Exists(clientDistPath))
{
    app.UseDefaultFiles(new DefaultFilesOptions
    {
        FileProvider = new PhysicalFileProvider(clientDistPath),
        DefaultFileNames = new List<string> { "index.html" }
    });

    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(clientDistPath),
        RequestPath = ""
    });

    app.MapFallback(async context =>
    {
        context.Response.ContentType = "text/html";
        await context.Response.SendFileAsync(Path.Combine(clientDistPath, "index.html"));
    });
}

// --------------------------
// MAP CONTROLLERS (if any) AND ENDPOINTS
// --------------------------
app.MapControllers();

// Test endpoint
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

// --------------------------
// MAP BUILT-IN OPENAPI JSON
// --------------------------
app.MapOpenApi();  // JSON only, no Swagger UI

app.Run();

// --------------------------
// RECORD TYPE
// --------------------------
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
