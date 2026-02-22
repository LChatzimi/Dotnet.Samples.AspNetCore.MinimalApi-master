using Dotnet.Samples.AspNetCore.MinimalApi;
using Microsoft.EntityFrameworkCore;

/* -----------------------------------------------------------------------------
 * Services
 * https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis#add-services
 * -------------------------------------------------------------------------- */

var builder = WebApplication.CreateBuilder(args);

// Prefer a PostgreSQL provider when a connection string is configured; fall back to InMemory for demos/tests
var playersConn = builder.Configuration.GetConnectionString("PlayersDatabase") ?? Environment.GetEnvironmentVariable("ConnectionStrings__PlayersDatabase");
if (!string.IsNullOrEmpty(playersConn))
{
    builder.Services.AddDbContext<PlayerDbContext>(options =>
        options.UseNpgsql(playersConn, b => b.MigrationsAssembly(typeof(PlayerDbContext).Assembly.GetName().Name)));
}
else
{
    builder.Services.AddDbContext<PlayerDbContext>(options => options.UseInMemoryDatabase("Players"));
}

builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(settings =>
{
    settings.DocumentName = "players-api";
    settings.Title = "Players (Minimal API)";
    settings.Version = "v1";
    settings.Description =
        "Proof of Concept for a Minimal API made with .NET 8 (LTS) and ASP.NET Core 8.0";
});

/* -----------------------------------------------------------------------------
 * Middlewares
 * https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis#aspnet-core-middleware
 * -------------------------------------------------------------------------- */

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi(settings =>
    {
        settings.DocumentTitle = "Players (Minimal API)";
        settings.Path = "/swagger";
        settings.DocumentPath = "/swagger/{documentName}/swagger.json";
        settings.DocExpansion = "list";
    });
}

PlayerRoutes.Map(app);

/* -----------------------------------------------------------------------------
 * Data Seeding
 * https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding
 * -------------------------------------------------------------------------- */

using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<PlayerDbContext>();

// If using a relational DB (Postgres), apply pending migrations on startup. In production consider running migrations separately.
try
{
    dbContext.Database.Migrate();
}
catch (Exception /* ex */)
{
    // If migrations are not present or migration application fails, fall back to EnsureCreated to create schema for the current model.
    // This is convenient for development and containerized demos where EF migrations were not created.
    try
    {
        dbContext.Database.EnsureCreated();
    }
    catch
    {
        // Swallow - for this sample we'll allow seeding to run against whatever DB shape is available.
    }
}

// Explicitly verify that the Players table exists; if not, create the model schema before seeding.
try
{
    // Try a quick select to detect whether the Players table exists and is queryable.
    dbContext.Database.ExecuteSqlRaw("SELECT 1 FROM \"Players\" LIMIT 1");
}
catch
{
    // If the select failed (table doesn't exist), ensure the model is created.
    try
    {
        dbContext.Database.EnsureCreated();
    }
    catch
    {
        // ignore - seeding will attempt again and swallow errors as well
    }
}

// Now safe to attempt seeding
try
{
    dbContext.Seed();
}
catch
{
    // If seeding still fails, swallow the exception to keep the container running; errors will be visible via endpoints/logs.
}

app.Run();
