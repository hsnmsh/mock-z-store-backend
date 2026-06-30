using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.AIAssistant.Service.Entities;

public class Message : BaseEntity<string>
{
    public string? ConversationId { get; set; }
    public Conversation? Conversation { get; set; }
    public string Sender { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

}
