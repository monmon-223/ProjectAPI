using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Project.Infrastructure.Persistence.Database;

namespace Project.Infratructure.Persistence.Database
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
    {
        public DatabaseContext CreateDbContext(string[] args)
        {
            // Lấy đường dẫn thư mục chạy hiện tại (thường là thư mục chứa project)
            var basePath = Directory.GetCurrentDirectory();

            // Tạo builder để đọc file appsettings.json
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json")
                .Build();

            // Lấy connection string theo key trong appsettings.json
            string connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Host=103.252.95.124;Port=;Database=pororo;Username=intern-project-dev;Password=matkhaumanhnhatthegi@i@123";

            var optionsBuilder = new DbContextOptionsBuilder<DatabaseContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new DatabaseContext(optionsBuilder.Options);
        }
    }
}
