using System.Collections.Generic;

namespace CORE.DI.Context
{

    public abstract class CoreContext : ViewContext
    {
        protected InjectionBinder InjectionBinder { get; set; }
        protected CommandBinder CommandBinder { get; set; }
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
            CommandBinder = new CommandBinder(InjectionBinder);
            DataBinder = new DataBinder(InjectionBinder);
            InjectionBinder.BindSingleton(CommandBinder);
            InjectionBinder.BindSingleton(DataBinder);
            MapBindings();
            CoreCreator.SetBinder(SubscribeView);
            ScanAndRegisterSceneViews(SubscribeView);
            OnInitializeComplete();
        }

        protected virtual void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                DataBinder?.SaveAll();
            }
        }

        protected virtual void OnApplicationQuit()
        {
            DataBinder?.SaveAll();
        }

        protected virtual void OnDisable()
        {
            DataBinder?.SaveAll();
        }

        private void OnDestroy()
        {
            UnSubscribeViews();
        }

    }

}
