using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MockZStore.BuildingBlocks.Infrastructure.Entities;
using MockZStore.Modules.Inventory.Service.Entities;

namespace MockZStore.Modules.Inventory.Infrastructure.EntitiyConfigurations
{
    public class CategoryEntityConfiguration : BaseEntityTypeConfiguration<string, Service.Entities.Category>
    {
        public override void Configure(EntityTypeBuilder<Category> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
