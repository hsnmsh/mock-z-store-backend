using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MockZStore.BuildingBlocks.Infrastructure.Entities;
using MockZStore.Modules.Inventory.Service.Entities;

namespace MockZStore.Modules.Inventory.Infrastructure.EntitiyConfigurations
{
    public class TagEntityConfiguration : BaseEntityTypeConfiguration<string, Service.Entities.Tag>
    {
        public override void Configure(EntityTypeBuilder<Tag> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
