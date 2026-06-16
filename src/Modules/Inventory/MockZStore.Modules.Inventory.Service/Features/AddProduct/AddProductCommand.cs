using Microsoft.AspNetCore.Http;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.FileStorage;
using MockZStore.Modules.Inventory.Service.Models;

namespace MockZStore.Modules.Inventory.Service.Features.AddProduct
{
    public record AddProductCommand : ICommand<ProductResponseDto>
    {
        public string? Name { get; set; }

        public decimal Price { get; set; }

        public string? Sku { get; set; }

        public string? Description { get; set; }

        public IDictionary<string, object>? Data { get; set; }

        public int AvailableQuantity { get; set; }

        public string? CategoryId { get; set; }

        public IEnumerable<string> TagIds { get; set; } = Enumerable.Empty<string>();

        public IEnumerable<IFormFile> Images { get; set; } = Enumerable.Empty<IFormFile>();


    }
}
