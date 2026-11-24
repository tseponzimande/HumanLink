namespace HumanLink.Infrastructure.Data.Seeding
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

            await SeedRolesAsync(roleManager, logger);
            await SeedAdminAsync(userManager, configuration, logger);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager, ILogger logger)
        {
            string[] roles = [Roles.User, Roles.Moderator, Roles.Admin];

            foreach (var role in roles)
            {
                if (await roleManager.RoleExistsAsync(role))
                    continue;

                var result = await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                if (result.Succeeded)
                    logger.LogInformation("Role {Role} created", role);
                else
                    logger.LogError("Could not create role {Role}: {Errors}", role,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        private static async Task SeedAdminAsync(UserManager<User> userManager, IConfiguration configuration, ILogger logger)
        {
            var email = configuration["SeedAdmin:Email"];
            var password = configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogInformation("SeedAdmin settings not found, skipping admin seed");
                return;
            }

            if (await userManager.FindByEmailAsync(email) != null)
                return;

            var admin = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Admin"
            };

            var result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
            {
                logger.LogError("Could not create admin: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }

            await userManager.AddToRoleAsync(admin, Roles.Admin);
            logger.LogInformation("Admin user {Email} created", email);
        }
    }
}
