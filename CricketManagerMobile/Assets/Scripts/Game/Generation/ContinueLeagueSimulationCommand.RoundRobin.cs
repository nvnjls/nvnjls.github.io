using System.Linq;
using CricketSim.Model;

namespace Game.Generation
{
    public partial class ContinueLeagueSimulationCommand
    {
        private async System.Threading.Tasks.Task<bool> SimulateRoundRobinAsync(League league, LeagueSchedule schedule)
        {
            if (schedule?.Rounds == null)
            {
                return true;
            }

            foreach (var round in schedule.Rounds.OrderBy(r => r.RoundNumber))
            {
                if (round?.Matches == null)
                {
                    continue;
                }

                foreach (var match in round.Matches)
                {
                    if (HasConstraints())
                    {
                        return false;
                    }

                    ApplyHomeInfo(match);
                    var gate = GateMatch(match);
                    if (gate == RangeGate.Stop)
                    {
                        return false;
                    }

                    if (gate == RangeGate.Skip)
                    {
                        continue;
                    }

                    if (match != null && match.Status != MatchStatus.Completed && IsUserMatch(match))
                    {
                        return false;
                    }

                    if (match == null || match.Status == MatchStatus.Completed)
                    {
                        continue;
                    }

                    await _startMatchSimulationEvent.DispatchAsync(match);
                    IncrementLeagueProgress();
                    if (league != null && _seasonProgressionService != null && !schedule.QualifiersGenerated)
                    {
                        _seasonProgressionService.TryGenerateQualifiers(league, schedule);
                    }
                    SaveSeasonState();
                }
            }

            return !HasConstraints();
        }
    }
}
