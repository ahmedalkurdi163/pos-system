using Domain.Models;
using Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Extensions
{
    public class DataSeeder
    {
        public static async Task SeedDefaultBranchesAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // التأكد من أن قاعدة البيانات مهيأة
                await context.Database.MigrateAsync();

                // إضافة بيانات افتراضية إذا لم تكن موجودة
                if (!context.Branches.Any())
                {
                    var hotels = new List<Branch>
                {
                    new Branch
                    {
                        //Id = 1,
                        Name = "Defualt Branch",                    
                        Phone = "+1234567890",
                        Address = "123 Main Street, City, Country",
                        IsDeleted = false,
                        //HotelImage ="https://localhost:7295/uploads/hotel1.jpg"
                        ManagerName = "Ahmed",
                        BranchImage = "1.jpg"
                    },
                };

                    await context.Branches.AddRangeAsync(hotels);
                    await context.SaveChangesAsync();
                }
            }
        }

    }
}
