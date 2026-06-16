using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.BuildingBlocks.Abstractions.Repositories;
using MockZStore.Modules.Identity.Service.Features.QueryResponses;

namespace MockZStore.Modules.Identity.Service.Features.Lookup
{
    public class LookupQueryHandler : IQueryHandler<LookupQuery, LookupResponseDto>
    {
        private readonly ILookupRepository _lookupRepository;

        public LookupQueryHandler(ILookupRepository lookupRepository)
        {
            _lookupRepository = lookupRepository;
        }

        public async Task<LookupResponseDto> HandleAsync(LookupQuery query, CancellationToken cancellationToken = default)
        {
            if (query is null)
            {
                throw new ArgumentNullException(nameof(query));
            }

            if(string.IsNullOrWhiteSpace(query.LookupType))
            {
                throw new ArgumentException("LookupType cannot be null or whitespace.", nameof(query.LookupType));
            }

            var lookupDtos = await _lookupRepository.GetLookupEntitiesAsync(query.LookupType);

            return new LookupResponseDto
            (
                lookupDtos.Select(dto => new LookupDto<string>(dto.Id.ToString(), dto.Value))
            );
        }
    }
}
