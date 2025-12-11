using CORE.DI.Context;
using CustomEvents;

namespace UI
{
    public class UIController : CoreContext
    {
        public override void MapBindings()
        {
            InjectionBinder.BindSingleton<ICountrySelectedEvent, CountrySelectedEvent>();
        }

        public override void OnInitialize()
        {

        }
    }
}

