using Domain.Contracts;
using Infrastructure.Identity.Data;
using Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data.DataSeedig
{
    internal class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityContext context;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ILogger logger;

        public IdentityDataSeeder(StoreIdentityContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<IdentityDataSeeder> logger)
        {
            this.context = context;
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.logger = logger;
        }
        public async Task DataSeedingAsync(CancellationToken ct = default)
        {
            
            try
            {
                //migrations
                var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                {
                    await context.Database.MigrateAsync(ct);
                }

                // roles 
                if (!await roleManager.Roles.AnyAsync(ct))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                //users
                if (!await userManager.Users.AnyAsync(ct))
                {
                    var user = new ApplicationUser
                    {
                        DisplayName = "Admin",
                        Email = "admin@example.com",
                        UserName = "admin"
                    };
                    var createUser = await userManager.CreateAsync(user, "Google00##");

                    if (createUser.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "Admin");
                    }
                    else
                    {
                        logger.LogWarning($"Failed to create user: {string.Join(",", createUser.Errors.Select(e => e.Description))}");
                    }
                }


            }
            catch (Exception)
            {

                logger.LogError($"Error in Seeding Identity");
                return;
            }

        }
    }
}
