using System;
using System.Collections.Generic;

namespace CricketSim.Scheduling
{
    using CricketSim.Config;
    using CricketSim.Core;
    using CricketSim.GameWorld;
    public interface ILeagueScheduler
    {
        List<Match> GenerateDoubleRoundRobin(List<Team> teams, LeagueTier tier, int year);
        List<Match> AppendPlayoffs(List<Team> teamsOrderedByTable, LeagueTier tier, int year);
    }

    public class LeagueScheduler : ILeagueScheduler
    {
        private readonly IGameConfig _config;
        private readonly IRulesRegistry _rulesRegistry;

        public LeagueScheduler(IGameConfig config, IRulesRegistry rulesRegistry)
        {
            _config = config;
            _rulesRegistry = rulesRegistry;
        }

        public List<Match> GenerateDoubleRoundRobin(List<Team> teams, LeagueTier tier, int year)
        {
            var rules = _rulesRegistry.GetRules(tier);
            var matches = new List<Match>();
            int counter = 1;

            foreach (var pair in rules.CreateDoubleRoundRobinPairs(teams))
            {
                matches.Add(new Match(
                    $"{tier}_Y{year}_L_{counter:000}",
                    pair.Home.Id,
                    pair.Away.Id,
                    CompetitionType.DomesticLeague,
                    MatchStage.League,
                    year));
                counter++;
            }

            return matches;
        }

        public List<Match> AppendPlayoffs(List<Team> teamsOrderedByTable, LeagueTier tier, int year)
        {
            var rules = _rulesRegistry.GetRules(tier);
            if (!rules.HasPlayoffs)
            {
                return new List<Match>();
            }

            if (teamsOrderedByTable.Count < 4)
            {
                throw new InvalidOperationException("Playoffs require at least four teams.");
            }

            var matches = new List<Match>
            {
                new Match($"{tier}_Y{year}_PO_Q1", teamsOrderedByTable[0].Id, teamsOrderedByTable[1].Id, CompetitionType.DomesticPlayoffs, MatchStage.PlayoffQualifier1, year),
                new Match($"{tier}_Y{year}_PO_ELI", teamsOrderedByTable[2].Id, teamsOrderedByTable[3].Id, CompetitionType.DomesticPlayoffs, MatchStage.PlayoffEliminator, year),
                new Match($"{tier}_Y{year}_PO_Q2", _config.PlaceholderTeamId, _config.PlaceholderTeamId, CompetitionType.DomesticPlayoffs, MatchStage.PlayoffQualifier2, year),
                new Match($"{tier}_Y{year}_PO_FIN", _config.PlaceholderTeamId, _config.PlaceholderTeamId, CompetitionType.DomesticPlayoffs, MatchStage.PlayoffFinal, year)
            };

            return matches;
        }
    }
}
