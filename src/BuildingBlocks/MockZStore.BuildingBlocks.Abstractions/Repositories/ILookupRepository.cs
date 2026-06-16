using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.BuildingBlocks.Abstractions.Repositories
{
    public interface ILookupRepository
    {
        Task<IEnumerable<LookupEntity>> GetLookupEntitiesAsync(string lookupType, CancellationToken cancellationToken = default);

        Task <IDictionary<string, IEnumerable<LookupEntity>>> GetLookupEntitiesAsync(IEnumerable<string> lookupTypes, CancellationToken cancellationToken = default);
    }
}
