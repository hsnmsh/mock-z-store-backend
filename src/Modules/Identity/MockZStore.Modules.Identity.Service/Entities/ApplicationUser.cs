using Microsoft.AspNetCore.Identity;

namespace MockZStore.Modules.Identity.Service.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; } 
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; } 
        public bool IsActive { get; set; }

        public virtual ICollection<Employee> Employees { get; set; } = default!;
    }
}
