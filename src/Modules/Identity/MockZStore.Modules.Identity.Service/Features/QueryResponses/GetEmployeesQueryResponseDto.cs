namespace MockZStore.Modules.Identity.Service.Features.QueryResponses
{
    public record GetEmployeesQueryResponseDto
    (
        IEnumerable<EmployeeDto> Employees
    );
  

    public record EmployeeDto
    (
        string UserId,
        string ProfileId,
        string FullName,
        string Email,
        bool IsActive,
        IEnumerable<string> Roles
    );
}
