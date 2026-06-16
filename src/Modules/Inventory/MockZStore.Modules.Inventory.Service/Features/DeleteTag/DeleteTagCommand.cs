using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Inventory.Service.Features.DeleteTag
{
    public record DeleteTagCommand : ICommand<bool>
    {
        public required string TagId { get; set; }
    }
}
