using Dashboard.Domain.Entities.Entity;
using Dashboard.Domain.Entities.LookUp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dashboard.Infrastructure.EntityConfiguration;

public class MainContractConfiguration : IEntityTypeConfiguration<MainContract>
{

    public void Configure(EntityTypeBuilder<MainContract> builder)
    {
        builder.HasOne(x => x.Type).WithMany(x => x.Contracts).HasForeignKey(x => x.TypeId);
        builder.HasOne(x => x.Constructor).WithMany(x => x.Contracts).HasForeignKey(x => x.ConstructorId);
        builder.HasMany(x => x.ContractorDuty).WithOne(x => x.MainContract).HasForeignKey(x => x.MainContractId);
    }
}