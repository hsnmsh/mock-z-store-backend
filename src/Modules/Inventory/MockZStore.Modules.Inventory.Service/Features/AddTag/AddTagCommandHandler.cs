using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Services;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.AddTag
{
    internal class AddTagCommandHandler : ICommandHandler<AddTagCommand, int>
    {
        private readonly IExcelDataExtractor<string> _tagNamesExtractor;
        private readonly ITagRepository _tagRepository;

        public AddTagCommandHandler
        (
            [FromKeyedServices("tagExtractor")] IExcelDataExtractor<string> tagNamesExtractor,
            ITagRepository tagRepository
        )
        {
            _tagNamesExtractor = tagNamesExtractor;
            _tagRepository = tagRepository;
        }

        public async Task<int> HandleAsync(AddTagCommand command, CancellationToken cancellationToken = default)
        {
            if (command.Content != null && command.Content.Length > 0)
            {
                var extractedTagNames = await _tagNamesExtractor.ExtractAsync(command.Content, cancellationToken);

                command.TagNames = command.TagNames.Union(extractedTagNames).ToList();
            }

            return await _tagRepository.AddTagsAsync(command.TagNames, cancellationToken);
        }
    }
}
