using Microsoft.EntityFrameworkCore;
using Project.Domain.Entities;
using Project.Infratructure.Persistence.Configurations;

namespace Project.Infrastructure.Persistence.Database
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        public DbSet<ProjectInfo> ProjectInfos { get; set; }
        public DbSet<ProjectTask> ProjectTasks { get; set; }
        public DbSet<UserProject> UserProjects { get; set; }
        public DbSet<DepartmentProject> DepartmentProjects { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ConfigureEnums();
            modelBuilder.Entity<DepartmentProject>().HasKey(dp => new { dp.DepartmentId, dp.ProjectId });
            modelBuilder.Entity<UserProject>().HasKey(up => new { up.UserId, up.ProjectId });
        }
    }
}