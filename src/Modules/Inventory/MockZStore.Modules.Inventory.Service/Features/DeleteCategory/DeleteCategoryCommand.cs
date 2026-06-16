using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Inventory.Service.Features.DeleteCategory
{
    public record DeleteCategoryCommand : ICommand<bool>
    {
        public required string CategoryId { get; set; }
    }
}
