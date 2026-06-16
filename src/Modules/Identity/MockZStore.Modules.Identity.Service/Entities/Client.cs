using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.Identity.Service.Entities
{
    public class Client : BaseEntity<int>
    {
        public string? ClientName { get; set; }
        public string? ClientId { get; set; }
        public string? ClientSecret { get; set; }

        public string? EncryptionKey { get; set; }
        public string? MetaData { get; set; }

    }
}
