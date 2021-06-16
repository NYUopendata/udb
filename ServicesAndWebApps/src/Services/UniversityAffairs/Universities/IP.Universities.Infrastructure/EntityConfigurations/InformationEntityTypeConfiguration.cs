using IP.Universities.Domain.AggregateModels;
using Microsoft.EntityFrameworkCore;

namespace IP.Universities.Infrastructure.EntityConfigurations
{
    public class InformationEntityTypeConfiguration : IEntityTypeConfiguration<Information>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Information> builder)
        {
            builder.ToTable("Information", UniversityContext.DefaultSchema);
            builder.HasKey(o => o.StatId);
            // builder.Property(x => x.StatId).ValueGeneratedOnAdd().IsRequired();
            
            // builder.Ignore(x => x.StatId);
            builder.Property<string>(x => x.StatId)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasMaxLength(4)
            .IsRequired();

            builder.Property<string>(x => x.Comment)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasColumnName("Comment")
            .HasMaxLength(800)
            .IsRequired();
            
            builder.Property<string>(x => x.Url)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasColumnName("Url")
            .HasMaxLength(300)
            .IsRequired();
        }
    }
}