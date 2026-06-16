namespace MockZStore.Modules.Identity.Service.Models;

public class UpdateEmployeeRequest
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required DateTime DateOfBirth { get; init; }
    public int GenderId { get; init; }
    public required string PhoneNumber { get; init; }
    public string? Snss { get; init; }
    public string? Address { get; init; }
    public string? CurrentPassword { get; init; }
    public string? NewPassword { get; init; }
    public string? ConfirmNewPassword { get; init; }
}
