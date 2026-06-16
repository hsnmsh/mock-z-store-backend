using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Inventory.Service.Features.UpdateCategory
{
    public record UpdateCategoryCommand : ICommand<bool>
    {
        public required string CategoryId { get; set; } 

        public required string CategoryName { get; set; }
    }
}
