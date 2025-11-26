using Infrastructure.Roles;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;

namespace WebApiProject.Extenstion
{
    public class Startup
    {

        public static async Task SeedData(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ModelUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string adminEmail = "haitham1@gmail.com";
            string adminPassword = "P@ssword123";

            // تأكد أن الدور موجود
            if (!await roleManager.RoleExistsAsync(RoleName.Admin))
                await roleManager.CreateAsync(new IdentityRole(RoleName.Admin));

            // تأكد أن المستخدم غير موجود مسبقاً
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ModelUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    MyIsActive = true,
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, RoleName.Admin);
                }
            }
        }

    }
}
