using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Services;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.AddCategory
{
    internal class AddCategoryCommandHandler : ICommandHandler<AddCategoryCommand, int>
    {
        private readonly IExcelDataExtractor<string> _categoryNamesExtractor;
        private readonly ICategoryRepository _categoryRepository;

        public AddCategoryCommandHandler
        (
            [FromKeyedServices("categoryExtractor")] IExcelDataExtractor<string> categoryNamesExtractor, 
            ICategoryRepository categoryRepository
        ) 
        {
            _categoryNamesExtractor = categoryNamesExtractor;
            _categoryRepository = categoryRepository;
        }

        public async Task<int> HandleAsync(AddCategoryCommand command, CancellationToken cancellationToken = default)
        {
            if (command.Content != null && command.Content.Length > 0)
            {
                var extractedCategoryNames = await _categoryNamesExtractor.ExtractAsync(command.Content, cancellationToken);

                command.CategoryNames = command.CategoryNames.Union(extractedCategoryNames).ToList();
            }

            return await _categoryRepository.AddCategoriesAsync(command.CategoryNames, cancellationToken);
        }
    }
}
