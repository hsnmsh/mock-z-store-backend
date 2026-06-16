namespace MockZStore.BuildingBlocks.Notifications.Utils
{
    public class Helpers
    {
        public static string GenerateBase64StringFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file at path '{filePath}' was not found.");
            }

            byte[] fileBytes = File.ReadAllBytes(filePath);
            return Convert.ToBase64String(fileBytes);
        }
    }
}
