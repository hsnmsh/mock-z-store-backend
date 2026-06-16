using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.Identity.Templates.Models
{
    public class EmployeeRequestResetPasswordModel : BaseViewModel
    {
        public required string ResetPasswordPageUrl { get; set; }
    }
}
