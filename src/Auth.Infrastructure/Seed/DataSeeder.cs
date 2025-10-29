using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Permission;
using Auth.Domain.Entities.Role;
using Auth.Domain.Entities.RolePermission;
using Auth.Domain.Entities.User;
using Auth.Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Seed;
public class DataSeeder(AppDbContext context, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager) : IDataSeeder
{
    public async Task SeedAsync()
    {
        if (context.Database.GetPendingMigrations().Any())
        {
            await context.Database.MigrateAsync();
        }

        await SeedPermissionsAsync();
        await SeedRolesAsync();
        await SeedUsersAsync();
        await SeedRolePermissionsAsync();
    }
    private async Task SeedPermissionsAsync()
    {
        foreach (var (code, name) in Permissions.All)
        {
            var exists = await context.Permissions.AnyAsync(p => p.Code == code);
            if (!exists)
            {
                var category = code.Split('.')[0];
                var permission = new Permission
                {
                    Name = name,
                    Code = code,
                    Description = name,
                    Category = category
                };

                context.Permissions.Add(permission);
            }
        }

        await context.SaveChangesAsync();
    }

    private async Task SeedRolesAsync()
    {
        var roles = new[]
        {
            new { Name = Roles.SuperAdmin, Description = "Super Administrator with all permissions" },
            new { Name = Roles.Admin, Description = "Administrator with management permissions" },
            new { Name = Roles.User, Description = "Regular user with limited permissions" }
        };

        foreach (var roleInfo in roles)
        {
            var exists = await roleManager.RoleExistsAsync(roleInfo.Name);
            if (!exists)
            {
                var role = new AppRole
                {
                    Name = roleInfo.Name,
                    NormalizedName = roleInfo.Name.ToUpper(),
                    Description = roleInfo.Description
                };

                await roleManager.CreateAsync(role);
            }
        }
    }

    private async Task SeedUsersAsync()
    {
        var superAdminExists = await userManager.FindByEmailAsync("admin@system.com");
        if (superAdminExists == null)
        {
            var superAdmin = new AppUser
            {
                UserName = "admin",
                Email = "admin@system.com",
                FirstName = "Super",
                LastName = "Admin",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(superAdmin, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(superAdmin, Roles.SuperAdmin);
            }
        }
    }

    private async Task SeedRolePermissionsAsync()
    {
        var superAdminRole = await roleManager.FindByNameAsync(Roles.SuperAdmin);
        if (superAdminRole != null)
        {
            var allPermissions = await context.Permissions.ToListAsync();

            foreach (var permission in allPermissions)
            {
                var exists = await context.RolePermissions
                    .AnyAsync(rp => rp.RoleId == superAdminRole.Id && rp.PermissionId == permission.Id);

                if (!exists)
                {
                    var rolePermission = new RolePermission
                    {
                        RoleId = superAdminRole.Id,
                        PermissionId = permission.Id
                    };

                    context.RolePermissions.Add(rolePermission);
                }
            }
        }

        await context.SaveChangesAsync();
    }
}
