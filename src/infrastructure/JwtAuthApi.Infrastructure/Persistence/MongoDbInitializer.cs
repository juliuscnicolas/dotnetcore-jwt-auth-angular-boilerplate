using JwtAuthApi.Application.Abstractions.Identity;
using JwtAuthApi.Application.Abstractions.Persistence;
using JwtAuthApi.Domain.Common.Constants;
using JwtAuthApi.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JwtAuthApi.Infrastructure.Persistence;

public static class MongoDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var repository = scope.ServiceProvider.GetRequiredService<IApplicationUserRepository>();
        var passwordHasherService = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        await repository.EnsureIndexesAsync(CancellationToken.None);

        var adminEmail = configuration["Seed:AdminEmail"];
        var adminPassword = configuration["Seed:AdminPassword"];
        var adminUserName = configuration["Seed:AdminUserName"];
        var adminFullName = configuration["Seed:AdminFullName"];

        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword) ||
            string.IsNullOrWhiteSpace(adminUserName))
        {
            return;
        }

        var admin = await repository.GetByEmailAsync(adminEmail, CancellationToken.None);

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString("N"),
                Email = adminEmail.Trim(),
                NormalizedEmail = adminEmail.Trim().ToUpperInvariant(),
                UserName = adminUserName.Trim(),
                NormalizedUserName = adminUserName.Trim().ToUpperInvariant(),
                FullName = string.IsNullOrWhiteSpace(adminFullName) ? "System Administrator" : adminFullName.Trim(),
                EmailConfirmed = true,
                Roles = [ApplicationRoles.Admin, ApplicationRoles.User]
            };

            admin.PasswordHash = passwordHasherService.HashPassword(admin, adminPassword);
            await repository.CreateAsync(admin, CancellationToken.None);
            return;
        }

        var shouldUpdate = false;

        if (!admin.Roles.Contains(ApplicationRoles.Admin))
        {
            admin.Roles.Add(ApplicationRoles.Admin);
            shouldUpdate = true;
        }

        if (!admin.Roles.Contains(ApplicationRoles.User))
        {
            admin.Roles.Add(ApplicationRoles.User);
            shouldUpdate = true;
        }

        if (shouldUpdate)
        {
            await repository.UpdateAsync(admin, CancellationToken.None);
        }
    }
}