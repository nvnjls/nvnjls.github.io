using System;

namespace CORE.DI.CustomEvents
{
    /// <summary>
    /// Base event that dispatches without a payload.
    /// </summary>
    public class BaseCoreEventNoPayload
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
