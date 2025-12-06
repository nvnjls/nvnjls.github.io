using System;
using System.Collections.Generic;
using System.Linq;
using CricketSim.Config;
using CricketSim.Core;
using CricketSim.GameWorld;
using CricketSim.Scheduling;
using Utils.Logging;

namespace CricketSim.Simulation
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
        private readonly ILogger _logger;
        private readonly World _world;
        private readonly Dictionary<LeagueTier, string> _playerCountryLeagueIds = new();
        private readonly Dictionary<string, List<string>> _leagueTeamIds = new();

        public SeasonSimulator(
            IGameConfig config,
            IRulesRegistry rulesRegistry,
            ILeagueScheduler leagueScheduler,
            ILeagueSeasonRunner leagueSeasonRunner,
            IChampionsLeagueRunner championsLeagueRunner,
            ILogger logger)
        {
            _config = config;
            _rulesRegistry = rulesRegistry;
            _leagueScheduler = leagueScheduler;
            _leagueSeasonRunner = leagueSeasonRunner;
            _championsLeagueRunner = championsLeagueRunner;
            _logger = logger;
            _world = BuildStaticWorld();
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
            _world.CurrentYear = year;
            RebuildMembershipsForYear(year);
            WorldIndexBuilder.Rebuild(_world);

            var championsLeagueQualifiers = new List<Team>();

            foreach (var tier in new[] { LeagueTier.Amateur, LeagueTier.SemiPro, LeagueTier.Professional, LeagueTier.Premier })
            {
                if (!_playerCountryLeagueIds.TryGetValue(tier, out var leagueId))
                {
                    continue;
                }

                var season = CreateLeagueSeason(leagueId, tier, year);
                var result = _leagueSeasonRunner.Run(season, ResolveTeam);
                season.SetChampion(result.ChampionTeamId);

                _logger.Log($"Year {year} – {tier} Champion: {season.ChampionTeamId}");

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
            var otherLeagueIds = _leagueTeamIds.Keys.Where(id => !_playerCountryLeagueIds.Values.Contains(id)).ToList();
            var otherCandidates = otherLeagueIds
                .SelectMany(id => _leagueTeamIds[id])
                .Select(ResolveTeam)
                .ToList();

            var season = _championsLeagueRunner.Run(year, qualifiers, otherCandidates, ResolveTeam);
            _logger.Log($"Year {year} – Champions League Winner: {season.ChampionTeamId}");
        }

        private LeagueSeason CreateLeagueSeason(string leagueId, LeagueTier tier, int year)
        {
            var teamIds = _leagueTeamIds.TryGetValue(leagueId, out var ids) ? ids : new List<string>();
            var teams = teamIds.Select(ResolveTeam).ToList();
            var matches = _leagueScheduler.GenerateDoubleRoundRobin(teams, tier, year);
            return new LeagueSeason(_config.PlayerCountryId, tier, year, teams, matches);
        }

        private World BuildStaticWorld()
        {
            var world = new World();
            int leagueCounter = 1;
            int teamCounter = 1;

            for (int i = 0; i < _config.NumberOfCountries; i++)
            {
                string countryId = _config.CountryIds[i];
                world.Countries[countryId] = new Country { Id = countryId, Name = _config.CountryNames[i] };

                bool isPlayerCountry = (countryId == _config.PlayerCountryId);
                var tiers = isPlayerCountry
                    ? new[] { LeagueTier.Premier, LeagueTier.Professional, LeagueTier.SemiPro, LeagueTier.Amateur }
                    : new[] { LeagueTier.Premier };

                foreach (var tier in tiers)
                {
                    string leagueId = leagueCounter.ToString();
                    var rules = _rulesRegistry.GetRules(tier);
                    world.Leagues[leagueId] = new League
                    {
                        Id = leagueId,
                        CountryId = countryId,
                        Name = $"{countryId} {tier} League",
                        Tier = tier,
                        MaxTeams = rules.NumberOfTeams
                    };

                    if (isPlayerCountry)
                    {
                        _playerCountryLeagueIds[tier] = leagueId;
                    }

                    var teamsForLeague = new List<string>();
                    for (int t = 1; t <= rules.NumberOfTeams; t++)
                    {
                        string teamId = teamCounter.ToString();
                        world.Teams[teamId] = new Team
                        {
                            Id = teamId,
                            Name = $"{countryId} {tier} Team {t}",
                            CountryId = countryId
                        };
                        teamsForLeague.Add(teamId);
                        teamCounter++;
                    }

                    _leagueTeamIds[leagueId] = teamsForLeague;
                    leagueCounter++;
                }
            }

            return world;
        }

        private void RebuildMembershipsForYear(int year)
        {
            _world.LeagueMemberships.Clear();
            foreach (var kvp in _leagueTeamIds)
            {
                int leagueIdInt = int.Parse(kvp.Key);
                foreach (var teamId in kvp.Value)
                {
                    _world.LeagueMemberships.Add(new LeagueMembership
                    {
                        LeagueId = kvp.Key,
                        TeamId = teamId,
                        SeasonYear = year
                    });
                }
            }
        }

        private Team ResolveTeam(string teamId)
        {
            if (_world.Teams.TryGetValue(teamId, out var team))
            {
                return team;
            }

            throw new InvalidOperationException($"Unknown team {teamId}");
        }
    }
}
