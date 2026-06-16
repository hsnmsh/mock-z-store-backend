using Microsoft.AspNetCore.Http;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.FileStorage;
using MockZStore.Modules.Inventory.Service.Entities;
using MockZStore.Modules.Inventory.Service.Models;
using MockZStore.Modules.Inventory.Service.Repositories;
using System.Security.Claims;
using System.Text.Json;

namespace MockZStore.Modules.Inventory.Service.Features.AddProduct
{
    internal class AddProductCommandHandler : ICommandHandler<AddProductCommand, ProductResponseDto>
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IImageStorageService _imageStorageService;
        private readonly ITagRepository _tagRepository;
        private readonly IProductRepository _productRepository;

        public AddProductCommandHandler
        (
            IHttpContextAccessor contextAccessor, 
            IImageStorageService imageStorageService, 
            ITagRepository tagRepository,
            IProductRepository productRepository
        )
        {
            _contextAccessor = contextAccessor;
            _imageStorageService = imageStorageService;
            _tagRepository = tagRepository;
            _productRepository = productRepository;
        }

        public async Task<ProductResponseDto> HandleAsync(AddProductCommand command, CancellationToken cancellationToken = default)
        {
            var user = _contextAccessor.HttpContext?.User;
            var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value;

            var tagEntities = _tagRepository.Query().Where(tag => command.TagIds.Contains(tag.Id)).ToList();

            var product = new Product
            {
                Name = command.Name,
                Price = command.Price,
                Sku = command.Sku,
                Description = command.Description,
                Data = JsonSerializer.Serialize(command.Data),
                AvailableQuantity = command.AvailableQuantity,
                CategoryId = command.CategoryId,
                Tags = tagEntities,
                CreatedBy = userId ?? "Unknown",
                CreatedAt = DateTime.UtcNow,
            };

            await _productRepository.AddAsync(product);

            List<string> imageUrls = new List<string>();

            foreach (var image in command.Images)
            {
                var imageId = Guid.NewGuid().ToString();
                var imageUrl = await _imageStorageService.UploadFileAsync(image, "inventory/products/images", $"{product.Id}_{imageId}.{image.FileName.Split('.').Last()}", cancellationToken);

                if (imageUrl != null && !string.IsNullOrEmpty(imageUrl.Path))
                {
                    imageUrls.Add($"inventory/products/images/{product.Id}_{imageId}.{image.FileName.Split('.').Last()}");
                }
            }

            product.Images = string.Join(",", imageUrls);
            await _productRepository.SaveChangesAsync();
            var response = new ProductResponseDto(product.Id);

            return response;
        }
    }
}
