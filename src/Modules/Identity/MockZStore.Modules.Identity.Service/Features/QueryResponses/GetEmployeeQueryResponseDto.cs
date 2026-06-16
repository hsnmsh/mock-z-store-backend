namespace MockZStore.Modules.Identity.Service.Features.QueryResponses
{
    public record GetEmployeeQueryResponseDto
    (
        string UserId,
        string ProfileId,
        string FirstName,
        string LastName,
        DateTime DateOfBirth,
        int GenderId,
        string PhoneNumber,
        string Email,
        string Snss,
        string Address
    );

}
