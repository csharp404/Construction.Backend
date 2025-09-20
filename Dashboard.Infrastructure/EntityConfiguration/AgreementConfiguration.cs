using Dashboard.Domain.Entities.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dashboard.Infrastructure.EntityConfiguration;

public class AgreementConfiguration : IEntityTypeConfiguration<Agreement>
{
    public void Configure(EntityTypeBuilder<Agreement> builder)
    {
        builder.HasOne(x => x.Client)
            .WithMany(x => x.Agreement)
            .HasForeignKey(x => x.ClientId);

        builder.HasOne(x => x.LandInformation)
            .WithOne(x => x.Agreement)
            .HasForeignKey<LandInformation>(x => x.AgreementId);

        builder.HasOne(x => x.AgreementPayment).WithOne(x => x.Agreement)
            .HasForeignKey<AgreementPayment>(x => x.AgreementId);

        builder.HasMany(x => x.MainContracts).WithOne(x => x.Agreement).HasForeignKey(x => x.AgreementId);

        builder.HasMany(x => x.Attachments).WithOne(x => x.Agreement).HasForeignKey(x => x.AgreementId);
    }
}