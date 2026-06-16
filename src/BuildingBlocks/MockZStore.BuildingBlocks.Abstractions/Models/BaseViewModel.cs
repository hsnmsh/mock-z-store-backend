namespace MockZStore.BuildingBlocks.Abstractions.Models
{
    public class BaseViewModel
    {
        public string RecipientName { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Base64Image { get; set; } = string.Empty;
    }
}
