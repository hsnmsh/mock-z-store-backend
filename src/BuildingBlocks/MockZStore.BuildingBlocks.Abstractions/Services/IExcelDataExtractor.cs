namespace MockZStore.BuildingBlocks.Abstractions.Services
{
    public interface IExcelDataExtractor<T>
    {
        Task<IReadOnlyList<T>> ExtractAsync
        (
            Stream excelStream,
            CancellationToken cancellationToken = default
        );
    }
}
