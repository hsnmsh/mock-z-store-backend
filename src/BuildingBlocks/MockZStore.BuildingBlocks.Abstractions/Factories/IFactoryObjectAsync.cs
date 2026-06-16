namespace MockZStore.BuildingBlocks.Abstractions.Factories
{
    public interface IFactoryObjectAsync<T> where T : class
    {
        Task<T> CreateAsync();
    }
}
