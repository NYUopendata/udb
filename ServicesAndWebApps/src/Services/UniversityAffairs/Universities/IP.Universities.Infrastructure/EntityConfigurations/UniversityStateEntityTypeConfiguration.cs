using IP.Universities.Domain.AggregateModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IP.Universities.Infrastructure.EntityConfigurations
{
    public class MileStoneEntityTypeConfiguration : IEntityTypeConfiguration<MileStone>
    {
        public void Configure(EntityTypeBuilder<MileStone> builder)
        {
            builder.ToTable("MileStone", UniversityContext.DefaultSchema);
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