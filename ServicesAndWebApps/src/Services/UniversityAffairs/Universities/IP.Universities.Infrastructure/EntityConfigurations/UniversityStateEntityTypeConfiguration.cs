using IP.Universities.Domain.AggregateModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IP.Universities.Infrastructure.EntityConfigurations
{
    public class UniversityStateEntityTypeConfiguration : IEntityTypeConfiguration<UniversityState>
    {
        public void Configure(EntityTypeBuilder<UniversityState> builder)
        {
            builder.ToTable("UniversityState", UniversityContext.DefaultSchema);
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
            .HasDefaultValue(1)
            .ValueGeneratedNever()
            .IsRequired();

            builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();
        }
    }
}