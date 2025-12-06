using Utils.DI;
using Utils.Randomness;

namespace Utils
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
            var config = new CricketSim.Config.GameConfig();
            var randomizer = new RandomEngine(config.RandomSeed);
            var logger = new Utils.Logging.UnityLogger();
            var rulesRegistry = new CricketSim.Config.RulesRegistry(config);
            var leagueScheduler = new CricketSim.Scheduling.LeagueScheduler(config, rulesRegistry);
            var championsLeagueScheduler = new CricketSim.Scheduling.ChampionsLeagueScheduler(config, randomizer);
            var leagueSeasonRunner = new CricketSim.Simulation.LeagueSeasonRunner(config, rulesRegistry, leagueScheduler, randomizer, logger);
            var championsLeagueRunner = new CricketSim.Simulation.ChampionsLeagueRunner(championsLeagueScheduler, randomizer, config, logger);
            var seasonSimulator = new CricketSim.Simulation.SeasonSimulator(config, rulesRegistry, leagueScheduler, leagueSeasonRunner, championsLeagueRunner, logger);
            var simulationRunner = new CricketSim.Simulation.SimulationRunner(seasonSimulator);

            _injectionBinder.BindSingleton<CricketSim.Config.IGameConfig>(config);
            _injectionBinder.BindSingleton<Utils.Randomness.IRandomizer>(randomizer);
            _injectionBinder.BindSingleton<CricketSim.Config.IRulesRegistry>(rulesRegistry);
            _injectionBinder.BindSingleton<CricketSim.Scheduling.ILeagueScheduler>(leagueScheduler);
            _injectionBinder.BindSingleton<CricketSim.Scheduling.IChampionsLeagueScheduler>(championsLeagueScheduler);
            _injectionBinder.BindSingleton<CricketSim.Simulation.ILeagueSeasonRunner>(leagueSeasonRunner);
            _injectionBinder.BindSingleton<CricketSim.Simulation.IChampionsLeagueRunner>(championsLeagueRunner);
            _injectionBinder.BindSingleton<Utils.Logging.ILogger>(logger);
            _injectionBinder.BindSingleton<CricketSim.Simulation.ISeasonSimulator>(seasonSimulator);
            _injectionBinder.BindSingleton(simulationRunner);
        }

        public T Resolve<T>()
        {
            return _injectionBinder.Resolve<T>();
        }

        public void RunSimulation(int startYear = 2010, int endYear = 2015)
        {
            Resolve<CricketSim.Simulation.SimulationRunner>().Run(startYear, endYear);
        }
    }
}
