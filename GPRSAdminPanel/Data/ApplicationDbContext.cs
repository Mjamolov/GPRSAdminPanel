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

        ConfigureTransferEntity<FixedTransferMB>(builder, "FixedTransferMB");
        ConfigureTransferEntity<TransferRequest>(builder, "Transfer_requests");
        ConfigureTransferEntity<TransferRequest2>(builder, "Transfer_requests2");
        ConfigureTransferEntity3(builder);

        builder.Entity<MegaBytePackage>(entity =>
        {
            entity.ToTable("MegaBytePackages");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.MegaBytes).HasColumnName("MegaBytes").IsRequired();
            entity.Property(e => e.AddedDate).HasColumnName("AddedDate");
        });
    }

    private static void ConfigureTransferEntity<T>(ModelBuilder builder, string tableName)
        where T : class, ITransferRecord
    {
        builder.Entity<T>(entity =>
        {
            entity.ToTable(tableName);
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Msisdn).HasColumnName("msisdn").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Amount).HasColumnName("amount").HasMaxLength(50).IsRequired();
            entity.Property(e => e.TraficName).HasColumnName("TraficName").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Comment).HasColumnName("Comment").HasMaxLength(150);
            entity.Property(e => e.RetCode).HasColumnName("retCode").HasMaxLength(50);
            entity.Property(e => e.Status).HasColumnName("Status").HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
            entity.Property(e => e.TransferMsisdn).HasColumnName("TransferMsisdn").HasMaxLength(50);
        });
    }

    private static void ConfigureTransferEntity3(ModelBuilder builder)
    {
        builder.Entity<TransferRequest3>(entity =>
        {
            entity.ToTable("Transfer_requests3");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Msisdn).HasColumnName("msisdn").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Amount).HasColumnName("amount").HasMaxLength(50).IsRequired();
            entity.Property(e => e.TraficName).HasColumnName("TraficName").HasMaxLength(50).IsRequired();
            entity.Property(e => e.By).HasColumnName("By").HasMaxLength(50);
            entity.Property(e => e.Comment).HasColumnName("Comment").HasMaxLength(150);
            entity.Property(e => e.RetCode).HasColumnName("retCode").HasMaxLength(50);
            entity.Property(e => e.Status).HasColumnName("Status").HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
            entity.Property(e => e.TransferMsisdn).HasColumnName("TransferMsisdn").HasMaxLength(50);
        });
    }
}
