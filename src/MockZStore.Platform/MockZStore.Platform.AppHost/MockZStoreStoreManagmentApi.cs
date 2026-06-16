namespace MockZStore.Platform.AppHost
{
    // Minimal concrete project metadata type.
    // - Must implement Aspire.Hosting.IProjectMetadata to satisfy CS0311.
    // - Must have a public parameterless constructor to satisfy CS0310.
    //
    // If IProjectMetadata contains required members, implement them here.
    public class MockZStore_StoreManagmentApi : IProjectMetadata
    {
        // Public parameterless constructor
        public MockZStore_StoreManagmentApi()
        {
            // Initialize metadata as needed. Assign instance property expected by IProjectMetadata.
            ProjectPath = "../src/Apps/MockZStore.StoreManagmentApi";
        }

        // Instance property to satisfy IProjectMetadata.ProjectPath
        public string ProjectPath { get; }

        // If IProjectMetadata contains members, implement them below.
        // For example (UNCOMMENT and adjust if required by the interface):
        //
        // public string Name => "MockZStore.StoreManagmentApi";
        // public Version Version => new Version(1,0,0);
    }
}
