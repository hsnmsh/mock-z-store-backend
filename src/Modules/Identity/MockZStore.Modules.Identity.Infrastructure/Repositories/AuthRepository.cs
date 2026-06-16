using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MockZStore.BuildingBlocks.Abstractions;
using MockZStore.BuildingBlocks.Abstractions.Exceptions;
using MockZStore.Modules.Identity.Infrastructure.Contexts;
using MockZStore.Modules.Identity.Service;
using MockZStore.Modules.Identity.Service.Entities;
using MockZStore.Modules.Identity.Service.Models;
using MockZStore.Modules.Identity.Service.Repositories;
using MockZStore.Modules.Identity.Service.Services;
using System.Net;
using System.Text;

namespace MockZStore.Modules.Identity.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ITokenService _tokenService;
        private readonly IUserServiceRepository _userServiceRepository;
        private readonly IConfiguration _configuration;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UsersContext _usersContext;
        public AuthRepository
        (
            ITokenService tokenService,
            IUserServiceRepository userServiceRepository,
            IConfiguration configuration,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            UsersContext usersContext
        )
        {
            _tokenService = tokenService;
            _userServiceRepository = userServiceRepository;
            _configuration = configuration;
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
            _usersContext = usersContext;
        }


        public async Task<IEnumerable<IdentityRole<string>>> GetRolesAsync()
        {
            var roles = await _roleManager.Roles.ToListAsync();

            return roles;
        }

        public async Task<TokenResponse> LoginAsAdminAsync(LoginRequest loginRequest)
        {
            var storedEmail = _configuration["adminUser:email"];
            var storedPassword = _configuration["adminUser:password"];

            if (string.IsNullOrWhiteSpace(storedEmail) || string.IsNullOrWhiteSpace(storedPassword))
            {
                throw new InvalidOperationException("Admin credentials are not configured properly.");
            }

            if (!string.Equals(loginRequest.Email, storedEmail, StringComparison.OrdinalIgnoreCase) || loginRequest.Password != storedPassword)
            {
                throw new IdentityException("Invalid admin email or password.");
            }

            var userId = Guid.NewGuid().ToString();

            var token = await _tokenService.GenerateTokenAsync
            (
                userId,
                loginRequest.Email,
                new string[] { Roles.Admin },
                new Dictionary<string, string>
                {
                    { "profileId", userId },
                }
            );

            var refreshToken = await _tokenService.GenerateRefreshTokenAsync();

            return new TokenResponse
            {
                AccessToken = token,
                RefreshToken = refreshToken,
                TokenType = "Bearer",
                ExpiresIn = 3600,
                ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(3600),
                UserName = loginRequest.Email,
                FirstName = "Admin",
                LastName = "User",
                Roles = new string[] { Roles.Admin }
            };


        }

        public async Task<TokenResponse> LoginAsync(LoginRequest loginRequest)
        {
            var isUserActive = await _usersContext.Users
                .Where(u => u.Email == loginRequest.Email)
                .Select(u => u.IsActive)
                .FirstOrDefaultAsync();

            if (!isUserActive)
            {
                throw new IdentityException($"User account {loginRequest.Email} is inactive. Please contact support.");
            }

            var result = await _signInManager.PasswordSignInAsync
            (
                loginRequest.Email,
                loginRequest.Password,
                false,
                lockoutOnFailure: false
            );

            if (result is null || !result.Succeeded)
            {
                throw new IdentityException("Invalid email or password.");
            }

            var user = await _signInManager.UserManager.FindByEmailAsync(loginRequest.Email);

            if (user is null)
            {
                throw new IdentityException("User not found.");
            }

            var profile = await _userServiceRepository.GetUserProfileByUserIdAsync(user.Id);

            if (profile is null)
            {
                throw new IdentityException("User profile not found.");
            }

            var roles = await _userManager.GetRolesAsync(user);

            var token = await _tokenService.GenerateTokenAsync
            (
                user.Id,
                loginRequest.Email,
                roles,
                new Dictionary<string, string>
                {
                    { "profileId", profile.ProfileId },
                }
            );

            var refreshToken = await _tokenService.GenerateRefreshTokenAsync();

            return new TokenResponse
            {
                AccessToken = token,
                RefreshToken = refreshToken,
                TokenType = "Bearer",
                ExpiresIn = 3600,
                ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(3600),
                UserName = profile.Email,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                Roles = roles

            };
        }

        public async Task<bool> AssignRolesAsync(string userId, IEnumerable<string> roles)
        {
            using var transaction = await _usersContext.Database.BeginTransactionAsync();
            try
            {
                var user = await _userManager.FindByIdAsync(userId);

                if (user is null)
                {
                    throw new NotFoundException("User not found");
                }

                var currentRoles = await _userManager.GetRolesAsync(user);

                if (currentRoles != null && currentRoles.Any())
                {
                    var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

                    if (!removeResult.Succeeded)
                    {
                        throw new InvalidOperationException(string.Join(", ", removeResult.Errors.Select(e => e.Description)));
                    }
                }

                var roleNames = await _roleManager.Roles
                                    .Where(r => roles.Contains(r.Id))
                                    .Select(r => r.Name)
                                    .ToListAsync();

                var addResult = await _userManager.AddToRolesAsync(user, roleNames!);

                if (!addResult.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(", ", addResult.Errors.Select(e => e.Description)));
                }

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<UserProfile> SwitchUserStatusAsync(string userId, bool status)
        {
            var user = await _userManager.Users.Include(x => x.Employees).FirstOrDefaultAsync(x => x.Id == userId);

            if (user is null || !user.Employees.Any())
            {
                throw new NotFoundException("User not found");
            }

            user.IsActive = status;
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(", ", updateResult.Errors.Select(e => e.Description)));
            }

            return new UserProfile
            {
                UserId = userId,
                FirstName = user.Employees.First().FirstName,
                Email = user.Email,
            };
        }

        public async Task<(UserProfile profile, string token)> RequestResetPasswordLinkAsync(string email)
        {
            var user = await _userManager.Users.Include(e => e.Employees).FirstOrDefaultAsync(r => r.Email == email);

            if (user is null)
            {
                throw new NotFoundException("User not found");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            return (new UserProfile
            {
                UserId = user.Id,
                FirstName = user.Employees.FirstOrDefault()?.FirstName,
                Email = user.Email,
            }, encodedToken);
        }

        public async Task<bool> ResetPasswordAsync(string userId, string token, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
              throw new NotFoundException("User not found");
            }

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, newPassword);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            return true;
        }
    }
}
