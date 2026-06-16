using Microsoft.AspNetCore.Http;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Exceptions;
using MockZStore.Modules.Identity.Service.Features.QueryResponses;
using MockZStore.Modules.Identity.Service.Models;
using MockZStore.Modules.Identity.Service.Repositories;
using System.Security.Claims;

namespace MockZStore.Modules.Identity.Service.Features.UpdateEmployee;

public class UpdateEmployeeCommandHandler : ICommandHandler<UpdateEmployeeCommand, GetEmployeeQueryResponseDto>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUserServiceRepository _userServiceRepository;

    public UpdateEmployeeCommandHandler(IHttpContextAccessor httpContextAccessor, IUserServiceRepository userServiceRepository)
    {
        _httpContextAccessor = httpContextAccessor;
        _userServiceRepository = userServiceRepository;
    }

    public async Task<GetEmployeeQueryResponseDto> HandleAsync(UpdateEmployeeCommand command, CancellationToken cancellationToken = default)
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
        {
            throw new IdentityException("User is not authorized to access this resource");
        }

        var request = new UpdateEmployeeRequest
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            DateOfBirth = command.DateOfBirth,
            GenderId = command.GenderId,
            PhoneNumber = command.PhoneNumber,
            Snss = command.Snss,
            Address = command.Address,
            CurrentPassword = command.CurrentPassword,
            NewPassword = command.NewPassword,
            ConfirmNewPassword = command.ConfirmNewPassword
        };

        var userProfile = await _userServiceRepository.UpdateEmployeeAsync(userId, request, cancellationToken);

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
