namespace MockZStore.Modules.Identity.Service.Models
{
    public class CreateUserRequest
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? Email { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;

        public int Gender { get; set; }

        public string? Address { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

    }
}
