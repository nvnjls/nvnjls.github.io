namespace CricketSim.Config
{
    using CricketSim.GameWorld;
    public interface IRulesRegistry
    {
        LeagueRules GetRules(LeagueTier tier);
    }

    public class RulesRegistry : IRulesRegistry
    {
        private readonly IGameConfig _config;

        public RulesRegistry(IGameConfig config)
        {
            _config = config;
        }

        public LeagueRules GetRules(LeagueTier tier)
        {
            return _config.GetRules(tier);
        }
    }
}
