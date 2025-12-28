using System;
using System.Collections.Generic;
using System.Linq;
using CORE.DI;
using CORE.FileIO;
using CORE.Randomness;
using CricketSim.Model;
using CricketSim.Model.Rules;
using UnityEngine;

namespace Game.Generation
{
    /// <summary>
    /// Performs lightweight simulation for leagues that do not include the user's team.
    /// </summary>
    public class SimulateOtherLeaguesCommand : ICommand
    {
        private const int BallsPerInnings = 120;

        [Inject] private SeasonState _seasonState;
        [Inject] private WorldState _worldState;
        [Inject] private UserDataModel _userData;
        [Inject] private SeasonProgressionService _seasonProgressionService;

        public void Execute()
        {
            if (_seasonState == null || _worldState == null || _seasonProgressionService == null)
            {
                Debug.LogError("[SimulateOtherLeaguesCommand] Missing dependencies.");
                return;
            }

            if (_seasonState.LeagueSchedules == null || _seasonState.LeagueSchedules.Count == 0)
            {
                Debug.LogWarning("[SimulateOtherLeaguesCommand] No league schedules found.");
                return;
            }

            var rules = LocalDataIO.LoadDefault<AIMatchSimulationRules>("Json/Rules/AIMatchSimulationRules");
            if (rules == null)
            {
                Debug.LogWarning("[SimulateOtherLeaguesCommand] Missing AIMatchSimulationRules.");
                return;
            }

            var userTeamId = _userData?.SelectedTeamId;
            foreach (var schedule in _seasonState.LeagueSchedules)
            {
                var league = _worldState.Leagues?.FirstOrDefault(l => l.Id == schedule.LeagueId);
                if (league == null)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(userTeamId) &&
                    league.TeamIds != null &&
                    league.TeamIds.Contains(userTeamId))
                {
                    continue;
                }

                SimulateLeague(league, schedule, rules);
            }

            LocalDataIO.Save(_seasonState, "Json/System", "SeasonState");
            Debug.Log("[SimulateOtherLeaguesCommand] Completed lightweight simulation for other leagues.");
        }

        private void SimulateLeague(League league, LeagueSchedule schedule, AIMatchSimulationRules rules)
        {
            if (schedule == null)
            {
                return;
            }

            if (schedule.Rounds != null)
            {
                foreach (var round in schedule.Rounds.OrderBy(r => r.RoundNumber))
                {
                    if (round?.Matches == null)
                    {
                        continue;
                    }

                    foreach (var match in round.Matches)
                    {
                        SimulateMatch(match, rules);
                    }
                }
            }

            if (league != null)
            {
                _seasonProgressionService.TryGenerateQualifiers(league, schedule);
            }

            SimulateQualifiers(schedule, rules);

            if (schedule.Qualifiers?.Final?.Status == MatchStatus.Completed)
            {
                schedule.ChampoinTeamId = schedule.Qualifiers.Final.WinnerTeamId;
            }
        }

        private void SimulateQualifiers(LeagueSchedule schedule, AIMatchSimulationRules rules)
        {
            var qualifiers = schedule?.Qualifiers;
            if (qualifiers == null)
            {
                return;
            }

            if (!SimulateQualifierMatch(qualifiers.Qualifier1, rules))
            {
                return;
            }

            if (!SimulateQualifierMatch(qualifiers.Eliminator, rules))
            {
                return;
            }

            if (!EnsureQualifier2Teams(qualifiers))
            {
                return;
            }

            if (!SimulateQualifierMatch(qualifiers.Qualifier2, rules))
            {
                return;
            }

            if (!EnsureFinalTeams(qualifiers))
            {
                return;
            }

            SimulateQualifierMatch(qualifiers.Final, rules);
        }

        private bool SimulateQualifierMatch(MatchDetails match, AIMatchSimulationRules rules)
        {
            if (match == null || match.Status == MatchStatus.Completed)
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(match.TeamAId) || string.IsNullOrWhiteSpace(match.TeamBId))
            {
                Debug.LogWarning("[SimulateOtherLeaguesCommand] Qualifier missing teams.");
                return false;
            }

            SimulateMatch(match, rules);
            return true;
        }

        private void SimulateMatch(MatchDetails match, AIMatchSimulationRules rules)
        {
            if (match == null || match.Status == MatchStatus.Completed)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(match.TeamAId) || string.IsNullOrWhiteSpace(match.TeamBId))
            {
                Debug.LogWarning("[SimulateOtherLeaguesCommand] Missing team ids.");
                return;
            }

            ApplyHomeInfo(match);
            var seed = match.SimulationSeed != 0
                ? match.SimulationSeed
                : HashCode.Combine(match.MatchId ?? string.Empty, match.TeamAId, match.TeamBId);
            var rng = new RandomEngine(seed);

            match.TossWinnerTeamId = rng.Next(0, 2) == 0 ? match.TeamAId : match.TeamBId;
            match.TossWinnerElectedToBat = rng.Next(0, 2) == 0;

            var battingFirstId = match.TossWinnerElectedToBat
                ? match.TossWinnerTeamId
                : GetOpponent(match, match.TossWinnerTeamId);
            var bowlingFirstId = GetOpponent(match, battingFirstId);

            var winnerId = rng.Next(0, 2) == 0 ? match.TeamAId : match.TeamBId;

            var otherRules = rules.other_league_simulation;
            var runMargin = ResolveRange(rng, otherRules?.win_by_runs_range);
            var wicketsRemaining = ResolveRange(rng, otherRules?.win_by_wickets_range);

            var firstRuns = ResolveRange(rng, rules.innings?.first_innings?.base_runs_range);
            var firstWickets = ResolveWicketsForRuns(rng, firstRuns, rules.innings?.first_innings?.wickets_by_runs);
            firstWickets = Math.Min(10, Math.Max(0, firstWickets));

            var secondRuns = 0;
            var secondWickets = 0;
            if (winnerId == battingFirstId)
            {
                secondRuns = Math.Max(0, firstRuns - runMargin);
                secondWickets = ResolveRange(rng, rules.innings?.second_innings?.if_chasing_loses?.wickets_range);
                secondWickets = Math.Min(10, Math.Max(0, secondWickets));
                match.WinDescription = $"{ResolveTeamName(winnerId)} won by {runMargin} runs";
            }
            else
            {
                secondRuns = firstRuns + 1;
                secondWickets = Math.Max(0, 10 - wicketsRemaining);
                match.WinDescription = $"{ResolveTeamName(winnerId)} won by {wicketsRemaining} wickets";
            }

            match.Status = MatchStatus.Completed;
            match.Result = ResultType.Normal;
            match.WinnerTeamId = winnerId;

            match.FirstInnings = new InningsDetails
            {
                BattingTeamId = battingFirstId,
                BowlingTeamId = bowlingFirstId,
                Runs = firstRuns,
                Wickets = firstWickets,
                Balls = BallsPerInnings,
                Extras = 0,
                BattingCard = new List<BattingScore>(),
                BowlingCard = new List<BowlingScore>()
            };

            match.SecondInnings = new InningsDetails
            {
                BattingTeamId = bowlingFirstId,
                BowlingTeamId = battingFirstId,
                Runs = secondRuns,
                Wickets = secondWickets,
                Balls = BallsPerInnings,
                Extras = 0,
                BattingCard = new List<BattingScore>(),
                BowlingCard = new List<BowlingScore>()
            };
        }

        private void ApplyHomeInfo(MatchDetails match)
        {
            if (match == null || string.IsNullOrWhiteSpace(match.TeamAId))
            {
                return;
            }

            match.HomeTeamId = match.TeamAId;
            var team = _worldState?.Teams?.FirstOrDefault(t => t.Id == match.TeamAId);
            if (team != null)
            {
                match.HomePitch = team.HomePitch;
            }
        }

        private string ResolveTeamName(string teamId)
        {
            if (string.IsNullOrWhiteSpace(teamId))
            {
                return "Team";
            }

            var team = _worldState?.Teams?.FirstOrDefault(t => t.Id == teamId);
            return string.IsNullOrWhiteSpace(team?.Name) ? teamId : team.Name;
        }

        private int ResolveWicketsForRuns(RandomEngine rng, int runs, List<AIMatchSimulationRules.WicketsByRunsRule> rules)
        {
            if (rules == null || rules.Count == 0)
            {
                throw new InvalidOperationException("[SimulateOtherLeaguesCommand] Missing wickets_by_runs rules.");
            }

            foreach (var rule in rules)
            {
                if (rule.if_runs_below > 0 && runs < rule.if_runs_below)
                {
                    return ResolveRange(rng, rule.wickets_range);
                }

                if (rule.if_runs_between != null && rule.if_runs_between.Length >= 2 &&
                    runs >= rule.if_runs_between[0] && runs <= rule.if_runs_between[1])
                {
                    return ResolveRange(rng, rule.wickets_range);
                }

                if (rule.if_runs_above > 0 && runs > rule.if_runs_above)
                {
                    return ResolveRange(rng, rule.wickets_range);
                }
            }

            throw new InvalidOperationException($"[SimulateOtherLeaguesCommand] No wickets_by_runs rule matched runs={runs}.");
        }

        private int ResolveRange(RandomEngine rng, int[] range)
        {
            if (range == null || range.Length < 2)
            {
                throw new InvalidOperationException("[SimulateOtherLeaguesCommand] Missing simulation range.");
            }

            var min = Math.Min(range[0], range[1]);
            var max = Math.Max(range[0], range[1]);
            return rng.NextInclusive(min, max);
        }

        private bool EnsureQualifier2Teams(LeagueQualifiers qualifiers)
        {
            if (qualifiers?.Qualifier2 == null || qualifiers.Qualifier2.Status == MatchStatus.Completed)
            {
                return true;
            }

            if (!string.IsNullOrWhiteSpace(qualifiers.Qualifier2.TeamAId) &&
                !string.IsNullOrWhiteSpace(qualifiers.Qualifier2.TeamBId))
            {
                return true;
            }

            if (qualifiers.Qualifier1?.Status != MatchStatus.Completed ||
                qualifiers.Eliminator?.Status != MatchStatus.Completed)
            {
                return false;
            }

            qualifiers.Qualifier2.TeamAId = GetLoser(qualifiers.Qualifier1);
            qualifiers.Qualifier2.TeamBId = qualifiers.Eliminator.WinnerTeamId;
            return !string.IsNullOrWhiteSpace(qualifiers.Qualifier2.TeamAId) &&
                   !string.IsNullOrWhiteSpace(qualifiers.Qualifier2.TeamBId);
        }

        private bool EnsureFinalTeams(LeagueQualifiers qualifiers)
        {
            if (qualifiers?.Final == null || qualifiers.Final.Status == MatchStatus.Completed)
            {
                return true;
            }

            if (!string.IsNullOrWhiteSpace(qualifiers.Final.TeamAId) &&
                !string.IsNullOrWhiteSpace(qualifiers.Final.TeamBId))
            {
                return true;
            }

            if (qualifiers.Qualifier1?.Status != MatchStatus.Completed ||
                qualifiers.Qualifier2?.Status != MatchStatus.Completed)
            {
                return false;
            }

            qualifiers.Final.TeamAId = qualifiers.Qualifier1.WinnerTeamId;
            qualifiers.Final.TeamBId = qualifiers.Qualifier2.WinnerTeamId;
            return !string.IsNullOrWhiteSpace(qualifiers.Final.TeamAId) &&
                   !string.IsNullOrWhiteSpace(qualifiers.Final.TeamBId);
        }

        private string GetLoser(MatchDetails match)
        {
            if (match == null || string.IsNullOrWhiteSpace(match.WinnerTeamId))
            {
                return null;
            }

            if (match.WinnerTeamId == match.TeamAId)
            {
                return match.TeamBId;
            }

            return match.WinnerTeamId == match.TeamBId ? match.TeamAId : null;
        }

        private string GetOpponent(MatchDetails match, string teamId)
        {
            if (match == null)
            {
                return null;
            }

            if (teamId == match.TeamAId)
            {
                return match.TeamBId;
            }

            return teamId == match.TeamBId ? match.TeamAId : null;
        }
    }
}
