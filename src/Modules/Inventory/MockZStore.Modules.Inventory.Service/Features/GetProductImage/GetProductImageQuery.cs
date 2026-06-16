using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Inventory.Service.Features.GetProductImage
{
    public record GetProductImageQuery : IQuery<Stream>
    {
        public string ImagePath { get; init; } = string.Empty;
    }
}
