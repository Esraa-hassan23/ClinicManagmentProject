using ClinicManagment.Context;
using ClinicManagment.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagment
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var DbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

            var pending = (await DbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pending.Count() > 0)
            {
                logger.LogInformation($"Applying : {pending.Count()} Migrations");
                await DbContext.Database.MigrateAsync();
            }

            var filepath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");

            await ClinicDataSeeder.SeedData(DbContext, filepath, logger);
        }
    }
}
