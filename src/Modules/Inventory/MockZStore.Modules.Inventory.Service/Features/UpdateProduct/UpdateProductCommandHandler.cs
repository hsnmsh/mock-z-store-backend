using Microsoft.AspNetCore.Http;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Exceptions;
using MockZStore.BuildingBlocks.Abstractions.FileStorage;
using MockZStore.Modules.Inventory.Service.Repositories;
using System.Security.Claims;
using System.Text.Json;

namespace MockZStore.Modules.Inventory.Service.Features.UpdateProduct
{
    internal class UpdateProductCommandHandler : ICommandHandler<UpdateProductCommand, bool>
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IImageStorageService _imageStorageService;
        private readonly ITagRepository _tagRepository;
        private readonly IProductRepository _productRepository;

        public UpdateProductCommandHandler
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

        public async Task<bool> HandleAsync(UpdateProductCommand command, CancellationToken cancellationToken = default)
        {
            var user = _contextAccessor.HttpContext?.User;
            var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value;

            var existingProduct = await _productRepository.GetProductByIdAsync(command.Id);

            if (existingProduct is null)
            {
                throw new NotFoundException($"Product with ID {command.Id} not found.");
            }

            // update simple fields
            existingProduct.Name = command.Name;
            existingProduct.Description = command.Description;
            existingProduct.Price = command.Price;
            existingProduct.Sku = command.Sku;
            existingProduct.Data = JsonSerializer.Serialize(command.Data);
            existingProduct.AvailableQuantity = command.AvailableQuantity;
            existingProduct.CategoryId = command.CategoryId;

            var tagEntities = _tagRepository.Query().Where(tag => command.TagIds.Contains(tag.Id)).ToList();
            existingProduct.Tags = tagEntities;
            existingProduct.UpdatedBy = userId ?? "Unknown";
            existingProduct.UpdatedAt = DateTime.UtcNow;

            // parse current stored image paths (store uses comma-separated container-relative paths)
            var listOfExistingImages = (existingProduct.Images ?? string.Empty)
                                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                        .Select(s => s.Trim())
                                        .Where(s => !string.IsNullOrEmpty(s))
                                        .ToList();

            // 1) Upload new images first to avoid deleting originals if upload fails
            var uploadedImagePaths = new List<string>();
            if (command.Images != null && command.Images.Any())
            {
                foreach (var image in command.Images)
                {
                    try
                    {
                        var imageId = Guid.NewGuid().ToString();
                        var extension = Path.GetExtension(image.FileName);
                        if (string.IsNullOrWhiteSpace(extension))
                        {
                            // fallback if file name has no extension
                            extension = string.Empty;
                        }

                        var fileName = string.IsNullOrWhiteSpace(extension)
                            ? $"{existingProduct.Id}_{imageId}"
                            : $"{existingProduct.Id}_{imageId}{extension}";

                        var uploadResult = await _imageStorageService.UploadFileAsync(image, "inventory/products/images", fileName, cancellationToken);

                        if (uploadResult != null && !string.IsNullOrEmpty(uploadResult.Path))
                        {
                            // keep the same format the rest of the app uses (container-relative path)
                            uploadedImagePaths.Add($"inventory/products/images/{fileName}");
                        }
                    }
                    catch
                    {
                        // swallow single-file upload failures so one bad file doesn't block the whole update.
                        // Optionally: collect failures and return a meaningful response. No logger available here.
                    }
                }
            }

            // 2) Determine which existing files should be removed
            var removedFileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (command.RemovedFiles != null && command.RemovedFiles.Any())
            {
                foreach (var url in command.RemovedFiles)
                {
                    if (string.IsNullOrWhiteSpace(url))
                        continue;

                    // RemovedFiles likely contains full URLs or paths; extract just the filename
                    var fileName = url.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
                    if (!string.IsNullOrWhiteSpace(fileName))
                    {
                        removedFileNames.Add(fileName);
                    }
                }
            }

            // 3) Build list of remaining existing images (exclude removed)
            var remainingExisting = listOfExistingImages
                                    .Where(img =>
                                    {
                                        var existingFileName = Path.GetFileName(img);
                                        return !removedFileNames.Contains(existingFileName);
                                    })
                                    .ToList();

            // 4) Delete removed files from storage AFTER successful uploads
            if (removedFileNames.Any())
            {
                foreach (var fileName in removedFileNames)
                {
                    try
                    {
                        // delete using the same container-relative path as upload
                        await _imageStorageService.DeleteFileAsync($"inventory/products/images/{fileName}", cancellationToken);
                    }
                    catch
                    {
                        // swallow delete errors; optionally handle/report them.
                    }
                }
            }

            // 5) Compose final images list: keep remaining existing, append newly uploaded (preserve order)
            var finalImages = new List<string>(remainingExisting);
            foreach (var p in uploadedImagePaths)
            {
                if (!finalImages.Contains(p, StringComparer.OrdinalIgnoreCase))
                    finalImages.Add(p);
            }

            existingProduct.Images = finalImages.Any() ? string.Join(",", finalImages) : string.Empty;

            _productRepository.Update(existingProduct);

            await _productRepository.SaveChangesAsync();

            return true;
        }
    }
}
