using Microsoft.EntityFrameworkCore;
using Project.Domain.Common;
using Project.Domain.Entities;

namespace Project.Infratructure.Persistence.Configurations
{
    public static class EnumConfiguration
    {
        public static void ConfigureEnums(this ModelBuilder modelBuilder)
        {
                    modelBuilder.Entity<ProjectTask>()
                .Property(u => u.Status)
                .HasConversion<string>();
        }
    }
}