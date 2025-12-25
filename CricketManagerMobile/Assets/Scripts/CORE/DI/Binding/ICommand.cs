using System.Threading.Tasks;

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

    /// <summary>
    /// Async command contract with a payload.
    /// </summary>
    public interface ICommandAsync<T>
    {
        Task ExecuteAsync(T payload);
    }

    /// <summary>
    /// Async command contract without a payload.
    /// </summary>
    public interface ICommandAsync
    {
        Task ExecuteAsync();
    }
}
