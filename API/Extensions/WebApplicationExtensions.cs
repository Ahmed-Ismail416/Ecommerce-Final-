using Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace API.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task SeedAndMigrateAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dataSeeders = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
            var IdentitySeeders = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");
            await dataSeeders.DataSeedingAsync();
            await IdentitySeeders.DataSeedingAsync();
        }
    }
}
