using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace VoteMaster
{
    public class VotingContextFactory : IDesignTimeDbContextFactory<VotingContext>
    {
        public VotingContext CreateDbContext(string[] args)
        {
            // نقرأ إعدادات المشروع من appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            // نعمل DbContextOptions ونربطه بالـ connection string
            var options = new DbContextOptionsBuilder<VotingContext>()
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                .Options;

            // نرجع نسخة من الـ VotingContext
            return new VotingContext(options);
        }
    }
}
