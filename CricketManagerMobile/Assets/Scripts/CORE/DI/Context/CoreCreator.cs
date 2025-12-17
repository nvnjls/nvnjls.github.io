using System;
using UnityEngine;

namespace CORE.DI
{
    public static class CoreCreator
    {
        private static Action<View> SubscribeViewDelegate;

        // Nested class for restricted access
        internal static void SetBinder(Action<View> SubscribeView)
        {
            SubscribeViewDelegate = SubscribeView;

        }

        public static T Instantiate<T>(GameObject prefab, Transform parent = null) where T : View
        {
            if (SubscribeViewDelegate == null)
            {
                throw new System.InvalidOperationException("InjectionBinder is not set. set binder in CoreContext first.");
            }

            var instanceRoot = UnityEngine.Object.Instantiate(prefab, parent);

            // Inject and subscribe every View in the instantiated hierarchy, not just the root.
            var views = instanceRoot.GetComponentsInChildren<View>(true);
            foreach (var view in views)
            {
                SubscribeViewDelegate(view);
            }

            var instance = instanceRoot.GetComponentInChildren<T>(true);
            if (instance == null)
            {
                throw new System.InvalidOperationException($"Prefab does not contain a component of type {typeof(T).Name}.");
            }

            return instance;
        }
    }
}

