namespace MockZStore.BuildingBlocks.Abstractions.Notifications
{
    public class EmailSettings
    {
        public string HostName { get; set; } = string.Empty;
        public int Port { get; set; } 
        public bool EnableSsl { get; set; } = false;
        public bool UseDefaultCred { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string DirectoryPath { get; set; } = string.Empty;
    }
}
