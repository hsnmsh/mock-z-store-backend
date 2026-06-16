using System.Text.Json;

namespace MockZStore.BuildingBlocks.Infrastructure.Extensions
{
    public static class StringExtension
    {
        public static bool IsJson(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            try
            {
                JsonDocument.Parse(text);
                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }
    }
}
