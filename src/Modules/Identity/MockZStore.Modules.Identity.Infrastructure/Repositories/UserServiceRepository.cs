using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MockZStore.BuildingBlocks.Abstractions.Exceptions;
using MockZStore.Modules.Identity.Infrastructure.Contexts;
using MockZStore.Modules.Identity.Service.Entities;
using MockZStore.Modules.Identity.Service.Models;
using MockZStore.Modules.Identity.Service.Repositories;

namespace MockZStore.Modules.Identity.Infrastructure.Repositories
{
    public class UserServiceRepository : IUserServiceRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly UsersContext _dbContext;

        public UserServiceRepository(UserManager<ApplicationUser> userManager, UsersContext dbContext)
        {
            _userManager = userManager;
            _dbContext = dbContext;
        }

        public async Task<(IEnumerable<UserProfile>, int TotalCount)> GetEmployeesAsync
        (
            string? searchKey,
            int index,
            int size,
            CancellationToken cancellationToken = default
        )
        {
            index = Math.Max(0, index);
            size = size <= 0 ? 10 : Math.Min(size, 100);

            var query = _userManager.Users
                .AsNoTracking()
                .Where(u => u.Employees.Any());

            if (!string.IsNullOrWhiteSpace(searchKey))
            {
                var pattern = $"%{EscapeForLikePattern(searchKey.Trim())}%";
                query = query.Where(u =>
                    u.Employees.Any(e =>
                        (e.FirstName != null && EF.Functions.ILike(e.FirstName, pattern))
                        || (e.LastName != null && EF.Functions.ILike(e.LastName, pattern))
                        || (u.Email != null && EF.Functions.ILike(u.Email, pattern))
                        || (u.UserName != null && EF.Functions.ILike(u.UserName, pattern))));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var page = await query
                .OrderBy(u => u.Email)
                .Skip(index * size)
                .Take(size)
                .Include(u => u.Employees)
                .ToListAsync(cancellationToken);

            var profiles = new List<UserProfile>();

            foreach (var user in page)
            {
                var employee = user.Employees.First();
                var roleNames = await _userManager.GetRolesAsync(user);

                profiles.Add(new UserProfile
                {
                    UserId = user.Id,
                    ProfileId = employee.Id,
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    IsActive = user.IsActive,
                    Roles = roleNames.Select(r => new Role { RoleName = r, RoleId = string.Empty }).ToList()
                });
            }

            return (profiles, totalCount);
        }

        
        public async Task<UserProfile?> CreateUserAsync(CreateUserRequest createUserRequest)
        {
            // Start transaction
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                // 1. Create Identity User
                var user = new ApplicationUser
                {
                    UserName = createUserRequest.Email,
                    Email = createUserRequest.Email,
                    PhoneNumber = createUserRequest.PhoneNumber,
                    IsActive = true
                };

                var result = await _userManager.CreateAsync(user, createUserRequest.Password!);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException("Error while creating user identity");
                }

                var employee = new Employee
                {
                    ApplicationUserId = user.Id,
                    DateOfBirth = createUserRequest.DateOfBirth!,
                    GenderId = createUserRequest.Gender,
                    FirstName = createUserRequest.FirstName,
                    LastName = createUserRequest.LastName,
                    PhoneNumber = createUserRequest?.PhoneNumber,

                };

                _dbContext.Employee.Add(employee);
                await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return new UserProfile
                {
                    UserId = user.Id,
                    ProfileId = employee.Id, 
                    FirstName = employee.FirstName,
                    Email = user.Email,
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<UserProfile?> GetUserProfileByUserIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                throw new NotFoundException($"User with ID {userId} not found.");
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var employeeProfile = await _userManager.Users.Include(u => u.Employees).FirstOrDefaultAsync(e => e.Id == userId);

            if (employeeProfile is null)
            {
                throw new NotFoundException($"Employee profile for user ID {userId} not found.");
            }

            var targetProfile = employeeProfile.Employees.First();

            return new UserProfile
            {
                UserId = user.Id,
                Email = user.Email,
                ProfileCreatedAt = user.CreatedAt,
                Address = targetProfile?.Address,
                FirstName = targetProfile?.FirstName,
                LastName = targetProfile?.LastName,
                DateOfBirth = targetProfile?.DateOfBirth.HasValue == true ? DateTime.SpecifyKind(targetProfile.DateOfBirth.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc) : null,
                GenderId = targetProfile?.GenderId,
                PhoneNumber = user?.PhoneNumber,
                Snss = targetProfile?.Ssns,
                ProfileId = targetProfile?.Id ?? throw new NotFoundException("profile is missing Id"),
                Roles = userRoles.Select(r => new Role { RoleId = string.Empty, RoleName = r }).ToList(),

            };
        }

        public async Task<UserProfile> UpdateEmployeeAsync(string userId, UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var user = await _userManager.Users
                    .Include(u => u.Employees)
                    .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

                if (user is null)
                {
                    throw new NotFoundException($"User with ID {userId} not found.");
                }

                var employee = user.Employees.FirstOrDefault();

                if (employee is null)
                {
                    throw new NotFoundException($"Employee profile for user ID {userId} not found.");
                }

                
                user.PhoneNumber = request.PhoneNumber;

                employee.FirstName = request.FirstName;
                employee.LastName = request.LastName;
                employee.DateOfBirth = DateOnly.FromDateTime(request.DateOfBirth);
                employee.GenderId = request.GenderId;
                employee.PhoneNumber = request.PhoneNumber;
                employee.Ssns = request.Snss;
                employee.Address = request.Address;

                var updateResult = await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    var msg = string.Join("; ", updateResult.Errors.Select(e => e.Description));

                    throw new IdentityException(string.IsNullOrEmpty(msg) ? "Failed to update user." : msg);
                }

                if (IsPasswordChangeRequested(request))
                {
                    var validCurrent = await _userManager.CheckPasswordAsync(user, request.CurrentPassword!);

                    if (!validCurrent)
                    {
                        throw new IdentityException("Current password is incorrect.");
                    }

                    var pwdResult = await _userManager.ChangePasswordAsync(user, request.CurrentPassword!, request.NewPassword!);

                    if (!pwdResult.Succeeded)
                    {
                        var pwdMsg = string.Join("; ", pwdResult.Errors.Select(e => e.Description));

                        throw new IdentityException(string.IsNullOrEmpty(pwdMsg) ? "Failed to change password." : pwdMsg);
                    }
                }

                await transaction.CommitAsync(cancellationToken);

                var profile = await GetUserProfileByUserIdAsync(userId);

                return profile!;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);

                throw;
            }
        }

        private static bool IsPasswordChangeRequested(UpdateEmployeeRequest request)
        {
            return !string.IsNullOrWhiteSpace(request.CurrentPassword)
                || !string.IsNullOrWhiteSpace(request.NewPassword)
                || !string.IsNullOrWhiteSpace(request.ConfirmNewPassword);
        }

        private static string EscapeForLikePattern(string value)
        {
            return value
                .Replace("\\", "\\\\", StringComparison.Ordinal)
                .Replace("%", "\\%", StringComparison.Ordinal)
                .Replace("_", "\\_", StringComparison.Ordinal);
        }


    }
}
