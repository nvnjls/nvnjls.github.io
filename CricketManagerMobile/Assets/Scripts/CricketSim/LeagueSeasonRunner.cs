using System;
using System.Collections.Generic;
using System.Linq;

namespace CricketSim
{
    public interface ILeagueSeasonRunner
    {
        LeagueSimulationResult Run(LeagueSeason season, Func<string, Team> resolveTeam);
    }

    public class LeagueSeasonRunner : ILeagueSeasonRunner
    {
        private readonly IGameConfig _config;
        private readonly IRulesRegistry _rulesRegistry;
        private readonly ILeagueScheduler _leagueScheduler;
        private readonly IRandomizer _randomizer;

        public LeagueSeasonRunner(IGameConfig config, IRulesRegistry rulesRegistry, ILeagueScheduler leagueScheduler, IRandomizer randomizer)
        {
            _config = config;
            _rulesRegistry = rulesRegistry;
            _leagueScheduler = leagueScheduler;
            _randomizer = randomizer;
        }

        public LeagueSimulationResult Run(LeagueSeason season, Func<string, Team> resolveTeam)
        {
            var table = season.Teams.ToDictionary(t => t.Id, t => new LeagueTableEntry(t));

            foreach (var match in season.Matches.Where(m => m.Stage == MatchStage.League))
            {
                SimulateMatch(match, table, resolveTeam);
            }

            var ordered = RankTable(table);
            var rules = _rulesRegistry.GetRules(season.Tier);

            if (rules.HasPlayoffs)
            {
                var playoffMatches = _leagueScheduler.AppendPlayoffs(ordered, season.Tier, season.Year);
                season.Matches.AddRange(playoffMatches);
                string playoffChampion = ResolvePlayoffs(playoffMatches, table, resolveTeam);
                return new LeagueSimulationResult(ordered, playoffChampion);
            }

            return new LeagueSimulationResult(ordered, ordered[0].Id);
        }

        private Team SimulateMatch(Match match, Dictionary<string, LeagueTableEntry> table, Func<string, Team> resolveTeam)
        {
            var home = resolveTeam(match.HomeTeamId);
            var away = resolveTeam(match.AwayTeamId);
            var winner = PickRandomWinner(home, away); // TODO: Replace with real match engine.
            var loser = winner.Id == home.Id ? away : home;

            table[winner.Id].RegisterWin(_config.PointsPerWin);
            table[loser.Id].RegisterLoss(_config.PointsPerLoss);

            match.SetResult(new MatchResult(winner.Id, loser.Id, false));
            return winner;
        }

        private List<Team> RankTable(Dictionary<string, LeagueTableEntry> table)
        {
            return table.Values
                .OrderByDescending(e => e.Points)
                .ThenByDescending(e => e.Wins)
                .ThenByDescending(e => e.Team.Strength)
                .Select(e => e.Team)
                .ToList();
        }

        private string ResolvePlayoffs(List<Match> playoffMatches, Dictionary<string, LeagueTableEntry> table, Func<string, Team> resolveTeam)
        {
            var qualifier1 = playoffMatches.Find(m => m.Stage == MatchStage.PlayoffQualifier1);
            var eliminator = playoffMatches.Find(m => m.Stage == MatchStage.PlayoffEliminator);
            var qualifier2 = playoffMatches.Find(m => m.Stage == MatchStage.PlayoffQualifier2);
            var final = playoffMatches.Find(m => m.Stage == MatchStage.PlayoffFinal);

            var q1Winner = SimulateMatch(qualifier1, table, resolveTeam);
            var q1Loser = qualifier1.Result.LoserTeamId;
            var elimWinner = SimulateMatch(eliminator, table, resolveTeam);

            qualifier2.UpdateTeams(q1Loser, elimWinner.Id);
            var q2Winner = SimulateMatch(qualifier2, table, resolveTeam);

            final.UpdateTeams(q1Winner.Id, q2Winner.Id);
            var champion = SimulateMatch(final, table, resolveTeam);
            return champion.Id;
        }

        private Team PickRandomWinner(Team home, Team away)
        {
            return _randomizer.Next(0, 2) == 0 ? home : away;
        }
    }
}
