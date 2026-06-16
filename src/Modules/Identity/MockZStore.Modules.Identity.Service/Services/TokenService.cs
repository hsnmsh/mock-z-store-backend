using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MockZStore.Modules.Identity.Service.Services
{
    public class TokenService : ITokenService
    {
        private readonly string _signingSecret;
        private readonly int _accessTokenLifetime;
        private readonly int _refreshTokenLifetime;

        private readonly string _issuer;
        private readonly string _audience;

        public TokenService(IConfiguration configuration)
        {
            _signingSecret = configuration["Jwt:SigningSecret"] ?? throw new ArgumentNullException("Jwt:SigningSecret");
            _accessTokenLifetime = int.TryParse(configuration["Jwt:AccessTokenLifetimeMinutes"], out var accessLifetime) ? accessLifetime : 60;
            _refreshTokenLifetime = int.TryParse(configuration["Jwt:RefreshTokenLifetimeMinutes"], out var refreshLifetime) ? refreshLifetime : 1440; // Default to 1 day
            _issuer = configuration["Jwt:Issuer"] ?? throw new ArgumentNullException("Jwt:Issuer");
            _audience = configuration["Jwt:Audience"] ?? throw new ArgumentNullException("Jwt:Audience");
        }

        public Task<string> GenerateTokenAsync
        (
            string userId,
            string email,
            IEnumerable<string>? roles = null,
            IDictionary<string, string>? claims = null
        )
        {
            var token = GenerateJwt(userId, email, roles, claims, _accessTokenLifetime, tokenType: "access");

            return Task.FromResult(token);
        }

        public Task<string> GenerateRefreshTokenAsync()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);

            return Task.FromResult(Convert.ToBase64String(randomNumber));
        }



        private string GenerateJwt(
            string userId,
            string email,
            IEnumerable<string>? roles,
            IDictionary<string, string>? additionalClaims,
            int lifetime,
            string tokenType)
        {
            var now = DateTime.UtcNow;

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.Email, email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(now).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
                new Claim("typ", tokenType)
            };

            if (roles != null)
            {
                foreach (var role in roles)
                {
                    if (!string.IsNullOrWhiteSpace(role))
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }
                }
            }

            if (additionalClaims != null)
            {
                foreach (var kvp in additionalClaims)
                {
                    if (!string.IsNullOrEmpty(kvp.Key))
                    {
                        claims.Add(new Claim(kvp.Key, kvp.Value ?? string.Empty));
                    }
                }
            }

            var keyBytes = Encoding.UTF8.GetBytes(_signingSecret);
            var securityKey = new SymmetricSecurityKey(keyBytes);
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                notBefore: now,
                expires: now.AddMinutes(lifetime),
                signingCredentials: creds
            );

            var handler = new JwtSecurityTokenHandler();

            return handler.WriteToken(tokenDescriptor);
        }
    }
}
