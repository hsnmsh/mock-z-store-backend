using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MockZStore.BuildingBlocks.Infrastructure.Entities;
using MockZStore.Modules.Inventory.Service.Entities;

namespace MockZStore.Modules.Inventory.Infrastructure.EntitiyConfigurations
{
    public class ProductEntityConfiguration : BaseEntityTypeConfiguration<string, Product>
    {
        public override void Configure(EntityTypeBuilder<Product> builder)
        {
            base.Configure(builder);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder
                .Property(p => p.Description)
                .IsRequired();

            builder
                .Property(p => p.Data)
                .HasColumnType("jsonb");

            builder
                .Property(p => p.Images)
                .HasColumnType("text");

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(p => p.Sku)
                .IsRequired ()
                .HasMaxLength(100);

            builder.Property(p => p.AvailableQuantity)
                .IsRequired()
                .HasDefaultValueSql("0");

            builder.HasIndex(p => p.Sku)
                .IsUnique();

            builder.Property(p => p.CategoryId);


            builder
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(p => p.Tags)
                .WithMany(t => t.Products)
                .UsingEntity(j => j.ToTable("ProductTag"));
        }
    }
}
