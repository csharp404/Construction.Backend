using Dashboard.Domain.Entities.LookUp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dashboard.Infrastructure.EntityConfiguration;

public class CityLookupConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.HasOne(x => x.Country).WithMany(x => x.City).HasForeignKey(x => x.CountryId).OnDelete(DeleteBehavior.NoAction);;
    }
}