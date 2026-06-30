using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MockZStore.BuildingBlocks.Infrastructure.Entities;

namespace MockZStore.Modules.AIAssistant.Infrastructure.EntitiyConfigurations
{
    public class MessageEntityConfiguration : BaseEntityTypeConfiguration<string, Service.Entities.Message>
    {
        public override void Configure(EntityTypeBuilder<Service.Entities.Message> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Sender)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Content)
                .IsRequired()
                .HasColumnType("text");

            builder.HasIndex(x => x.CreatedAt);

            builder
                .HasOne(c => c.Conversation)
                .WithMany(m => m.Messages)
                .HasForeignKey(p => p.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
