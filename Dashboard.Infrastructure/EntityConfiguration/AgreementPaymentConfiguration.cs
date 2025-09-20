using Dashboard.Domain.Entities.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dashboard.Infrastructure.EntityConfiguration;

public class AgreementPaymentConfiguration : IEntityTypeConfiguration<AgreementPayment>
{
    public void Configure(EntityTypeBuilder<AgreementPayment> builder)
    {
        builder.HasOne(x => x.MonthlyPayment)
            .WithOne(x => x.AgreementPayment)
            .HasForeignKey<AgreementPayment>(x => x.MonthlyPaymentId);

        builder.HasOne(x => x.PaymentMethod)
            .WithMany()
            .HasForeignKey(x => x.PaymentMethodId);

        builder.HasOne(x => x.ContractModel)
            .WithMany()
            .HasForeignKey(x => x.ContractModelId);

        builder.HasOne(x => x.ContractType)
            .WithMany()
            .HasForeignKey(x => x.ContractTypeId);
    }
}