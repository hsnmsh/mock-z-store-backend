using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Identity.Service.Features.SwitchEmployee
{
    public record SwitchEmployeeCommand : ICommand<bool>
    {
        public required string UserId { get; set; }
        public bool Status { get; set; }

    }
}
