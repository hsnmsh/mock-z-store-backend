using Microsoft.EntityFrameworkCore;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.BuildingBlocks.Abstractions.Repositories;
using MockZStore.Modules.Identity.Infrastructure.Contexts;

namespace MockZStore.Modules.Identity.Infrastructure.Repositories
{
    public class IdentityLookupRepository : ILookupRepository
    {
        private readonly UsersContext _dbContext;

        public IdentityLookupRepository(UsersContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<LookupEntity>> GetLookupEntitiesAsync(string lookupType, CancellationToken cancellationToken = default)
        {
            if (lookupType.Equals("Gender", StringComparison.OrdinalIgnoreCase))
            {
                var genders = await _dbContext.Gender.ToListAsync();

                return genders;
            }

            return new List<LookupEntity>();

        }

        public async Task<IDictionary<string, IEnumerable<LookupEntity>>> GetLookupEntitiesAsync(IEnumerable<string> lookupTypes, CancellationToken cancellationToken = default)
        {
            var lookups = new Dictionary<string, IEnumerable<LookupEntity>>();

            foreach (var lookupType in lookupTypes)
            {
                var entities = await GetLookupEntitiesAsync(lookupType, cancellationToken);

                lookups.Add(lookupType, entities);

            }

            return lookups;
        }
    }
}
