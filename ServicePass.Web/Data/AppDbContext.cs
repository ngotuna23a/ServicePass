using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServicePass.Web.Models;

namespace ServicePass.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityUserContext<IdentityUser>(options)
{
    public DbSet<ServicePeriod> ServicePeriods => Set<ServicePeriod>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        var periods = builder.Entity<ServicePeriod>();
        periods.HasOne<IdentityUser>().WithMany().HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
        periods.HasIndex(p => new { p.OwnerId, p.EndDate });
        periods.ToTable("ServicePeriods", table =>
        {
            table.HasCheckConstraint("CK_Period_Dates", "[StartDate] <= [EndDate]");
            table.HasCheckConstraint("CK_Period_Fee", "[TotalFee] > 0");
            table.HasCheckConstraint("CK_Period_NextAmount",
                "[NextPaymentAmount] IS NULL OR ([NextDueDate] IS NOT NULL AND [NextPaymentAmount] > 0 AND [NextPaymentAmount] <= [TotalFee])");
        });
    }
}
