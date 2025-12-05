using Core.DI;

namespace Core
{
    public class Bootstrapper
    {
        private readonly InjectionBinder _injectionBinder = new();

        public Bootstrapper()
        {
            ConfigureBindings();
        }

        private void ConfigureBindings()
        {
            var config = new CricketSim.GameConfig();
            var randomizer = new CricketSim.Randomizer(config.RandomSeed);
            var rulesRegistry = new CricketSim.RulesRegistry(config);
            var leagueScheduler = new CricketSim.LeagueScheduler(rulesRegistry);
            var championsLeagueScheduler = new CricketSim.ChampionsLeagueScheduler(config, randomizer);
            var leagueSeasonRunner = new CricketSim.LeagueSeasonRunner(config, rulesRegistry, leagueScheduler, randomizer);
            var championsLeagueRunner = new CricketSim.ChampionsLeagueRunner(championsLeagueScheduler, randomizer);
            var seasonSimulator = new CricketSim.SeasonSimulator(config, rulesRegistry, leagueScheduler, leagueSeasonRunner, championsLeagueRunner);
            var simulationRunner = new CricketSim.SimulationRunner(seasonSimulator);

            _injectionBinder.BindSingleton<CricketSim.IGameConfig>(config);
            _injectionBinder.BindSingleton<CricketSim.IRandomizer>(randomizer);
            _injectionBinder.BindSingleton<CricketSim.IRulesRegistry>(rulesRegistry);
            _injectionBinder.BindSingleton<CricketSim.ILeagueScheduler>(leagueScheduler);
            _injectionBinder.BindSingleton<CricketSim.IChampionsLeagueScheduler>(championsLeagueScheduler);
            _injectionBinder.BindSingleton<CricketSim.ILeagueSeasonRunner>(leagueSeasonRunner);
            _injectionBinder.BindSingleton<CricketSim.IChampionsLeagueRunner>(championsLeagueRunner);
            _injectionBinder.BindSingleton<CricketSim.ISeasonSimulator>(seasonSimulator);
            _injectionBinder.BindSingleton(simulationRunner);
        }

        public T Resolve<T>()
        {
            return _injectionBinder.Resolve<T>();
        }

        public void RunSimulation(int startYear = 2010, int endYear = 2015)
        {
            Resolve<CricketSim.SimulationRunner>().Run(startYear, endYear);
        }
    }
}
