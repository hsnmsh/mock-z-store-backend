using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.UpdateTag
{
    internal class UpdateTagCommandHandler : ICommandHandler<UpdateTagCommand, bool>
    {
        private readonly ITagRepository _tagRepository;

        public UpdateTagCommandHandler(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<bool> HandleAsync(UpdateTagCommand command, CancellationToken cancellationToken = default)
        {
            _tagRepository.Update(new Entities.Tag
            {
                Id = command.TagId,
                Name = command.TagName
            });

            var result = await _tagRepository.SaveChangesAsync();

            return result > 0;
        }
    }
}
