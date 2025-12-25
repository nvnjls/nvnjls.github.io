using System;
using System.Linq;
using System.Threading.Tasks;

namespace CORE.DI.CustomEvents
{
    /// <summary>
    /// Base strongly-typed event that supports listener management and dispatching.
    /// </summary>
    public class CoreEvent<T>
    {
        private event Action<T> _listeners;
        private event Func<T, Task> _asyncListeners;

        public void AddListener(Action<T> listener)
        {
            if (listener == null)
                throw new ArgumentNullException(nameof(listener), "Listener cannot be null.");

            if (HasListener(listener))
                return;

            _listeners += listener;
        }

        public void RemoveListener(Action<T> listener)
        {
            if (listener == null)
                throw new ArgumentNullException(nameof(listener), "Listener cannot be null.");

            _listeners -= listener;
        }

        public void RemoveAllListeners()
        {
            _listeners = null;
        }

        public void AddAsyncListener(Func<T, Task> listener)
        {
            if (listener == null)
                throw new ArgumentNullException(nameof(listener), "Listener cannot be null.");

            if (HasAsyncListener(listener))
                return;

            _asyncListeners += listener;
        }

        public void RemoveAsyncListener(Func<T, Task> listener)
        {
            if (listener == null)
                throw new ArgumentNullException(nameof(listener), "Listener cannot be null.");

            _asyncListeners -= listener;
        }

        public void RemoveAllAsyncListeners()
        {
            _asyncListeners = null;
        }

        public void Dispatch(T payload)
        {
            var handlers = _listeners;
            handlers?.Invoke(payload);

            _ = InvokeAsyncListeners(payload);
        }

        public void Fire(T payload)
        {
            Dispatch(payload);
        }

        public async Task DispatchAsync(T payload)
        {
            var handlers = _listeners;
            handlers?.Invoke(payload);
            await InvokeAsyncListeners(payload);
        }

        public bool HasListener(Action<T> listener)
        {
            if (_listeners == null)
                return false;

            return _listeners.GetInvocationList().Contains(listener);
        }

        public bool HasAsyncListener(Func<T, Task> listener)
        {
            if (_asyncListeners == null)
                return false;

            return _asyncListeners.GetInvocationList().Contains(listener);
        }

        private async Task InvokeAsyncListeners(T payload)
        {
            var handlers = _asyncListeners;
            if (handlers == null)
            {
                return;
            }

            foreach (Func<T, Task> listener in handlers.GetInvocationList())
            {
                await listener(payload);
            }
        }
    }

    public class CoreEvent
    {
        private event Action _listeners;
        private event Func<Task> _asyncListeners;

        public void AddListener(Action listener)
        {
            if (listener == null)
                throw new ArgumentNullException(nameof(listener), "Listener cannot be null.");

            if (HasListener(listener))
                return;

            _listeners += listener;
        }

        public void RemoveListener(Action listener)
        {
            if (listener == null)
                throw new ArgumentNullException(nameof(listener), "Listener cannot be null.");

            _listeners -= listener;
        }

        public void RemoveAllListeners()
        {
            _listeners = null;
        }

        public void Dispatch()
        {
            var handlers = _listeners;
            handlers?.Invoke();

            _ = InvokeAsyncListeners();
        }

        public void Fire()
        {
            Dispatch();
        }

        public async Task DispatchAsync()
        {
            var handlers = _listeners;
            handlers?.Invoke();
            await InvokeAsyncListeners();
        }

        public bool HasListener(Action listener)
        {
            if (_listeners == null)
                return false;

            foreach (var existing in _listeners.GetInvocationList())
            {
                if (existing == (Delegate)listener)
                {
                    return true;
                }
            }

            return false;
        }

        public void AddAsyncListener(Func<Task> listener)
        {
            if (listener == null)
                throw new ArgumentNullException(nameof(listener), "Listener cannot be null.");

            if (HasAsyncListener(listener))
                return;

            _asyncListeners += listener;
        }

        public void RemoveAsyncListener(Func<Task> listener)
        {
            if (listener == null)
                throw new ArgumentNullException(nameof(listener), "Listener cannot be null.");

            _asyncListeners -= listener;
        }

        public void RemoveAllAsyncListeners()
        {
            _asyncListeners = null;
        }

        public bool HasAsyncListener(Func<Task> listener)
        {
            if (_asyncListeners == null)
                return false;

            return _asyncListeners.GetInvocationList().Contains(listener);
        }

        private async Task InvokeAsyncListeners()
        {
            var handlers = _asyncListeners;
            if (handlers == null)
            {
                return;
            }

            foreach (Func<Task> listener in handlers.GetInvocationList())
            {
                await listener();
            }
        }
    }
}
