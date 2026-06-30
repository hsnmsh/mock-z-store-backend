using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.AIAssistant.Service.Entities;

public class Conversation : BaseEntity<string>
{
    public string Title { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
