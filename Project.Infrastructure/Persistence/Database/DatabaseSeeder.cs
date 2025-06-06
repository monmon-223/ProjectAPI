using Microsoft.EntityFrameworkCore;
using Project.Infrastructure.Persistence.Database;

namespace Project.Infratructure.Persistence.Database
{
    public class DatabaseSeeder
    {
        private readonly DatabaseContext _context;

        public DatabaseSeeder(DatabaseContext context)
        {
            _context = context;
        }

        public void Seed()
        {
            _context.Database.Migrate();
        }
    }
}
