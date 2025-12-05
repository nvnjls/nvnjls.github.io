using System;
using System.Collections.Generic;
using System.Linq;

namespace CricketSim
{
    public interface ISeasonSimulator
    {
        void SimulateYears(int startYear, int endYear);
        void SimulateYear(int year);
    }

    public class SeasonSimulator : ISeasonSimulator
    {
        private readonly IGameConfig _config;
        private readonly IRulesRegistry _rulesRegistry;
        private readonly ILeagueScheduler _leagueScheduler;
        private readonly ILeagueSeasonRunner _leagueSeasonRunner;
        private readonly IChampionsLeagueRunner _championsLeagueRunner;
        private readonly Dictionary<string, Country> _countries;

        public SeasonSimulator(
            IGameConfig config,
            IRulesRegistry rulesRegistry,
            ILeagueScheduler leagueScheduler,
            ILeagueSeasonRunner leagueSeasonRunner,
            IChampionsLeagueRunner championsLeagueRunner)
        {
            _config = config;
            _rulesRegistry = rulesRegistry;
            _leagueScheduler = leagueScheduler;
            _leagueSeasonRunner = leagueSeasonRunner;
            _championsLeagueRunner = championsLeagueRunner;
            _countries = BuildCountries();
        }

        public void SimulateYears(int startYear, int endYear)
        {
            for (int year = startYear; year <= endYear; year++)
            {
                SimulateYear(year);
            }
        }

        public void SimulateYear(int year)
        {
            var playerCountry = _countries[_config.PlayerCountryId];
            var championsLeagueQualifiers = new List<Team>();

            foreach (LeagueTier tier in Enum.GetValues(typeof(LeagueTier)))
            {
                var season = CreateLeagueSeason(playerCountry, tier, year);
                var result = _leagueSeasonRunner.Run(season, ResolveTeam);
                season.SetChampion(result.ChampionTeamId);

                Console.WriteLine($"Year {year} – {tier} Champion: {season.ChampionTeamId}");

                if (_rulesRegistry.GetRules(tier).HasChampionsLeagueAccess)
                {
                    championsLeagueQualifiers.AddRange(result.OrderedTable.Take(_config.ChampionsLeagueSlotsFromPlayerCountry));
                }
            }

            if (championsLeagueQualifiers.Count > 0)
            {
                SimulateChampionsLeague(year, championsLeagueQualifiers);
            }
        }

        private void SimulateChampionsLeague(int year, List<Team> qualifiers)
        {
            var otherCandidates = _countries.Values
                .Where(c => c.Id != _config.PlayerCountryId)
                .SelectMany(c => c.Teams.Where(t => t.Tier == LeagueTier.Premier))
                .ToList();

            var season = _championsLeagueRunner.Run(year, qualifiers, otherCandidates, ResolveTeam);
            Console.WriteLine($"Year {year} – Champions League Winner: {season.ChampionTeamId}");
        }

        private LeagueSeason CreateLeagueSeason(Country country, LeagueTier tier, int year)
        {
            var teams = country.Teams.Where(t => t.Tier == tier).ToList();
            var matches = _leagueScheduler.GenerateDoubleRoundRobin(teams, tier, year);
            return new LeagueSeason(country.Id, tier, year, teams, matches);
        }

        private Dictionary<string, Country> BuildCountries()
        {
            var countries = new Dictionary<string, Country>();
            for (int i = 0; i < _config.NumberOfCountries; i++)
            {
                string id = _config.CountryIds[i];
                string name = _config.CountryNames[i];
                countries[id] = new Country(id, name, CreateTeamsForCountry(id));
            }

            return countries;
        }

        private List<Team> CreateTeamsForCountry(string countryId)
        {
            var teams = new List<Team>();
            foreach (var tier in new[] { LeagueTier.Premier, LeagueTier.Professional, LeagueTier.SemiPro, LeagueTier.Amateur })
            {
                var rules = _rulesRegistry.GetRules(tier);
                for (int i = 1; i <= rules.NumberOfTeams; i++)
                {
                    string prefix = _config.TeamIdPrefixes[tier];
                    int strength = _config.DefaultStrengthByTier[tier];
                    string id = $"{countryId}_{prefix}_T{i}";
                    teams.Add(new Team(id, $"{countryId} {tier} Team {i}", tier, strength));
                }
            }

            return teams;
        }

        private Team ResolveTeam(string teamId)
        {
            foreach (var country in _countries.Values)
            {
                var team = country.Teams.Find(t => t.Id == teamId);
                if (team != null)
                {
                    return team;
                }
            }

            throw new InvalidOperationException($"Unknown team {teamId}");
        }
    }
}
