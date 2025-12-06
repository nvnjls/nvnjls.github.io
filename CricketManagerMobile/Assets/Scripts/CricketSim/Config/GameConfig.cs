using System.Collections.Generic;
using System.Linq;

namespace CricketSim.Config
{
    using CricketSim.GameWorld;
    public interface IGameConfig
    {
        int NumberOfCountries { get; }
        string PlayerCountryId { get; }
        int StartYear { get; }
        int DefaultEndYear { get; }
        int ChampionsLeagueTeamCount { get; }
        int ChampionsLeagueSlotsFromPlayerCountry { get; }
        string PlaceholderTeamId { get; }
        int MatchLogStartMonth { get; }
        int MatchLogStartDay { get; }
        int MatchLogSpacingDays { get; }
        int PointsPerWin { get; }
        int PointsPerDraw { get; }
        int PointsPerLoss { get; }
        int RandomSeed { get; }
        IReadOnlyDictionary<LeagueTier, LeagueRules> LeagueRules { get; }
        IReadOnlyDictionary<LeagueTier, int> DefaultStrengthByTier { get; }
        IReadOnlyDictionary<LeagueTier, string> TeamIdPrefixes { get; }
        IReadOnlyList<string> CountryIds { get; }
        IReadOnlyList<string> CountryNames { get; }
        LeagueRules GetRules(LeagueTier tier);
    }

    public class GameConfig : IGameConfig
    {
        private readonly Dictionary<LeagueTier, LeagueRules> _leagueRules;
        private readonly Dictionary<LeagueTier, int> _defaultStrengthByTier;
        private readonly Dictionary<LeagueTier, string> _teamIdPrefixes;
        private readonly List<string> _countryIds;
        private readonly List<string> _countryNames;

        public GameConfig()
        {
            _leagueRules = new Dictionary<LeagueTier, LeagueRules>
            {
                { LeagueTier.Amateur, new LeagueRules(LeagueTier.Amateur, 4, hasChampionsLeagueAccess: false, hasPlayoffs: false) },
                { LeagueTier.SemiPro, new LeagueRules(LeagueTier.SemiPro, 6, hasChampionsLeagueAccess: false, hasPlayoffs: false) },
                { LeagueTier.Professional, new LeagueRules(LeagueTier.Professional, 8, hasChampionsLeagueAccess: true, hasPlayoffs: true) },
                { LeagueTier.Premier, new LeagueRules(LeagueTier.Premier, 8, hasChampionsLeagueAccess: true, hasPlayoffs: true) }
            };

            _defaultStrengthByTier = new Dictionary<LeagueTier, int>
            {
                { LeagueTier.Amateur, 30 },
                { LeagueTier.SemiPro, 45 },
                { LeagueTier.Professional, 65 },
                { LeagueTier.Premier, 80 }
            };

            _teamIdPrefixes = new Dictionary<LeagueTier, string>
            {
                { LeagueTier.Amateur, "AM" },
                { LeagueTier.SemiPro, "SP" },
                { LeagueTier.Professional, "PRO" },
                { LeagueTier.Premier, "PL" }
            };

            _countryIds = WorldConfig.DefaultCountryIds.ToList();
            _countryNames = _countryIds.Select(id => id).ToList();
        }

        public int NumberOfCountries => _countryIds.Count;
        public string PlayerCountryId => "India";
        public int StartYear => 2004;
        public int DefaultEndYear => 2015;
        public int ChampionsLeagueTeamCount => 8;
        public int ChampionsLeagueSlotsFromPlayerCountry => 2;
        public string PlaceholderTeamId => "TBD";
        public int MatchLogStartMonth => 1;
        public int MatchLogStartDay => 15;
        public int MatchLogSpacingDays => 7;
        public int PointsPerWin => 2;
        public int PointsPerDraw => 1;
        public int PointsPerLoss => 0;
        public int RandomSeed => 1337;
        public IReadOnlyDictionary<LeagueTier, LeagueRules> LeagueRules => _leagueRules;
        public IReadOnlyDictionary<LeagueTier, int> DefaultStrengthByTier => _defaultStrengthByTier;
        public IReadOnlyDictionary<LeagueTier, string> TeamIdPrefixes => _teamIdPrefixes;
        public IReadOnlyList<string> CountryIds => _countryIds;
        public IReadOnlyList<string> CountryNames => _countryNames;

        public LeagueRules GetRules(LeagueTier tier)
        {
            return _leagueRules[tier];
        }
    }
}
