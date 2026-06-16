using System.Text.Json;

namespace MockZStore.Modules.Identity.Service.Models
{
    public class UserProfile
    {
        // Profile columns
        public string ProfileId { get; set; } = string.Empty;

        public string? UserId { get; set; } = string.Empty;

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public int? GenderId { get; set; }

        public string? Address { get; set; }

        public DateTimeOffset? ProfileCreatedAt { get; set; }

        public string? AuthId { get; set; }

        public string? Email { get; set; }

        public DateTimeOffset? AuthCreatedAt { get; set; }

        public DateTimeOffset? EmailConfirmedAt { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Snss { get; set; }

        public IEnumerable<Role> Roles { get; set; } = [];

        public bool IsActive { get; set; }

        public string FullName => $"{FirstName ?? string.Empty} {LastName ?? string.Empty}".Trim();
    }

    public class Role
    {
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
    }
}