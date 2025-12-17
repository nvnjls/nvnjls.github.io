using CORE.DI.Context;
using CustomEvents;

namespace Game
{
    public class GameBootstrapper : CoreContext
    {
        public override void MapBindings()
        {
            DataBinder.Bind<UserDataModel>().ToDataAt("Json/System/UserData");
            CommandBinder.BindEvent<CountrySelectedEvent>().To<CountrySelectedCommand>();
            CommandBinder.BindEvent<MascotSelectedEvent>().To<MascotSelectedCommand>();
            CommandBinder.BindEvent<CitySelectedEvent>().To<CitySelectedCommand>();
            CommandBinder.BindEvent<TeamSuffixSelectedEvent>().To<TeamSuffixSelectedCommand>();
            CommandBinder.BindEvent<StartGameEvent>().To<StartGameCommand>();

        }

        public void Start()
        {
            var startGameEvent = InjectionBinder.Resolve<StartGameEvent>();
            var UserDataModel = InjectionBinder.Resolve<UserDataModel>();
            startGameEvent.Dispatch(UserDataModel);
        }
    }
}


