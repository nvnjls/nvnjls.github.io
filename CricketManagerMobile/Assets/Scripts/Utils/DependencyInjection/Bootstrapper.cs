
using UnityEngine;

namespace Utils.DI
{
    public abstract class Bootstrapper : MonoBehaviour
    {
        internal readonly InjectionBinder InjectionBinder = new();


        protected virtual void Awake()
        {
            DontDestroyOnLoad(gameObject);
            Initialize();
        }

        public void Initialize()
        {
            PreBindings();
            ConfigureBindings();
            PostBindings();
        }

        public abstract void PostBindings();
        public abstract void PreBindings();
        public abstract void ConfigureBindings();
    }
}


