using System;
using System.Linq;

namespace CORE.DI.CustomEvents
{
    /// <summary>
    /// Base strongly-typed event that supports listener management and dispatching.
    /// </summary>
    public class CoreEvent<T>
    {
        private event Action<T> _listeners;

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

        public void Dispatch(T payload)
        {
            var handlers = _listeners;
            handlers?.Invoke(payload);
        }

        public void Fire(T payload)
        {
            Dispatch(payload);
        }

        public bool HasListener(Action<T> listener)
        {
            if (_listeners == null)
                return false;

            return _listeners.GetInvocationList().Contains(listener);
        }
    }

    public class CoreEvent
    {
        private event Action _listeners;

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
        }

        public void Fire()
        {
            Dispatch();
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
    }
}
