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
            DataBinder.Bind<SeasonState>().ToDataAt("Json/System/SeasonState");
            DataBinder.Bind<PlayerStatsList>().ToDataAt("Json/System/PlayerStats");
            InjectionBinder.BindSingleton(new WorldGenerationService());
            InjectionBinder.BindSingleton(new ScheduleGenerationService());
            InjectionBinder.BindSingleton(new SeasonProgressionService());
            InjectionBinder.BindSingleton(new SimulationState());
            InjectionBinder.BindSingleton(new LiveMatchControls());
            EventBinder.BindEvent<SetupGameEvent>().To<SetupGameCommand>();
            EventBinder.BindEvent<CountrySelectedEvent>().To<CountrySelectedCommand>();
            EventBinder.BindEvent<TeamSelectedEvent>().To<TeamSelectedCommand>().To<GenerateWorldCommand>();
            EventBinder.BindEvent<GenerateScheduleEvent>().To<GenerateScheduleCommand>();
            EventBinder.BindEvent<SimulateLeagueBetweenEvent>().ToAsync<ContinueLeagueSimulationCommand>();
            EventBinder.BindEvent<StartMatchSimulationEvent>().ToAsync<StartMatchSimulationCommand>();
            EventBinder.BindEvent<StartUserMatchEvent>();
            EventBinder.BindEvent<StartUserMatchSimulationEvent>().ToAsync<StartUserMatchSimulationCommand>();
            EventBinder.BindEvent<UserMatchCompletedEvent>();
            EventBinder.BindEvent<MatchSimulationProgressEvent>();
            EventBinder.BindEvent<LeagueSimulationProgressEvent>();
            EventBinder.BindEvent<AdvanceGameEvent>().To<AdvanceGameCommand>();
            EventBinder.BindEvent<StartGameEvent>().To<StartGameCommand>();
            EventBinder.BindEvent<SimulateOtherLeaguesEvent>().To<SimulateOtherLeaguesCommand>();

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
