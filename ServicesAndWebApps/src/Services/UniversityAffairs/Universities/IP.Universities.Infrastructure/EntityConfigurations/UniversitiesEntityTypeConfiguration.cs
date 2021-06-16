using System.Numerics;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using IP.Universities.Domain.AggregateModels;
using Microsoft.EntityFrameworkCore;

namespace IP.Universities.Infrastructure.EntityConfigurations
{
    public class UniversitiesEntityTypeConfiguration : IEntityTypeConfiguration<University>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<University> builder)
        {
            builder.ToTable("Universities", UniversityContext.DefaultSchema);
            builder.HasKey("Id","_universityKey");
            builder.Property(x => x.Id).ValueGeneratedOnAdd().IsRequired();

            builder.Property<string>("_universityKey")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("UniversityKey")
            .HasMaxLength(12)
            .IsRequired();

            builder.Ignore(x => x.Category);
            builder
                .Property<string>("_category")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasColumnName("Category")
                .HasMaxLength(10)
                .IsRequired();

            builder.Ignore(x => x.EducationSystem);
            builder
                .Property<string>("_educationSystem")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasColumnName("EducationSystem")
                .HasMaxLength(10)
                .IsRequired();

            builder.Property<string>(x => x.ParentId)
            .HasMaxLength(12);

            builder.Property(x => x.ExternalId)
            .HasMaxLength(12);

            builder.OwnsOne(x => x.StatId, id =>
            {
                id.Property(x=>x.Value)
                .HasColumnName("StatId")
                .HasMaxLength(4)
                .IsRequired();
            });

            builder.OwnsOne(x => x.ChtName, cht =>
             {
                cht.Property(x=>x.Value)
                .HasColumnName("ChtName")
                .HasMaxLength(250)
                .IsRequired();
             });

            builder.OwnsOne(x => x.EngName, eng =>
            {
                eng.Property(x=>x.Value)
                .HasColumnName("EngName")
                .HasMaxLength(250)
                .IsRequired();
            });

            builder.Ignore(x => x.State);
            builder
                .Property<string>("_state")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasColumnName("State")
                .HasMaxLength(30)
                .IsRequired();
            // builder.OwnsOne(x => x.State,state=>{

            //     state.Property(x => x.Name)
            //     .HasColumnName("State")
            //     .HasMaxLength(30)
            //     .IsRequired();
            // });

            // builder.HasOne(x => x.Information)
            // .WithOne()
            // .HasForeignKey<University>("StatId")
            // .OnDelete(DeleteBehavior.Cascade);

            // var navigationInformation = builder.Metadata.FindNavigation(nameof(University.Information));
            // navigationInformation.SetPropertyAccessMode(PropertyAccessMode.Field);

            // builder.HasMany(x => x.Locations)
            // .WithOne()
            // .IsRequired()
            // .OnDelete(DeleteBehavior.Cascade);

            // var navigationLocations = builder.Metadata.FindNavigation(nameof(University.Locations));
            // navigationLocations.SetPropertyAccessMode(PropertyAccessMode.Field);

        }
    }
}