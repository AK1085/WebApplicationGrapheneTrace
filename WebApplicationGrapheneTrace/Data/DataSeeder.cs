using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace WebApplicationGrapheneTrace.Data
{
    public static class DataSeeder
    {
        public static async Task SeedUsers(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // Create roles
            await EnsureRole(roleManager, "Admin");
            await EnsureRole(roleManager, "Patient");

            // Create admin
            await CreateUser(userManager, "admin@example.com", password: "Admin321!", "Admin");

            // Create patients
            await CreateUser(userManager, "john@example.com", "John123!", "Patient");
            await CreateUser(userManager, "david@example.com", "David123!", "Patient");
            await CreateUser(userManager, "shone@example.com", "Shone123!", "Patient");
            await CreateUser(userManager, "dray@example.com", "Dray123!", "Patient");
            await CreateUser(userManager, "dan@example.com", "Dan123!", "Patient");
        }

        private static async Task EnsureRole(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new IdentityRole(roleName));
        }

        private static async Task CreateUser(UserManager<IdentityUser> userManager,
                                             string email,
                                             string password,
                                             string role)
        {
            if (await userManager.FindByEmailAsync(email) == null)
            {
                var user = new IdentityUser
                {
                    UserName = email,
                    Email = email
                };

                await userManager.CreateAsync(user, password);
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
