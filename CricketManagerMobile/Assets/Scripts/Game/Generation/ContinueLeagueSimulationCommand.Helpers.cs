using System;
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

        private int CountPendingQualifier(MatchDetails match)
        {
            return match != null && match.Status != MatchStatus.Completed ? 1 : 0;
        }
    }
}
