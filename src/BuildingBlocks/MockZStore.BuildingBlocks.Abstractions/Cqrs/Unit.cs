namespace MockZStore.BuildingBlocks.Abstractions.Cqrs;

/// <summary>
/// Unit type used for commands that do not return a value.
/// </summary>
public readonly struct Unit
{
    public static readonly Unit Value = default;
}
