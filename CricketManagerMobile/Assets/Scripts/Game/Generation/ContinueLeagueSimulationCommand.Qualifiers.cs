using CricketSim.Model;

namespace Game.Generation
{
    public partial class ContinueLeagueSimulationCommand
    {
        private async System.Threading.Tasks.Task<bool> SimulateQualifiersAsync(LeagueSchedule schedule)
        {
            var qualifiers = schedule?.Qualifiers;
            if (qualifiers == null)
            {
                return true;
            }

            if (!await SimulateQualifierMatchAsync(qualifiers.Qualifier1))
            {
                return false;
            }

            if (!await SimulateQualifierMatchAsync(qualifiers.Eliminator))
            {
                return false;
            }

            if (!EnsureQualifier2Teams(qualifiers))
            {
                return false;
            }

            if (!await SimulateQualifierMatchAsync(qualifiers.Qualifier2))
            {
                return false;
            }

            if (!EnsureFinalTeams(qualifiers))
            {
                return false;
            }

            return await SimulateQualifierMatchAsync(qualifiers.Final);
        }

        private async System.Threading.Tasks.Task<bool> SimulateQualifierMatchAsync(MatchDetails match)
        {
            ApplyHomeInfo(match);
            var gate = GateMatch(match);
            if (gate == RangeGate.Stop)
            {
                return false;
            }

            if (gate == RangeGate.Skip)
            {
                return true;
            }

            if (match != null && match.Status != MatchStatus.Completed && IsUserMatch(match))
            {
                return false;
            }

            if (match == null || match.Status == MatchStatus.Completed)
            {
                return true;
            }

            if (HasConstraints())
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(match.TeamAId) || string.IsNullOrWhiteSpace(match.TeamBId))
            {
                UnityEngine.Debug.LogWarning("[ContinueLeagueSimulationCommand] Qualifier missing teams.");
                return false;
            }

            await _startMatchSimulationEvent.DispatchAsync(match);
            IncrementLeagueProgress();
            SaveSeasonState();
            return !HasConstraints();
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
    }
}
