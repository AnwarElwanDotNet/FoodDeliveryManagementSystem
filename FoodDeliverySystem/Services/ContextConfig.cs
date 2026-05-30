using DAL.DBContext;
using DAL.UserModels;
using Microsoft.AspNetCore.Identity;

namespace FoodDeliverySystem.Services
{
    public class ContextConfig
    {
        private static readonly string seedAdminEmail = "admin@gmail.com";
        private static readonly string defaultPassword = "Admin123456";

        public static async Task SeedDataAsync(
            FoodContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            await SeedRolesAsync(roleManager);
            await SeedUsersAsync(userManager);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles =
            {
                "Admin",
                "User",
                "Reviewer",
                "Operation",
                "Operation Manager"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>
                    {
                        Name = role
                    });
                }
            }
        }

        private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager)
        {
            await CreateUserIfNotExists(userManager, seedAdminEmail, "admin", "admin", "65656566", "Admin");
            await CreateUserIfNotExists(userManager, "reviewer@gmail.com", "reviewer", "reviewer", "123456", "Reviewer");
            await CreateUserIfNotExists(userManager, "operation@gmail.com", "operation", "operation", "123456", "Operation");
            await CreateUserIfNotExists(userManager, "operationman@gmail.com", "operation manager", "operation manager", "123456", "Operation Manager");
        }

        private static async Task CreateUserIfNotExists(
            UserManager<ApplicationUser> userManager,
            string email,
            string firstName,
            string lastName,
            string phone,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user != null)
                return;

            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
                Phone = phone
            };

            var createResult = await userManager.CreateAsync(user, defaultPassword);

            if (!createResult.Succeeded)
            {
                throw new Exception(
                    $"Failed to create user {email}: " +
                    string.Join(", ", createResult.Errors.Select(e => e.Description))
                );
            }

            var roleResult = await userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                throw new Exception(
                    $"Failed to assign role {role} to {email}: " +
                    string.Join(", ", roleResult.Errors.Select(e => e.Description))
                );
            }
        }
    }
}