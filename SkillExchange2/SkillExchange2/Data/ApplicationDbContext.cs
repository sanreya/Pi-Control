using Microsoft.EntityFrameworkCore;
using SkillExchange2.Models;

namespace SkillExchange2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Skills> Skills { get; set; }
        public DbSet<UserSkills> UserSkills { get; set; }
        public DbSet<RequiredSkills> RequiredSkills { get; set; }

        // Add any additional DbSets for other entities here

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RequiredSkills>()
            .HasKey(rs => new { rs.UserId, rs.SkillId });

            modelBuilder.Entity<UserSkills>()
            .HasKey(rs => new { rs.UserId, rs.SkillId });
            base.OnModelCreating(modelBuilder);
        }
    }
}
