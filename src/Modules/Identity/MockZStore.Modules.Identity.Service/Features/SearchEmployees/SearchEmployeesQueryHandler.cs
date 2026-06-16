using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Identity.Service.Features.QueryResponses;
using MockZStore.Modules.Identity.Service.Repositories;

namespace MockZStore.Modules.Identity.Service.Features.SearchEmployees;

public class SearchEmployeesQueryHandler : IQueryHandler<SearchEmployeesQuery, PaginatedEntities<EmployeeDto>>
{
    private readonly IUserServiceRepository _userServiceRepository;

    public SearchEmployeesQueryHandler(IUserServiceRepository userServiceRepository)
    {
        _userServiceRepository = userServiceRepository;
    }

    public async Task<PaginatedEntities<EmployeeDto>> HandleAsync(SearchEmployeesQuery query, CancellationToken cancellationToken = default)
    {
        var index = Math.Max(0, query.Index);
        var size = query.Size <= 0 ? 10 : Math.Min(query.Size, 100);

        var (profiles, totalCount) = await _userServiceRepository.GetEmployeesAsync(
            query.SearchKey,
            index,
            size,
            cancellationToken);

        var items = profiles
            .Select(p => new EmployeeDto(
                p.UserId ?? string.Empty,
                p.ProfileId,
                p.FullName,
                p.Email ?? string.Empty,
                p.IsActive,
                p.Roles.Select(r => r.RoleName)))
            .ToList();

        return new PaginatedEntities<EmployeeDto>(items, index, size, totalCount);
    }
}
