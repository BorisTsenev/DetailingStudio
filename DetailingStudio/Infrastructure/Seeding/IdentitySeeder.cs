using DetailingStudio.Common;
using DetailingStudio.GCommon;
using Microsoft.AspNetCore.Identity;

namespace DetailingStudio.Infrastructure.Seeding
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider)
        {
            using IServiceScope scope = serviceProvider.CreateScope();


            RoleManager<IdentityRole> roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();



            UserManager<IdentityUser> userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();


            IConfiguration configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            await SeedRoleAsync(
                roleManager,
                RoleConstants.Administrator);

            await SeedRoleAsync(
                roleManager,
                RoleConstants.Employee);

            await SeedRoleAsync(
                roleManager,
                RoleConstants.User);

            await SeedUserAsync(
                userManager,
                configuration["SeedUsers:Admin:Email"],
                configuration["SeedUsers:Admin:Password"],
                RoleConstants.Administrator);

            await SeedUserAsync(
                userManager,
                configuration["SeedUsers:Employee:Email"],
                configuration["SeedUsers:Employee:Password"],
                RoleConstants.Employee);
        }

        private static async Task SeedRoleAsync(
            RoleManager<IdentityRole> roleManager,
            string roleName)
        {
            bool roleExists =
                await roleManager.RoleExistsAsync(roleName);

            if (!roleExists)
            {
                IdentityRole role = new IdentityRole(roleName);

                IdentityResult result =
                    await roleManager.CreateAsync(role);

                EnsureSuccess(result);
            }
        }

        private static async Task SeedUserAsync(
            UserManager<IdentityUser> userManager,
            string? email,
            string? password,
            string roleName)
        {
            if (string.IsNullOrWhiteSpace(email) &&
                string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    $"Missing seed configuration for {roleName}.");
            }

            IdentityUser? user =
                await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                IdentityResult createResult = await userManager
                    .CreateAsync(user, password);

                EnsureSuccess(createResult);

                IdentityResult roleResult = await userManager
                    .AddToRoleAsync(user, roleName);

                EnsureSuccess(roleResult);
            }
            else if (!await userManager.IsInRoleAsync(user, roleName))
            {
                throw new InvalidOperationException(
                    $"Existing user does not have the expected role: {roleName}.");
            }

            bool hasUserRole = await userManager
                .IsInRoleAsync(user, RoleConstants.User);

            if (!hasUserRole)
            {
                IdentityResult userRoleResult = await userManager
                    .AddToRoleAsync(user, RoleConstants.User);

                EnsureSuccess(userRoleResult);
            }
        }

        private static void EnsureSuccess(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                string errors = string.Join(
                    "; ",
                    result.Errors.Select(e => e.Description));

                throw new InvalidOperationException(errors);
            }
        }
    }
}