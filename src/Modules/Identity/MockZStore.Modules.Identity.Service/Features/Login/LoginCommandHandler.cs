using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Identity.Service.Models;
using MockZStore.Modules.Identity.Service.Repositories;

namespace MockZStore.Modules.Identity.Service.Features.Login;

public class LoginCommandHandler : ICommandHandler<LoginCommand, LoginResponseDto>
{
    private readonly IAuthRepository _authRepository;

    public LoginCommandHandler(IAuthRepository authRepository)
    {
        _authRepository = authRepository;
    }

    public async Task<LoginResponseDto> HandleAsync(LoginCommand command, CancellationToken cancellationToken = default)
    {
        var repoRequest = new LoginRequest
        {
            Email = command.Email,
            Password = command.Password
        };

        if (repoRequest.Email.Contains("admin", StringComparison.OrdinalIgnoreCase))
        {
            var adminResult = await _authRepository.LoginAsAdminAsync(repoRequest);

            return new LoginResponseDto
            (

                adminResult.AccessToken,
                adminResult.RefreshToken,
                adminResult.TokenType,
                adminResult.ExpiresIn,
                adminResult.ExpiresAt,
                adminResult.UserName,
                adminResult.FirstName,
                adminResult.LastName,
                adminResult.Roles ?? Enumerable.Empty<string>()
            );
        }

        var result = await _authRepository.LoginAsync(repoRequest);

        return new LoginResponseDto
        (
            result.AccessToken,
            result.RefreshToken,
            result.TokenType,
            result.ExpiresIn,
            result.ExpiresAt,
            result.UserName,
            result.FirstName,
            result.LastName,
            result.Roles ?? Enumerable.Empty<string>()
        );
    }
}
