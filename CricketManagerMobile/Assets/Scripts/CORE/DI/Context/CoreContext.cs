using System.Collections.Generic;

namespace CORE.DI.Context
{

    public abstract class CoreContext : ViewContext
    {
        protected InjectionBinder InjectionBinder { get; set; }
        protected CommandBinder CommandBinder { get; set; }

        public void SubscribeView(View view)
        {
            SubscribeForLifeCycleUpdates(view);
            InjectionBinder.InjectPropertiesInto(view);
            // Make scene view instances available for injection into commands and other consumers.
            if (!InjectionBinder.IsBound(view.GetType()))
            {
                InjectionBinder.BindSingleton(view.GetType(), view);
            }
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
        public abstract void OnInitialize();

        private void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            InjectionBinder = new();
            CommandBinder = new CommandBinder(InjectionBinder);
            InjectionBinder.BindSingleton(CommandBinder);
            CoreCreator.SetBinder(SubscribeView);
            MapBindings();
            ScanAndRegisterSceneViews(SubscribeView);
            OnInitialize();
        }

        private void OnDestroy()
        {
            UnSubscribeViews();
        }

    }

}
