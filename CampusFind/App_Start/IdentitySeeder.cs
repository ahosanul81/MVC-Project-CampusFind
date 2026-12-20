using CampusFind.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Threading.Tasks;


namespace CampusFind.App_Start
{
    public static class IdentitySeeder
    {
        public const string AdminRole = "Admin";
        public const string UserRole = "User";

        public static async Task SeedAsync(ApplicationDbContext context)
        {
            var roleStore = new RoleStore<IdentityRole>(context);
            var roleManager = new RoleManager<IdentityRole>(roleStore);

            var userStore = new UserStore<ApplicationUser>(context);
            var userManager = new UserManager<ApplicationUser>(userStore);

            // 1. Ensure roles exist
            foreach (var roleName in new[] { AdminRole, UserRole })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!roleResult.Succeeded)
                    {
                        throw new Exception($"Failed creating role '{roleName}': {string.Join(", ", roleResult.Errors)}");
                    }
                }
            }

            // 2. Create Admin user
            await EnsureUserAsync(
                userManager,
                email: "admin@gmail.com",
                password: "123456Aa#", // Move to Web.config / AppSettings in real deployments
                role: AdminRole
            );

            // 3. Create standard User
            await EnsureUserAsync(
                userManager,
                email: "user@gmail.com",
                password: "123456Aa#",
                role: UserRole
            );
        }

        private static async Task EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                {
                    throw new Exception($"Failed creating user '{email}': {string.Join(", ", createResult.Errors)}");
                }
            }

            if (!await userManager.IsInRoleAsync(user.Id, role))
            {
                var roleResult = await userManager.AddToRoleAsync(user.Id, role);
                if (!roleResult.Succeeded)
                {
                    throw new Exception($"Failed assigning role '{role}' to '{email}': {string.Join(", ", roleResult.Errors)}");
                }
            }
        }
    }
}