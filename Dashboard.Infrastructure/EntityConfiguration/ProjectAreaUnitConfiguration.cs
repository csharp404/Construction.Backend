using System.Runtime.Intrinsics.X86;
using Dashboard.Domain.Entities.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dashboard.Infrastructure.EntityConfiguration;

public class ProjectAreaUnitConfiguration : IEntityTypeConfiguration<ProjectAreaUnit>
{
    public void Configure(EntityTypeBuilder<ProjectAreaUnit> builder)
    {
        builder.HasOne(x => x.Agreement)
            .WithMany(a => a.ProjectAreaUnits)
            .HasForeignKey(x => x.AgreementId)
            .OnDelete(DeleteBehavior.NoAction);
        
        builder.HasOne(x => x.Unit)
            .WithMany()
            .HasForeignKey(x => x.UnitId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}