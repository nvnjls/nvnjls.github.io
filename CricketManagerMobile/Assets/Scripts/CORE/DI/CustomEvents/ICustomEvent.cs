namespace CORE.DI.Events
{
    /// <summary>
    /// Base contract for custom events across the game.
    /// Implementors fire strongly-typed payloads.
    /// </summary>
    public interface ICustomEvent<T>
    {
        void Fire(T payload);
    }
}
