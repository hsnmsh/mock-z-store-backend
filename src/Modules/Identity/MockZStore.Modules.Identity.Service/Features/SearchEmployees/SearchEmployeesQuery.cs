using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Identity.Service.Features.QueryResponses;

namespace MockZStore.Modules.Identity.Service.Features.SearchEmployees
{
    public record SearchEmployeesQuery : IQuery<PaginatedEntities<EmployeeDto>>
    {
        public string? SearchKey { get; set; }

        public int Size { get; set; }

        public int Index { get; set; }

    }
}
