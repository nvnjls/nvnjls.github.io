using System;
using System.Collections.Generic;
using CORE.DI.CustomEvents;
using UnityEngine;

namespace CORE.DI
{
    public class View : MonoBehaviour
    {
        private readonly List<Action> _unbinders = new();

        public virtual void OnUpdate()
        {

        }

        public virtual void OnLateUpdate()
        {
        }

        public virtual void OnFixedUpdate()
        {
        }

        public virtual void BindEvents()
        {

        }

        protected void BindEvent<T>(CoreEvent<T> evt, Action<T> handler)
        {
            if (evt == null || handler == null)
                return;

            if (evt.HasListener(handler))
                return;

            evt.AddListener(handler);
            _unbinders.Add(() => evt.RemoveListener(handler));
        }

        protected void BindEvent(CoreEvent evt, Action handler)
        {
            if (evt == null || handler == null)
                return;

            if (evt.HasListener(handler))
                return;

            evt.AddListener(handler);
            _unbinders.Add(() => evt.RemoveListener(handler));
        }

        protected virtual void OnDisable()
        {
            UnbindAll();
        }

        private void UnbindAll()
        {
            foreach (var unbind in _unbinders)
            {
                unbind();
            }
            _unbinders.Clear();
        }
    }
}
