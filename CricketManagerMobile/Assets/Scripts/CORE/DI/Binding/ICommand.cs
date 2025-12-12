namespace CORE.DI
{
    /// <summary>
    /// Strongly-typed command contract.
    /// </summary>
    public interface ICommand<T>
    {
        void Execute(T payload);
    }
}
