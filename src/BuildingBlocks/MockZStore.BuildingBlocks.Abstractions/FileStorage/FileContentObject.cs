namespace MockZStore.BuildingBlocks.Abstractions.FileStorage
{
    public class FileContentObject
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public Stream Content { get; set; } = Stream.Null;
    }
}
