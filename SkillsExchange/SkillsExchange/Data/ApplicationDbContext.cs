using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillsExchange.Models;

namespace SkillsExchange.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<SkillRequest> SkillRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Skill>()
                .HasKey(s => s.Id);

            modelBuilder.Entity<SkillRequest>()
                .HasKey(sr => sr.RequestId);

            modelBuilder.Entity<SkillRequest>()
                .HasOne(sr => sr.User)
                .WithMany(u => u.SkillRequests)
                .HasForeignKey(sr => sr.UserId);

            modelBuilder.Entity<SkillRequest>()
                .HasOne(sr => sr.Skill)
                .WithMany(s => s.SkillRequests)
                .HasForeignKey(sr => sr.SkillId);
        }
    }
}
