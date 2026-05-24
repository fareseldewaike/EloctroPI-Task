using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Entities.Identity;

namespace TaskFlow.Infrastructure.Seeder
{
    public class IdentitySeeder
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public IdentitySeeder(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task SeedAsync()
        {
            await SeedRoles();
            await SeedAdmin();
        }

        private async Task SeedRoles()
        {
            if (!await _roleManager.RoleExistsAsync(AppRoles.Admin))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(AppRoles.Admin));

            if (!await _roleManager.RoleExistsAsync(AppRoles.User))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(AppRoles.User));
        }

        private async Task SeedAdmin()
        {
            var adminEmail = "admin@taskflow.com";

            var admin = await _userManager.FindByEmailAsync(adminEmail);

            if (admin != null)
                return;

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = "admin",
                Email = adminEmail,
                FullName = "System Admin",
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, "Admin@123");

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, AppRoles.Admin);
            }
        }
    }
}
