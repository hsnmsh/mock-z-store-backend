using Microsoft.AspNetCore.Identity;
using MockZStore.Modules.Identity.Service.Models;

namespace MockZStore.Modules.Identity.Service.Repositories
{
    public interface IAuthRepository
    {
        Task<IEnumerable<IdentityRole<string>>> GetRolesAsync();
        Task<TokenResponse> LoginAsync(LoginRequest loginRequest);
        Task<TokenResponse> LoginAsAdminAsync(LoginRequest loginRequest);
        Task<bool> AssignRolesAsync(string userId, IEnumerable<string> roles);
        Task<UserProfile> SwitchUserStatusAsync(string userId, bool status);
        Task<(UserProfile profile, string token)> RequestResetPasswordLinkAsync(string email);
        Task<bool> ResetPasswordAsync(string userId, string token, string newPassword);



    }
}
