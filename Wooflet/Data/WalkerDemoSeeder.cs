using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Wooflet.Models;

namespace Wooflet.Data;

public sealed class WalkerDemoSeeder(
    IServiceScopeFactory serviceScopeFactory,
    IHostEnvironment environment) : IHostedService
{
    private static readonly WalkerSeed[] Walkers =
    [
        new("dev.walker.ava.chen", "Ava Chen", "Portland", "Laurelhurst",
            "A calm, attentive walker who loves sniffari-style routes and keeps every pup moving at their own pace.",
            "/images/walkers/ava-chen.jpg", 28.00m),
        new("dev.walker.mateo.rivera", "Mateo Rivera", "Seattle", "Ballard",
            "A lifelong dog person with a soft spot for senior dogs, neighborhood parks, and patient leash practice.",
            "/images/walkers/mateo-rivera.jpg", 30.00m),
        new("dev.walker.priya.shah", "Priya Shah", "San Francisco", "Inner Sunset",
            "An outdoorsy companion for curious dogs, with a special fondness for steady city walks and coastal trails.",
            "/images/walkers/priya-shah.jpg", 32.00m),
        new("dev.walker.noah.bennett", "Noah Bennett", "Chicago", "Lincoln Park",
            "A reliable, upbeat walker who plans relaxed lakefront outings and enjoys helping shy dogs feel at ease.",
            "/images/walkers/noah-bennett.jpg", 27.00m),
        new("dev.walker.elena.morales", "Elena Morales", "Austin", "Hyde Park",
            "A gentle caregiver experienced with energetic dogs, enrichment breaks, and warm Texas afternoon routines.",
            "/images/walkers/elena-morales.jpg", 29.00m),
        new("dev.walker.james.okafor", "James Okafor", "Denver", "Capitol Hill",
            "A mountain-loving walker who brings a thoughtful pace, clear updates, and plenty of time for water breaks.",
            "/images/walkers/james-okafor.jpg", 31.00m)
    ];

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
        {
            return;
        }

        using var scope = serviceScopeFactory.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if (!await roleManager.RoleExistsAsync(UserRoles.Walker))
        {
            throw new InvalidOperationException(
                $"The '{UserRoles.Walker}' role must exist before demo walkers can be seeded.");
        }

        foreach (var walker in Walkers)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await GetOrCreateUserAsync(userManager, walker);
            if (!await userManager.IsInRoleAsync(user, UserRoles.Walker))
            {
                EnsureSucceeded(
                    await userManager.AddToRoleAsync(user, UserRoles.Walker),
                    $"assign the '{UserRoles.Walker}' role to '{walker.UserName}'");
            }

            var profile = await dbContext.WalkerProfiles
                .SingleOrDefaultAsync(item => item.ApplicationUserId == user.Id, cancellationToken);
            if (profile is null)
            {
                dbContext.WalkerProfiles.Add(new WalkerProfile
                {
                    ApplicationUserId = user.Id,
                    Bio = walker.Bio,
                    PhotoPath = walker.PhotoPath,
                    PricePerWalk = walker.PricePerWalk,
                    Area = walker.Area
                });
            }
            else
            {
                profile.Bio = walker.Bio;
                profile.PhotoPath = walker.PhotoPath;
                profile.PricePerWalk = walker.PricePerWalk;
                profile.Area = walker.Area;
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static async Task<ApplicationUser> GetOrCreateUserAsync(
        UserManager<ApplicationUser> userManager,
        WalkerSeed walker)
    {
        var user = await userManager.FindByNameAsync(walker.UserName);
        if (user is not null)
        {
            return user;
        }

        user = new ApplicationUser
        {
            UserName = walker.UserName,
            FullName = walker.FullName,
            City = walker.City
        };

        EnsureSucceeded(
            await userManager.CreateAsync(user, CreateOneTimePassword()),
            $"create development walker '{walker.UserName}'");

        return user;
    }

    private static string CreateOneTimePassword() =>
        $"Wf!{Convert.ToHexString(RandomNumberGenerator.GetBytes(32))}a1";

    private static void EnsureSucceeded(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Unable to {operation}: {string.Join("; ", result.Errors.Select(error => error.Description))}");
        }
    }

    private sealed record WalkerSeed(
        string UserName,
        string FullName,
        string City,
        string Area,
        string Bio,
        string PhotoPath,
        decimal PricePerWalk);
}
