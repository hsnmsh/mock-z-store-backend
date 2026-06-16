using Microsoft.EntityFrameworkCore;
using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.BuildingBlocks.Infrastructure.Entities
{
    public class LookupEntityTypeConfiguration : BaseEntityTypeConfiguration<int, LookupEntity>
    {
        public override void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<LookupEntity> builder)
        {
            base.Configure(builder);
            builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
            builder.Property(e => e.Value).HasColumnType("NVARCHAR(MAX)").IsRequired();
        }
    }
}
