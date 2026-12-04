using System.Security.Claims;
using System.Text.Json;
using Duende.IdentityModel;
using Duende.IdentityServer;
using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityServer.Data;

public static class DatabaseSeeder
{
    public const string SeedPassword = "Pass123$";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var serviceProvider = scope.ServiceProvider;

        await serviceProvider.GetRequiredService<ApplicationDbContext>()
            .Database.MigrateAsync();
        await serviceProvider.GetRequiredService<ConfigurationDbContext>()
            .Database.MigrateAsync();
        await serviceProvider.GetRequiredService<PersistedGrantDbContext>()
            .Database.MigrateAsync();

        await SeedConfigurationAsync(
            serviceProvider.GetRequiredService<ConfigurationDbContext>());
        await SeedUsersAsync(
            serviceProvider.GetRequiredService<UserManager<ApplicationUser>>(),
            serviceProvider.GetRequiredService<RoleManager<IdentityRole>>());
    }

    private static async Task SeedConfigurationAsync(ConfigurationDbContext context)
    {
        if (!await context.Clients.AnyAsync())
        {
            context.Clients.AddRange(Config.Clients.Select(client => client.ToEntity()));
        }

        if (!await context.IdentityResources.AnyAsync())
        {
            context.IdentityResources.AddRange(
                Config.IdentityResources.Select(resource => resource.ToEntity()));
        }

        if (!await context.ApiScopes.AnyAsync())
        {
            context.ApiScopes.AddRange(Config.ApiScopes.Select(scope => scope.ToEntity()));
        }

        if (!await context.ApiResources.AnyAsync())
        {
            context.ApiResources.AddRange(
                Config.ApiResources.Select(resource => resource.ToEntity()));
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedUsersAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        await EnsureRoleAsync(roleManager, "user");
        await EnsureRoleAsync(roleManager, "admin");

        var address = JsonSerializer.Serialize(new
        {
            street_address = "One Hacker Way",
            locality = "Heidelberg",
            postal_code = "69118",
            country = "Germany"
        });

        await EnsureUserAsync(
            userManager,
            username: "alice",
            email: "AliceSmith@example.com",
            role: "user",
            claims:
            [
                new Claim(JwtClaimTypes.Name, "Alice Smith"),
                new Claim(JwtClaimTypes.GivenName, "Alice"),
                new Claim(JwtClaimTypes.FamilyName, "Smith"),
                new Claim(JwtClaimTypes.Email, "AliceSmith@example.com"),
                new Claim(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
                new Claim(JwtClaimTypes.WebSite, "http://alice.example.com"),
                new Claim(
                    JwtClaimTypes.Address,
                    address,
                    IdentityServerConstants.ClaimValueTypes.Json)
            ]);

        await EnsureUserAsync(
            userManager,
            username: "bob",
            email: "BobSmith@example.com",
            role: "admin",
            claims:
            [
                new Claim(JwtClaimTypes.Name, "Bob Smith"),
                new Claim(JwtClaimTypes.GivenName, "Bob"),
                new Claim(JwtClaimTypes.FamilyName, "Smith"),
                new Claim(JwtClaimTypes.Email, "BobSmith@example.com"),
                new Claim(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
                new Claim(JwtClaimTypes.WebSite, "http://bob.example.com"),
                new Claim(
                    JwtClaimTypes.Address,
                    address,
                    IdentityServerConstants.ClaimValueTypes.Json)
            ]);
    }

    private static async Task EnsureRoleAsync(
        RoleManager<IdentityRole> roleManager,
        string roleName)
    {
        if (await roleManager.RoleExistsAsync(roleName))
        {
            return;
        }

        var result = await roleManager.CreateAsync(new IdentityRole(roleName));
        ThrowIfFailed(result, $"creating role '{roleName}'");
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string username,
        string email,
        string role,
        IReadOnlyCollection<Claim> claims)
    {
        var user = await userManager.FindByNameAsync(username);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = username,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, SeedPassword);
            ThrowIfFailed(createResult, $"creating user '{username}'");
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var roleResult = await userManager.AddToRoleAsync(user, role);
            ThrowIfFailed(roleResult, $"adding user '{username}' to role '{role}'");
        }

        var existingClaims = await userManager.GetClaimsAsync(user);
        var missingClaims = claims
            .Where(claim => !existingClaims.Any(existing =>
                existing.Type == claim.Type && existing.Value == claim.Value))
            .ToArray();

        if (missingClaims.Length > 0)
        {
            var claimResult = await userManager.AddClaimsAsync(user, missingClaims);
            ThrowIfFailed(claimResult, $"adding claims to user '{username}'");
        }
    }

    private static void ThrowIfFailed(IdentityResult result, string operation)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join(", ", result.Errors.Select(error => error.Description));
        throw new InvalidOperationException($"An error occurred while {operation}: {errors}");
    }
}
