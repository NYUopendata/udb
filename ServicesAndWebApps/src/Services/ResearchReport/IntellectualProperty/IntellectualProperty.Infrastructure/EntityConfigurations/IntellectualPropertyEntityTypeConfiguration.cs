using System.Security.Cryptography.X509Certificates;
using System.Numerics;
using IntellectualProperty.Domain.AggregatesModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace IntellectualProperty.Infrastructure.EntityConfigurations
{
    public class IntellectualPropertyEntityTypeConfiguration : IEntityTypeConfiguration<IntellectualPropertyOperation>
    {
        public void Configure(EntityTypeBuilder<IntellectualPropertyOperation> builder)
        {
            builder.ToTable("SIRD_INTELLECTUAL_PROPERTY_STATISTICS", IntellectualPropertyContext.DefaultSchema);
            builder.HasKey(x=>x.Id);

            builder.Property(x=>x.Id).ValueGeneratedOnAdd().IsRequired();

            builder.Property<string>(x=>x.IntellectualKey)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("INTELLECTUAL_KEY")
            .HasMaxLength(12)
            .IsRequired();

            builder.Property<int>(x=>x.IntellectualSerialKey)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("INTELLECTUAL_SERIAL_KEY")
            .IsRequired();

            builder.Property<string>(x => x.DataSource)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("DATA_SOURCE")
            .HasMaxLength(12)
            .IsRequired();

            builder.Property<int>(x => x.Year)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("YEAR")
            .IsRequired();

            builder.Ignore(x => x.UniversityId);

            builder.Property<string>(x => x.UniversityKey)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("UNIVERSITY_KEY")
            .HasMaxLength(12)
            .IsRequired();

            builder.Ignore(x => x.UniversityName);
            builder.Ignore(x => x.Kind);
            builder.Property<string>("_kindId")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("KIND")
            .HasMaxLength(50)
            .IsRequired();

            builder.Ignore(x => x.OrganizeList);
            builder.OwnsMany(typeof(Organize), "organizes", o => {
                o.Property("Id").HasColumnName("ORGANIZE").HasMaxLength(12);
                o.Property<decimal>("Dollar").HasColumnName("DOLLAR").HasColumnType($"decimal(20,2)");
                o.Property("Comment").HasColumnName("COMMENT").HasMaxLength(400);
            });     

            builder.Property<string>(x => x.HaveData)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("HAVE_DATA")
            .HasMaxLength(1)
            .IsRequired();

            builder.Property<string>(x => x.Active)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("ACTIVE")
            .HasMaxLength(1)
            .IsRequired();

            builder.Property<string>(x => x.TrxDate)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("TRX_DATE")
            .ValueGeneratedOnAdd()
            .HasDefaultValueSql("convert(varchar, getdate(), 111)+' '+ convert(varchar, getdate(), 114)")
            .HasMaxLength(19)
            .IsRequired();

            builder.Property<string>(x => x.TrxUserKey)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("TRX_USER_KEY")
            .HasMaxLength(12)
            .IsRequired();

            builder.Property<int>(x => x.TrxUserSerialKey)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("TRX_USER_SERIAL_KEY")
            .IsRequired();
        }
    }
}