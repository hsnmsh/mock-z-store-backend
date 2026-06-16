using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.Identity.Service.Entities
{
    public class Employee : BaseEntity<string>
    {

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public int GenderId { get; set; }

        public Gender Gender { get; set; } = default!;

        public string? Address { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Ssns { get; set; }

        public string ApplicationUserId { get; set; } = default!;

        public ApplicationUser ApplicationUser { get; set; } = default!;
    }
}
