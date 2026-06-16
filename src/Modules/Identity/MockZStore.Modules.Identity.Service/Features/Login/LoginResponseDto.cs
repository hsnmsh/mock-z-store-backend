namespace MockZStore.Modules.Identity.Service.Features.Login;

public record LoginResponseDto(
    string AccessToken,
    string? RefreshToken,
    string TokenType,
    int ExpiresIn,
    DateTimeOffset ExpiresAt,
    string? UserName,
    string? FirstName,
    string? LastName,
    IEnumerable<string> Roles
)
{
    public string AccessToken { get; init; } = AccessToken ?? string.Empty;
    public string TokenType { get; init; } = TokenType ?? "Bearer";
    public IEnumerable<string> Roles { get; init; } = Roles ?? Enumerable.Empty<string>();
}
