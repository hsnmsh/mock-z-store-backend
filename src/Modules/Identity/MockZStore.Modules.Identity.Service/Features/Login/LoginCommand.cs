using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Identity.Service.Features.Login;

public record LoginCommand : ICommand<LoginResponseDto>
{
    public required string Email { get; set; }

    public required string Password { get; set; }
}
