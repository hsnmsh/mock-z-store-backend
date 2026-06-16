using MockZStore.BuildingBlocks.Abstractions.Cqrs;


namespace MockZStore.Modules.Identity.Service.Features.CreateEmployee
{
    public record CreateEmployeeCommand : ICommand<CreateEmployeeResponseDto>
    {
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required string Email { get; init; }
        public required string Password { get; init; }
        public required string ConfirmPassword { get; init; }
        public required string PhoneNumber { get; init; }
        public string? Gender { get; init; }
        public DateTime? DateOfBirth { get; init; }
    }
}
