using CORE.DI.Context;
using CustomEvents;
using Game.Generation;
using CricketSim.Model;

namespace Game
{
    public class GameBootstrapper : CoreContext
    {
        public override void MapBindings()
        {
            DataBinder.Bind<UserDataModel>().ToDataAt("Json/System/UserData");
            DataBinder.Bind<WorldState>().ToDataAt("Json/System/WorldState");
            InjectionBinder.BindSingleton(new WorldGenerationService());
            EventBinder.BindEvent<SetupGameEvent>().To<SetupGameCommand>();
            EventBinder.BindEvent<CountrySelectedEvent>().To<CountrySelectedCommand>();
            EventBinder.BindEvent<TeamSelectedEvent>().To<TeamSelectedCommand>().To<GenerateWorldCommand>();
            EventBinder.BindEvent<StartGameEvent>().To<StartGameCommand>();

        }

        public void Start()
        {
            var startGameEvent = InjectionBinder.Resolve<StartGameEvent>();
            var userDataModel = InjectionBinder.Resolve<UserDataModel>();
            var worldState = InjectionBinder.Resolve<WorldState>();
            startGameEvent.Dispatch(new StartGamePayload(userDataModel, worldState));
        }
    }
}


