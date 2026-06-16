using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Inventory.Service.Features.GetProductById
{
    public record GetProductByIdQuery : IQuery<GetProductByIdResponse>
    {
        public string ProductId { get; init; } = string.Empty;
    }
}
