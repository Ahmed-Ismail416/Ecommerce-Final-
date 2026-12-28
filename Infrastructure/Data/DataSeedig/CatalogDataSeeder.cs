using Domain.Common;
using Domain.Contracts;
using Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Data.DataSeedig
{
    internal class CatalogDataSeeder(StoreDbContext dbcontext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task DataSeedingAsync(CancellationToken ct = default)
        {
            //append the migrations
            var appendingMigrations = await dbcontext.Database.GetPendingMigrationsAsync(ct);
            if (appendingMigrations.Any())
            {
                await dbcontext.Database.MigrateAsync(ct);
            }

            //build the Path
            var rootPath = Path.Combine(AppContext.BaseDirectory, "DataSeeding");

            //seed data
            await SeedIfEmpty<ProductBrand, int>(rootPath, "brands.json",ct);
            await SeedIfEmpty<ProductType, int>(rootPath, "types.json",ct);
            await SeedIfEmpty<Product, int>(rootPath, "products.json",ct);

        }
        private async Task SeedIfEmpty<T, Tkey>(string rootPath, string fileName, CancellationToken ct = default) where T : BaseEntity<Tkey>
        {
            //check if there is data in the table
            if(await dbcontext.Set<T>().AnyAsync(ct) )
            {
                logger.LogInformation($"Data already exists in table {typeof(T).Name}, skipping seeding.");
                return;
            }
            //build the path to the seed data file
            var filePath = Path.Combine(rootPath, fileName);
            if(!File.Exists(filePath))
            {
                logger.LogInformation($"Seed data file {fileName} not found, skipping seeding.");
                return;
            }
            await using var sream = File.OpenRead(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            };
            var data = await JsonSerializer.DeserializeAsync<List<T>>(sream, options, ct);
            if( data?.Any() ?? false)
            {
                await dbcontext.Set<T>().AddRangeAsync(data,ct);
                await dbcontext.SaveChangesAsync(ct);
                logger.LogInformation($"Seeded {data.Count} records into table {typeof(T).Name}.");
            }
            logger.LogInformation(
            "Seeded {Count} records into table {EntityName}.",
            data?.Count,
            typeof(T).Name);
        }



    }



        
}
