using Dashboard.Domain.Entities.Entity;
using Dashboard.Domain.Entities.LookUp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dashboard.Infrastructure.EntityConfiguration;

public class ContractorDutyConfiguration : IEntityTypeConfiguration<ContractorDuty>
{
    //public int DutyTypeId { set; get; }
    //public DutyType? DutyType { set; get; }

    //public int DutyResponsibilityId { set; get; }
    //public virtual DutyResponsibility? DutyResponsibility { set; get; }

    //public int MainContractId { get; set; }
    //public virtual MainContract? MainContract { get; set; }
    public void Configure(EntityTypeBuilder<ContractorDuty> builder)
    {
        builder.HasOne(x => x.DutyType).WithMany(x => x.ContractsDuties).HasForeignKey(x => x.DutyTypeId);
        builder.HasOne(x => x.DutyResponsibility).WithMany(x => x.ContractsResponsibilities)
            .HasForeignKey(x => x.DutyResponsibilityId);
        builder.HasOne(x => x.MainContract).WithMany(x => x.ContractorDuty).HasForeignKey(x => x.MainContractId);
    }
}