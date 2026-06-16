using Microsoft.AspNetCore.Http;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Exceptions;
using MockZStore.Modules.Identity.Service.Features.QueryResponses;
using MockZStore.Modules.Identity.Service.Repositories;
using System.Security.Claims;

namespace MockZStore.Modules.Identity.Service.Features.GetEmployee
{
    public class GetEmployeeQueryHandler : IQueryHandler<GetEmployeeQuery, GetEmployeeQueryResponseDto>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserServiceRepository _userServiceRepository;

        public GetEmployeeQueryHandler(IHttpContextAccessor httpContextAccessor, IUserServiceRepository userServiceRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _userServiceRepository = userServiceRepository;
        }
        public async Task<GetEmployeeQueryResponseDto> HandleAsync(GetEmployeeQuery query, CancellationToken cancellationToken = default)
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null) 
            {
                throw new IdentityException("User is not authorized to access this resource");
            }

            var userProfile = await _userServiceRepository.GetUserProfileByUserIdAsync(userId);

            if (userProfile is null) 
            {
                throw new NotFoundException("User not found");
            }

            return new GetEmployeeQueryResponseDto
            (
                userProfile.UserId!,
                userProfile.ProfileId!,
                userProfile.FirstName!,
                userProfile.LastName!,
                userProfile.DateOfBirth!.Value,
                userProfile.GenderId!.Value,
                userProfile.PhoneNumber!,
                userProfile.Email!,
                userProfile.Snss!,
                userProfile.Address!
            );

        }
    }
}
