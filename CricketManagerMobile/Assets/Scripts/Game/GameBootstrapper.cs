using CORE.DI.Context;
using CustomEvents;

namespace Game
{
    public class GameBootstrapper : CoreContext
    {
        public override void MapBindings()
        {
            DataBinder.Bind<UserDataModel>().ToDataAt("Json/System/UserData");
            CommandBinder.Bind<CountrySelectedEvent, string>()
                .To<CountrySelectedCommand>();
            CommandBinder.Bind<MascotSelectedEvent, string>().To<MascotSelectedCommand>();
            CommandBinder.Bind<CitySelectedEvent, CitySelectionPayload>().To<CitySelectedCommand>();
            CommandBinder.Bind<TeamSuffixSelectedEvent, string>().To<TeamSuffixSelectedCommand>();
            CommandBinder.Bind<StartGameEvent, string>().To<StartGameCommand>();

        }

        public override void OnInitialize()
        {
            var startGameEvent = InjectionBinder.Resolve<StartGameEvent>();
            startGameEvent.Dispatch("this");
        }
    }
}
