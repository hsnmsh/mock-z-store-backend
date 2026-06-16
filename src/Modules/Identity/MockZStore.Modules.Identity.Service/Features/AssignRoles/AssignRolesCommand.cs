using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Identity.Service.Features.AssignRoles
{
    public record AssignRolesCommand : ICommand<bool>
    {
        public required string UserId { get; set; }

        public required IEnumerable<string> Roles { get; set; }

    }
}
