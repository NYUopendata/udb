using IP.Universities.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IP.Universities.Infrastructure.EntityConfigurations
{
    public class InformationEntityTypeConfiguration : IEntityTypeConfiguration<Information>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Information> builder)
        {
            builder.ToTable("Information", UniversityContext.DefaultSchema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd().IsRequired();

            builder.HasAlternateKey(x => x.StatId);
            
            builder.Property<string>(x => x.StatId)
            .UsePropertyAccessMode(PropertyAccessMode.Property)
            .HasColumnName("StatId")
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