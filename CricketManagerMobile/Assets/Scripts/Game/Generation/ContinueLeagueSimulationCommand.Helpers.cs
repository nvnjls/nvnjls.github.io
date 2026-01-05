using System;
using System.Linq;
using CORE.FileIO;
using CricketSim.Model;
using CustomEvents;

namespace Game.Generation
{
    public partial class ContinueLeagueSimulationCommand
    {
        private int _leagueProgressCompleted;
        private int _leagueProgressTotal;
        private string _leagueProgressLeagueId;

        private enum RangeGate
        {
            Simulate,
            Skip,
            Stop
        }

        private bool HasConstraints()
        {
            return _userData?.SimulationConstraints != null && _userData.SimulationConstraints.Count > 0;
        }

        private void SaveSeasonState()
        {
            LocalDataIO.Save(_seasonState, "Json/System", "SeasonState");
            UnityEngine.Debug.Log("[ContinueLeagueSimulationCommand] SeasonState saved.");
        }

        private void BeginLeagueProgress(string leagueId, int total)
        {
            _leagueProgressLeagueId = leagueId;
            _leagueProgressTotal = total;
            _leagueProgressCompleted = 0;
            DispatchLeagueProgress();
        }

        private void IncrementLeagueProgress()
        {
            if (_leagueProgressTotal <= 0)
            {
                return;
            }

            _leagueProgressCompleted = Math.Min(_leagueProgressCompleted + 1, _leagueProgressTotal);
            DispatchLeagueProgress();
        }

        private void DispatchLeagueProgress()
        {
            if (_leagueSimulationProgressEvent == null)
            {
                return;
            }

            var total = _leagueProgressTotal;
            var ratio = total > 0 ? _leagueProgressCompleted / (double)total : 1d;
            _leagueSimulationProgressEvent.Dispatch(new LeagueSimulationProgressPayload
            {
                LeagueId = _leagueProgressLeagueId,
                Completed = _leagueProgressCompleted,
                Total = total,
                Ratio = ratio
            });
        }

        private int CountPendingMatches(LeagueSchedule schedule)
        {
            if (schedule == null)
            {
                return 0;
            }

            var count = 0;
            if (schedule.Rounds != null)
            {
                foreach (var round in schedule.Rounds)
                {
                    if (round?.Matches == null)
                    {
                        continue;
                    }

                    foreach (var match in round.Matches)
                    {
                        if (match != null && match.Status != MatchStatus.Completed)
                        {
                            count += 1;
                        }
                    }
                }
            }

            count += CountPendingQualifier(schedule.Qualifiers?.Qualifier1);
            count += CountPendingQualifier(schedule.Qualifiers?.Eliminator);
            count += CountPendingQualifier(schedule.Qualifiers?.Qualifier2);
            count += CountPendingQualifier(schedule.Qualifiers?.Final);

            return count;
        }

        private int CountPendingMatches(LeagueSchedule schedule, SimulationRange range)
        {
            if (schedule == null)
            {
                return 0;
            }

            if (range == null)
            {
                return CountPendingMatches(schedule);
            }

            var gate = new SimulationRange(range.FromMatchId, range.ToMatchId);
            var count = 0;
            if (schedule.Rounds != null)
            {
                foreach (var round in schedule.Rounds)
                {
                    if (round?.Matches == null)
                    {
                        continue;
                    }

                    foreach (var match in round.Matches)
                    {
                        if (ShouldStopBeforeMatch(gate, match))
                        {
                            return count;
                        }

                        if (ShouldSkipMatch(gate, match))
                        {
                            continue;
                        }

                        if (match != null && match.Status != MatchStatus.Completed)
                        {
                            count += 1;
                        }
                    }
                }
            }

            count += CountPendingQualifier(schedule.Qualifiers?.Qualifier1, gate);
            count += CountPendingQualifier(schedule.Qualifiers?.Eliminator, gate);
            count += CountPendingQualifier(schedule.Qualifiers?.Qualifier2, gate);
            count += CountPendingQualifier(schedule.Qualifiers?.Final, gate);

            return count;
        }

        private int CountPendingQualifier(MatchDetails match)
        {
            return match != null && match.Status != MatchStatus.Completed ? 1 : 0;
        }

        private int CountPendingQualifier(MatchDetails match, SimulationRange range)
        {
            if (ShouldStopBeforeMatch(range, match))
            {
                return 0;
            }

            if (ShouldSkipMatch(range, match))
            {
                return 0;
            }

            return CountPendingQualifier(match);
        }

        private RangeGate GateMatch(MatchDetails match)
        {
            if (_range == null)
            {
                return RangeGate.Simulate;
            }

            if (ShouldStopBeforeMatch(_range, match))
            {
                return RangeGate.Stop;
            }

            if (ShouldSkipMatch(_range, match))
            {
                return RangeGate.Skip;
            }

            return RangeGate.Simulate;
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

        private bool IsUserMatch(MatchDetails match)
        {
            var userTeamId = _userData?.SelectedTeamId;
            return match != null &&
                   !string.IsNullOrWhiteSpace(userTeamId) &&
                   (match.TeamAId == userTeamId || match.TeamBId == userTeamId);
        }

        private bool ShouldStopBeforeMatch(SimulationRange range, MatchDetails match)
        {
            return range != null &&
                   !string.IsNullOrWhiteSpace(range.ToMatchId) &&
                   match != null &&
                   match.MatchId == range.ToMatchId;
        }

        private bool ShouldSkipMatch(SimulationRange range, MatchDetails match)
        {
            if (range == null)
            {
                return false;
            }

            if (range.IsActive)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(range.FromMatchId) &&
                match != null &&
                match.MatchId == range.FromMatchId)
            {
                range.Activate();
                return true;
            }

            return true;
        }

        private sealed class SimulationRange
        {
            public string FromMatchId { get; }
            public string ToMatchId { get; }
            public bool IsActive { get; private set; }

            public SimulationRange(string fromMatchId, string toMatchId)
            {
                FromMatchId = string.IsNullOrWhiteSpace(fromMatchId) ? null : fromMatchId;
                ToMatchId = string.IsNullOrWhiteSpace(toMatchId) ? null : toMatchId;
                IsActive = string.IsNullOrWhiteSpace(FromMatchId);
            }

            public static SimulationRange FromRequest(SimulateBetweenRequest request)
            {
                if (request == null ||
                    (string.IsNullOrWhiteSpace(request.FromMatchId) && string.IsNullOrWhiteSpace(request.ToMatchId)))
                {
                    return null;
                }

                return new SimulationRange(request.FromMatchId, request.ToMatchId);
            }

            public void Activate()
            {
                IsActive = true;
            }
        }
    }
}
