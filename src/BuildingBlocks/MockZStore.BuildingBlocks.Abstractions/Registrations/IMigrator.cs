using Microsoft.Extensions.Hosting;

namespace MockZStore.BuildingBlocks.Abstractions.Registrations
{
    public interface IMigrator
    {
        public void MigrateDatabase(IHost host);
    }
}
