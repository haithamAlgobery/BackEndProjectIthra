using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class MyAppDBContextFactory : IDesignTimeDbContextFactory<MyAppDBContext>
    {
        public MyAppDBContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MyAppDBContext>();

            // ضع هنا سلسلة الاتصال التي تستخدمها وقت التطوير
            optionsBuilder.UseSqlServer("Server=DESKTOP-GLGDKQP\\SQL2019;Database=TestProject_2025_9_17_DataIthra;Trusted_Connection=True;TrustServerCertificate=True;");

            return new MyAppDBContext(optionsBuilder.Options);
        }
    }
}
