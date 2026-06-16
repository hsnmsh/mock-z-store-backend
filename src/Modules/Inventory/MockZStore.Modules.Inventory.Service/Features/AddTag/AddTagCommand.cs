using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Inventory.Service.Features.AddTag;

public record AddTagCommand : ICommand<int>
{
    public IEnumerable<string> TagNames { get; set; } = Array.Empty<string>();
    public string? FileName { get; set; } = string.Empty;
    public string? ContentType { get; set; } = string.Empty;
    public Stream? Content { get; set; } = Stream.Null;
}
