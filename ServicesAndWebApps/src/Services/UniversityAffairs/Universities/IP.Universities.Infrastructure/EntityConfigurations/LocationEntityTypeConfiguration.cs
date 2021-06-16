using System.Collections.Immutable;
using IP.Universities.Domain.AggregateModels;
using IP.Universities.Domain.AggregateModels.UlistAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IP.Universities.Infrastructure.EntityConfigurations
{
    public class LocationEntityTypeConfiguration : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {
            builder.ToTable("Locations", UniversityContext.DefaultSchema);
            
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd().IsRequired();

            // builder.Ignore(x => x.StatId);
            builder.Property(x => x.StatId)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasMaxLength(4)
            .IsRequired();

            builder.Property(x => x.LocationType)
            .HasMaxLength(1)
            .IsRequired();

            builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

            builder.Property(x => x.CityName)
            .HasMaxLength(8)
            .IsRequired();

            builder.Property(x => x.ZipCode)
            .HasMaxLength(8)
            .IsRequired();

            builder.Property(x => x.Distinct)
            .HasMaxLength(20)
            .IsRequired();

            builder.Property(x => x.DetailAddress)
            .HasMaxLength(400)
            .IsRequired();

        }
    }
}