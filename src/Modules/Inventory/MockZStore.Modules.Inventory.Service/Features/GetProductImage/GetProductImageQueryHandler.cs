using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.FileStorage;

namespace MockZStore.Modules.Inventory.Service.Features.GetProductImage
{
    internal class GetProductImageQueryHandler : IQueryHandler<GetProductImageQuery, Stream>
    {
        private readonly IImageStorageService _imageStorageService;

        public GetProductImageQueryHandler(IImageStorageService imageStorageService)
        {
            _imageStorageService = imageStorageService;
        }

        public async Task<Stream> HandleAsync(GetProductImageQuery query, CancellationToken cancellationToken = default)
        {
            var imageStream = await _imageStorageService.GetFileInfoAsync($"inventory/products/images/{query.ImagePath}", cancellationToken);
            
            return imageStream;
        }
    }
}
