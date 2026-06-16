using MockZStore.Modules.Identity.Service.Models;

namespace MockZStore.Modules.Identity.Service.Repositories
{
    public interface IUserServiceRepository
    {
        Task<(IEnumerable<UserProfile>, int TotalCount)> GetEmployeesAsync(string? searchKey, int index, int size, CancellationToken cancellationToken = default);

        Task<Models.UserProfile?> CreateUserAsync(CreateUserRequest createUserRequest);

        Task<Models.UserProfile?> GetUserProfileByUserIdAsync(string userId);

        Task<UserProfile> UpdateEmployeeAsync(string userId, UpdateEmployeeRequest request, CancellationToken cancellationToken = default);
    }
}
