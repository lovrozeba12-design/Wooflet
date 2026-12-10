using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Wooflet.Models;

namespace Wooflet.Data;

public sealed class IdentityRoleSeeder(IServiceScopeFactory serviceScopeFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var roleName in UserRoles.All)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            IdentityResult result;
            try
            {
                result = await roleManager.CreateAsync(new IdentityRole(roleName));
            }
            catch (DbUpdateException)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                {
                    continue;
                }

                throw;
            }

            if (!result.Succeeded && !await roleManager.RoleExistsAsync(roleName))
            {
                throw new InvalidOperationException(
                    $"Unable to create the '{roleName}' role: {string.Join("; ", result.Errors.Select(error => error.Description))}");
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
