using Microsoft.AspNetCore.Http;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Inventory.Service.Features.UpdateProduct
{
    public record UpdateProductCommand : ICommand<bool>
    {
        public string Id { get; init; } = string.Empty;
        public string? Name { get; set; }

        public decimal Price { get; set; }

        public string? Sku { get; set; }

        public string? Description { get; set; }

        public IDictionary<string, object>? Data { get; set; }

        public int AvailableQuantity { get; set; }

        public string? CategoryId { get; set; }

        public IEnumerable<string> TagIds { get; set; } = Enumerable.Empty<string>();

        public IEnumerable<IFormFile> Images { get; set; } = Enumerable.Empty<IFormFile>();

        public IEnumerable<string> RemovedFiles { get; set; } = Enumerable.Empty<string>();


    }
}
