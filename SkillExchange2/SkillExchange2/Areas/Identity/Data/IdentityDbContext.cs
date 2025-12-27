using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillExchange2.Areas.Identity.Data;

namespace SkillExchange2.Data;

public class IdentityDbContext : IdentityDbContext<SkillExchange2User>
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
        builder.ApplyConfiguration(new ApplicationUserEntityConfiguration());
    }
}

public class ApplicationUserEntityConfiguration : IEntityTypeConfiguration<SkillExchange2User>
{
    public void Configure(EntityTypeBuilder<SkillExchange2User> builder)
    {
        builder.Property(x => x.UserName).HasMaxLength(100);  
        builder.Property(x => x.Email).HasMaxLength(100);   
    }
}