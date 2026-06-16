namespace MockZStore.Modules.Identity.Service.Services
{
    public interface ITokenService
    {
        Task<string> GenerateTokenAsync
        (
            string userId,
            string email,
            IEnumerable<string>? roles = default,
            IDictionary<string, string>? claims = default
        );

        Task<string> GenerateRefreshTokenAsync();
    }
}
