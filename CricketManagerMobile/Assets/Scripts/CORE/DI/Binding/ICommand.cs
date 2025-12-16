namespace CORE.DI
{
    /// <summary>
    /// Strongly-typed command contract.
    /// </summary>
    public interface ICommand<T>
    {
        void Execute(T payload);
    }

    /// <summary>
    /// Command contract for events without a payload.
    /// </summary>
    public interface ICommand
    {
        void Execute();
    }
}
