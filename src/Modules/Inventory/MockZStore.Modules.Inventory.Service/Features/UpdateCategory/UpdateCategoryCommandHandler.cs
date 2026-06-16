using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.UpdateCategory
{
    internal class UpdateCategoryCommandHandler : ICommandHandler<UpdateCategoryCommand, bool>
    {
        private readonly ICategoryRepository _categoryRepository;

        public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> HandleAsync(UpdateCategoryCommand command, CancellationToken cancellationToken = default)
        {
            _categoryRepository.Update(new Entities.Category
            {
                Id = command.CategoryId,
                Name = command.CategoryName
            });

            var result = await _categoryRepository.SaveChangesAsync();

            return result > 0;
        }
    }
}
