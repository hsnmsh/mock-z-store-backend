using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Inventory.Service.Features.AddCategory;

public record AddCategoryCommand : ICommand<int>
{
    public IEnumerable<string> CategoryNames { get; set; } = Array.Empty<string>();
    public string? FileName { get; set; } = string.Empty;
    public string? ContentType { get; set; } = string.Empty;
    public Stream? Content { get; set; } = Stream.Null;
}
