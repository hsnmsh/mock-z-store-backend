using Microsoft.Extensions.Configuration;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Exceptions;
using MockZStore.Modules.Inventory.Service.Repositories;
using System.Text.Json;

namespace MockZStore.Modules.Inventory.Service.Features.GetProductById
{
    internal class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, GetProductByIdResponse>
    {
        private readonly IProductRepository _productRepository;
        private readonly IConfiguration _configuration;

        public GetProductByIdQueryHandler(IProductRepository productRepository, IConfiguration configuration)
        {
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<GetProductByIdResponse> HandleAsync(GetProductByIdQuery query, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetProductByIdAsync(query.ProductId);

            if (product is null)
            {
                throw new NotFoundException($"Product with ID {query.ProductId} not found.");
            }

            var apiBaseUrl = _configuration.GetValue<string>("Urls:ApiUrl")?.TrimEnd('/');

            var imageUrls = product.Images.Split(',')?.Select(image => $"{apiBaseUrl}/api/v1/Inventory/product/image/{image.Split("/").Last()}").ToList() ?? new List<string>();

            var response = new GetProductByIdResponse
            (
                product.Id,
                product?.Name,
                product?.Description,
                product?.Price ?? 0,
                product?.AvailableQuantity ?? 0,
                product?.CategoryId,
                product?.Tags.Select(tag => tag.Id.ToString()),
                imageUrls,
                product?.Sku,
                JsonSerializer.Deserialize<Dictionary<string, string>>(product?.Data ?? string.Empty)
            );

            return response;
        }
    }
}
