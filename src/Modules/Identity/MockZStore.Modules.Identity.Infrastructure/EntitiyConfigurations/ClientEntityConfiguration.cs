using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MockZStore.BuildingBlocks.Infrastructure.Entities;
using MockZStore.Modules.Identity.Service.Entities;

namespace MockZStore.Modules.Identity.Infrastructure.EntitiyConfigurations
{
    public class ClientEntityConfiguration : BaseEntityTypeConfiguration<int, Client>
    {
        public override void Configure(EntityTypeBuilder<Client> builder)
        {
            base.Configure(builder);
            builder.Property(e => e.ClientName).HasMaxLength(50).IsRequired();
            builder.Property(e => e.ClientId).IsRequired();
            builder.Property(e => e.ClientSecret).IsRequired();
            builder.Property(e => e.EncryptionKey);
            builder.Property(e => e.MetaData).HasColumnType("jsonb");
        }
    }
}
