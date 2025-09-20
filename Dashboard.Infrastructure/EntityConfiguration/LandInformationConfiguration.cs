using Dashboard.Domain.Entities.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dashboard.Infrastructure.EntityConfiguration;

public class LandInformationConfiguration : IEntityTypeConfiguration<LandInformation>
{
    public void Configure(EntityTypeBuilder<LandInformation> builder)
    {
    }
}