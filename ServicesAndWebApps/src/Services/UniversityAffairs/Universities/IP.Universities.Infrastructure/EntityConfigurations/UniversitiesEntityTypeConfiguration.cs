using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using IP.Universities.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IP.Universities.Infrastructure.EntityConfigurations
{
    public class UniversitiesEntityTypeConfiguration : IEntityTypeConfiguration<University>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<University> builder)
        {
            builder.ToTable("Universities", UniversityContext.DefaultSchema);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd().IsRequired();

            builder.Property<string>(x => x.UniversityKey)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasColumnName("UniversityKey")
            .HasMaxLength(12)
            .IsRequired();

            builder.Property<int>("_categoryId")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("CategoryId")
            .IsRequired();

            builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey("_categoryId");

            builder.Property<int>("_educationSystemId")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("EducationSystemId")
            .IsRequired();
            
            builder.HasOne(x => x.EducationSystem)
            .WithMany()
            .HasForeignKey("_educationSystemId");

            builder.Property<string>(x => x.ParentId)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasMaxLength(12)
            .IsRequired();

            builder.Property(x => x.ExternalId)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasMaxLength(12)
            .IsRequired();

            builder.Property(x=>x.StatId)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasMaxLength(4)
            .IsRequired();

            builder.Property(x => x.ChtName)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasMaxLength(250)
            .IsRequired();

            builder.Property(x => x.EngName)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasMaxLength(250)
            .IsRequired();

            builder.Ignore(x => x.State);

            builder.Property<int>("_StateId")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("StateId")
            .IsRequired();

            // builder.HasOne(x => x.State)
            // .WithOne()
            // .HasForeignKey("UniversityStateId");

            // builder.Ignore(b => b.Information);
            builder.HasOne(x => x.Information)
            .WithOne()
            .HasForeignKey<University>("StatId")
            .OnDelete(DeleteBehavior.Cascade);

            var navigationInformation = builder.Metadata.FindNavigation(nameof(University.Information));
            navigationInformation.SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(x => x.Locations)
            .WithOne()
            .HasPrincipalKey(x => x.StatId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

            var navigationLocations = builder.Metadata.FindNavigation(nameof(University.Locations));
            navigationLocations.SetPropertyAccessMode(PropertyAccessMode.Field);

            // builder.HasData(UniversityContextSeed.LoadUniversitiesFormStream());
        }
    }
}