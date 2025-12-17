using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CORE.DI.Context
{
    /// <summary>
    /// Manages lifecycle updates for subscribed View objects using HashSet for better performance.
    /// </summary>
    public class ViewContext : MonoBehaviour
    {
        protected HashSet<View> ViewSubscriptions = new();

        protected void ScanAndRegisterSceneViews(Action<View> subscribeForInjection)
        {
            ViewSubscriptions = FindObjectsByType<View>(FindObjectsInactive.Include, FindObjectsSortMode.None).ToHashSet();
            foreach (View view in ViewSubscriptions)
            {
                subscribeForInjection(view);
            }
        }

        private void Update()
        {
            foreach (var view in ViewSubscriptions)
            {
                view.OnUpdate();
            }
        }

        private void LateUpdate()
        {
            foreach (var view in ViewSubscriptions)
            {
                view.OnLateUpdate();
            }
        }

        private void FixedUpdate()
        {
            foreach (var view in ViewSubscriptions)
            {
                view.OnFixedUpdate();
            }
        }

        public void SubscribeForLifeCycleUpdates(View view)
        {
            if (view == null)
                throw new System.ArgumentNullException(nameof(view), "View cannot be null.");

            // HashSet ensures no duplicates, so no need to check explicitly
            ViewSubscriptions.Add(view);
        }

        public void UnsubscribeForLifeCycleUpdates(View view)
        {
            if (view == null)
                throw new System.ArgumentNullException(nameof(view), "View cannot be null.");

            ViewSubscriptions.Remove(view);
        }
    }
}
