namespace MockZStore.BuildingBlocks.Abstractions.Factories
{
    public interface IFactoryObject<T> where T : class
    {
        T Create();
    }
}
