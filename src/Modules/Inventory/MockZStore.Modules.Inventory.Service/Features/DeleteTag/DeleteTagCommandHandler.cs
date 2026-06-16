using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.DeleteTag
{
    internal class DeleteTagCommandHandler : ICommandHandler<DeleteTagCommand, bool>
    {
        private readonly ITagRepository _tagRepository;

        public DeleteTagCommandHandler(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<bool> HandleAsync(DeleteTagCommand command, CancellationToken cancellationToken = default)
        {
            _tagRepository.Delete(new Entities.Tag
            {
                Id = command.TagId
            });

            var result = await _tagRepository.SaveChangesAsync();

            return result > 0;
        }
    }
}
