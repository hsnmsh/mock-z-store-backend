using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.DeleteCategory
{
    internal class DeleteCategoryCommandHandler : ICommandHandler<DeleteCategoryCommand, bool>
    {
        private readonly ICategoryRepository _categoryRepository;

        public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> HandleAsync(DeleteCategoryCommand command, CancellationToken cancellationToken = default)
        {
            _categoryRepository.Delete(new Entities.Category
            {
                Id = command.CategoryId
            });

            var result = await _categoryRepository.SaveChangesAsync();

            return result > 0;
        }
    }
}
