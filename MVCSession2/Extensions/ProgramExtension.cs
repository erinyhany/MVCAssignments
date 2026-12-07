using Microsoft.EntityFrameworkCore;
using MVCSession2.Contexts;
using MVCSession2.DataSeeding;

namespace MVCSession2.Extensions
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedDatabaseAsync(this WebApplication app, CancellationToken ct = default)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pendingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying {pendingMigrations.Count} migrations...");
                await dbContext.Database.MigrateAsync();
                logger.LogInformation("Migrations applied successfully.");
            }

            var seedFilePath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            // OR  --> var seedFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");

            await GymDataSeeding.SeedAsync(dbContext, seedFilePath, logger);
        }
    }
}
