using MockZStore.BuildingBlocks.Infrastructure.Entities;

namespace MockZStore.Modules.AIAssistant.Infrastructure.EntitiyConfigurations
{
    public class ConversationEntityConfiguration : BaseEntityTypeConfiguration<string, Service.Entities.Conversation>
    {
        public override void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Service.Entities.Conversation> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.UserId).IsRequired();

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
