using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Identity.Service.Features.QueryResponses;

namespace MockZStore.Modules.Identity.Service.Features.GetEmployee
{
    public record GetEmployeeQuery : IQuery<GetEmployeeQueryResponseDto>
    {
        public string UserId { get; set; } = string.Empty;
    }
}
