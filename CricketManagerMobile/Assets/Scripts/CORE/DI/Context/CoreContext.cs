using System.Collections.Generic;

namespace CORE.DI.Context
{

    public abstract class CoreContext : ViewContext
    {
        protected InjectionBinder InjectionBinder { get; set; }
        protected EventBinder EventBinder { get; set; }
        protected DataBinder DataBinder { get; set; }

        public void SubscribeView(View view)
        {
            SubscribeForLifeCycleUpdates(view);
            InjectionBinder.InjectPropertiesInto(view);
            // Make scene view instances available for injection 
            if (!InjectionBinder.IsBound(view.GetType()))
            {
                InjectionBinder.BindSingleton(view.GetType(), view);
            }
            view.BindEvents();
        }

        public void UnSubscribeViews()
        {
            HashSet<View> tempHash = new(ViewSubscriptions);
            foreach (View v in tempHash)
            {
                if (v != null)
                {
                    UnsubscribeForLifeCycleUpdates(v);
                }
            }
        }

        public abstract void MapBindings();
        public virtual void OnInitializeComplete()
        {

        }

        private void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            InjectionBinder = new();
            EventBinder = new EventBinder(InjectionBinder);
            DataBinder = new DataBinder(InjectionBinder);
            InjectionBinder.BindSingleton(EventBinder);
            InjectionBinder.BindSingleton(DataBinder);
            MapBindings();
            CoreCreator.SetBinder(SubscribeView);
            ScanAndRegisterSceneViews(SubscribeView);
            OnInitializeComplete();
        }

        private void OnDestroy()
        {
            UnSubscribeViews();
        }

    }

}
