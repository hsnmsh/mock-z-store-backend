namespace MockZStore.Modules.Identity.Service.Models
{
    public class TokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;

        public string? RefreshToken { get; set; }

        public string TokenType { get; set; } = "Bearer";

        /// <summary>
        /// Lifetime of the access token in seconds.
        /// </summary>
        public int ExpiresIn { get; set; }

        /// <summary>
        /// Absolute expiration time for the access token.
        /// </summary>
        public DateTimeOffset ExpiresAt { get; set; }

        public string? UserName { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public IEnumerable<string> Roles { get; set; } = [];
    }
}
