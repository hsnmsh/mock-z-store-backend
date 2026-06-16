using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Inventory.Service.Features.UpdateTag
{
    public record UpdateTagCommand : ICommand<bool>
    {
        public required string TagId { get; set; }

        public required string TagName { get; set; }
    }
}
