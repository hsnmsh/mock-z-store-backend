using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.Identity.Templates.Models
{
    public class EmployeeSwitchStatusModel: BaseViewModel
    {
        public bool IsActive { get; set; }

        public string? PortalUrl { get; set; }
    }
}
