using GPRSAdminPanel.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GPRSAdminPanel.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<FixedTransferMB> FixedTransferMB { get; set; } = null!;
    public DbSet<TransferRequest> TransferRequests { get; set; } = null!;
    public DbSet<TransferRequest2> TransferRequests2 { get; set; } = null!;
    public DbSet<TransferRequest3> TransferRequests3 { get; set; } = null!;
    public DbSet<MegaBytePackage> MegaBytePackages { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.FirstName).HasColumnName("FirstName");
            entity.Property(e => e.LastName).HasColumnName("LastName");
        });

        builder.Entity<FixedTransferMB>(entity =>
        {
            entity.ToTable("FixedTransferMB");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RetCode).HasColumnName("retCode");
            entity.Property(e => e.TraficName).HasColumnName("TraficName");
            entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
            entity.Property(e => e.TransferMsisdn).HasColumnName("TransferMsisdn");
        });

        builder.Entity<TransferRequest>(entity =>
        {
            entity.ToTable("Transfer_requests");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RetCode).HasColumnName("retCode");
            entity.Property(e => e.TraficName).HasColumnName("TraficName");
            entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
            entity.Property(e => e.TransferMsisdn).HasColumnName("TransferMsisdn");
        });

        builder.Entity<TransferRequest2>(entity =>
        {
            entity.ToTable("Transfer_requests2");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RetCode).HasColumnName("retCode");
            entity.Property(e => e.TraficName).HasColumnName("TraficName");
            entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
            entity.Property(e => e.TransferMsisdn).HasColumnName("TransferMsisdn");
        });

        builder.Entity<TransferRequest3>(entity =>
        {
            entity.ToTable("Transfer_requests3");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RetCode).HasColumnName("retCode");
            entity.Property(e => e.TraficName).HasColumnName("TraficName");
            entity.Property(e => e.By).HasColumnName("By");
            entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
            entity.Property(e => e.TransferMsisdn).HasColumnName("TransferMsisdn");
        });

        builder.Entity<MegaBytePackage>(entity =>
        {
            entity.ToTable("MegaBytePackages");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MegaBytes).HasColumnName("MegaBytes");
            entity.Property(e => e.AddedDate).HasColumnName("AddedDate");
        });
    }
}
