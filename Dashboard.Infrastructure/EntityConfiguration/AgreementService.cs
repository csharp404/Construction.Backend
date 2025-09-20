using Dashboard.Domain.Entities.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dashboard.Infrastructure.EntityConfiguration;

public class AgreementServiceConfiguration : IEntityTypeConfiguration<AgreementService>
{
    public void Configure(EntityTypeBuilder<AgreementService> builder)
    {
        builder.HasKey(x => new { x.AgreementId, x.ServiceId });

        builder
            .HasOne(x => x.Agreement)
            .WithMany(a => a.Services)
            .HasForeignKey(x => x.AgreementId);

        builder
            .HasOne(x => x.Service)
            .WithMany(s => s.Agreements)
            .HasForeignKey(x => x.ServiceId);
    }
}