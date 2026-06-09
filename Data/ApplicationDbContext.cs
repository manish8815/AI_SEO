using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PulseGEO.Models;

namespace PulseGEO.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<BrandProfile> BrandProfiles => Set<BrandProfile>();
    public DbSet<GeoAuditReport> GeoAuditReports => Set<GeoAuditReport>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<BrandProfile>(entity =>
        {
            entity.HasIndex(b => b.UserId);
            entity.Property(b => b.BrandName).HasMaxLength(200);
            entity.Property(b => b.TargetIndustry).HasMaxLength(200);
            entity.Property(b => b.WebsiteUrl).HasMaxLength(500);
            entity.Property(b => b.TargetKeywords).HasMaxLength(2000);

            entity.HasOne(b => b.User)
                .WithMany(u => u.BrandProfiles)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<GeoAuditReport>(entity =>
        {
            entity.Property(r => r.ModelBreakdownJson).HasColumnType("nvarchar(max)");
            entity.Property(r => r.SimulatedAiResponseSnippet).HasColumnType("nvarchar(max)");
            entity.Property(r => r.ActionableChecklistJson).HasColumnType("nvarchar(max)");

            entity.HasOne(r => r.BrandProfile)
                .WithMany(b => b.AuditReports)
                .HasForeignKey(r => r.BrandProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FullName).HasMaxLength(200);
            entity.Property(u => u.OrganizationName).HasMaxLength(200);
            entity.Property(u => u.MobileNumber).HasMaxLength(20);
            entity.Property(u => u.ActiveSubscriptionTier).HasMaxLength(50);
        });
    }
}
