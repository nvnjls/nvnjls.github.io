using CORE.DI.Context;
using CustomEvents;

namespace UI
{
    public class UIController : CoreContext
    {
        public override void MapBindings()
        {
            CommandBinder.Bind<CountrySelectedEvent, string>()
                .To<CountrySelectedCommand>();
            CommandBinder.Bind<MascotSelectedEvent, string>().To<MascotSelectedCommand>();
            CommandBinder.Bind<CitySelectedEvent, CitySelectionPayload>().To<CitySelectedCommand>();
            CommandBinder.Bind<TeamSuffixSelectedEvent, string>().To<TeamSuffixSelectedCommand>();
        }

        public override void OnInitialize()
        {

        }
    }
}
