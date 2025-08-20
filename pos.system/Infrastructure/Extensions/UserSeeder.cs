using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Extensions
{
    public static class UserSeeder
    {
        public static async Task SeedDefaultUserAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // قراءة بيانات المستخدم الافتراضي من appsettings.json
            var defaultUser = configuration.GetSection("DefaultUser").Get<DefaultUserModel>();

            if (defaultUser == null)
            {
                throw new Exception("Default user configuration is missing in appsettings.json.");
            }

            // التأكد من أن الأدوار موجودة
            foreach (var role in defaultUser.Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // التحقق إذا كان المستخدم موجودًا بالفعل
            var user = await userManager.FindByEmailAsync(defaultUser.Email);
            if (user == null)
            {
                // إنشاء المستخدم الافتراضي
                user = new ApplicationUser
                {
                    UserName = defaultUser.Email,
                    Email = defaultUser.Email,
                    FirstName = defaultUser.FirstName,
                    LastName = defaultUser.LastName,
                    EmailConfirmed = true,
                    //Gender = defaultUser.Gender,
                };

                var result = await userManager.CreateAsync(user, defaultUser.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Failed to create default user: {errors}");
                }
            }

            // إضافة الأدوار إلى المستخدم
            foreach (var role in defaultUser.Roles)
            {
                if (!await userManager.IsInRoleAsync(user, role))
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }
    }

    // نموذج المستخدم الافتراضي
    public class DefaultUserModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        //public string Gender { get; set; }
        public List<string> Roles { get; set; }
    }

}
