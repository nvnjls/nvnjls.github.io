using System;
using System.Collections.Generic;
using System.Linq;
using CORE.FileIO;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public partial class AdvanceGameCommand
    {
        private List<string> GetOrderedTeamIds(League league, LeagueSchedule schedule)
        {
            if (league == null)
            {
                return new List<string>();
            }

            var standings = _seasonProgressionService?.BuildStandings(league, schedule) ?? new List<LeagueStanding>();
            if (standings.Count == 0)
            {
                return league.TeamIds?.Where(id => !string.IsNullOrWhiteSpace(id)).ToList() ?? new List<string>();
            }

            return standings
                .OrderByDescending(s => s.Points)
                .ThenByDescending(s => s.NetRunRate)
                .ThenBy(s => s.SeedOrder)
                .Select(s => s.TeamId)
                .ToList();
        }

        private Dictionary<string, List<League>> BuildLeagueMap()
        {
            var map = new Dictionary<string, List<League>>();
            foreach (var league in _worldState.Leagues)
            {
                if (!TryParseLeagueCountry(league, out var countryId))
                {
                    continue;
                }

                if (!map.TryGetValue(countryId, out var list))
                {
                    list = new List<League>();
                    map[countryId] = list;
                }

                list.Add(league);
            }

            return map;
        }

        private List<CricketLeagues> LoadTierOrdering()
        {
            var rules = LocalDataIO.LoadDefault<LeagueRules>("Json/Rules/LeagueRules");
            if (rules?.TierOrdering != null && rules.TierOrdering.Count > 0)
            {
                return rules.TierOrdering;
            }

            return Enum.GetValues(typeof(CricketLeagues)).Cast<CricketLeagues>().ToList();
        }

        private CricketLeagues GetLeagueTier(League league)
        {
            return TryParseLeagueTier(league, out var tier) ? tier : default;
        }

        private bool TryParseLeagueCountry(League league, out string countryId)
        {
            countryId = null;
            if (league?.Id == null)
            {
                return false;
            }

            var parts = league.Id.Split('_');
            if (parts.Length < 3)
            {
                return false;
            }

            countryId = parts[^2];
            return !string.IsNullOrWhiteSpace(countryId);
        }

        private bool TryParseLeagueTier(League league, out CricketLeagues tier)
        {
            tier = default;
            if (league?.Id == null)
            {
                return false;
            }

            var parts = league.Id.Split('_');
            if (parts.Length < 3)
            {
                return false;
            }

            return Enum.TryParse(parts[^1], out tier);
        }
    }
}
