using System.Runtime.Intrinsics.X86;
using Dashboard.Domain.Entities.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dashboard.Infrastructure.EntityConfiguration;

public class QuantityBillConfiguration : IEntityTypeConfiguration<QuantityBill>
{
    public void Configure(EntityTypeBuilder<QuantityBill> builder)
    {
        builder.HasOne(x => x.Agreement)
            .WithMany(a => a.QuantityBills)
            .HasForeignKey(x => x.AgreementId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Unit)
            .WithMany()
            .HasForeignKey(x => x.UnitId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Material)
            .WithMany()
            .HasForeignKey(x => x.MaterialId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}