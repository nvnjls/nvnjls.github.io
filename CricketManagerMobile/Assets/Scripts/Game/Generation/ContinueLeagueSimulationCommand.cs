using System.Linq;
using System.Threading.Tasks;
using CORE.DI;
using CricketSim.Model;
using CustomEvents;
using UnityEngine;

namespace Game.Generation
{
    /// <summary>
    /// Runs league simulation until a constraint stops it or matches are complete.
    /// </summary>
    public partial class ContinueLeagueSimulationCommand : ICommandAsync<SimulateBetweenRequest>
    {
        [Inject] private SeasonState _seasonState;
        [Inject] private WorldState _worldState;
        [Inject] private UserDataModel _userData;
        [Inject] private SeasonProgressionService _seasonProgressionService;
        [Inject] private StartMatchSimulationEvent _startMatchSimulationEvent;
        [Inject] private LeagueSimulationProgressEvent _leagueSimulationProgressEvent;
        [Inject] private SimulationState _simulationState;
        private SimulationRange _range;

        public async Task ExecuteAsync(SimulateBetweenRequest request)
        {
            if (_seasonState == null || _seasonProgressionService == null || _startMatchSimulationEvent == null || _worldState == null || _userData == null)
            {
                UnityEngine.Debug.LogError("[ContinueLeagueSimulationCommand] Missing dependencies.");
                return;
            }

            if (_simulationState?.LeagueSimulationInProgress == true)
            {
                Debug.LogWarning("[ContinueLeagueSimulationCommand] Simulation already in progress.");
                return;
            }

            if (_seasonState.LeagueSchedules == null || _seasonState.LeagueSchedules.Count == 0)
            {
                Debug.LogWarning("[ContinueLeagueSimulationCommand] No league schedules found in SeasonState.");
                return;
            }

            var leagueId = request?.LeagueId;
            if (string.IsNullOrWhiteSpace(leagueId))
            {
                Debug.LogWarning("[ContinueLeagueSimulationCommand] LeagueId missing for simulate-between request.");
                return;
            }

            var userTeamId = _userData?.SelectedTeamId;
            if (string.IsNullOrWhiteSpace(userTeamId))
            {
                Debug.LogWarning("[ContinueLeagueSimulationCommand] User team id missing.");
                return;
            }

            var userLeague = _worldState?.Leagues?.FirstOrDefault(l => l.Id == leagueId);
            if (userLeague?.TeamIds == null || !userLeague.TeamIds.Contains(userTeamId))
            {
                Debug.LogWarning("[ContinueLeagueSimulationCommand] LeagueId does not match user league.");
                return;
            }

            _range = SimulationRange.FromRequest(request);
            Debug.Log($"[ContinueLeagueSimulationCommand] Starting simulation leagueId={leagueId} schedules={_seasonState.LeagueSchedules.Count}");
            if (_simulationState != null)
            {
                _simulationState.LeagueSimulationInProgress = true;
            }

            try
            {
                foreach (var schedule in _seasonState.LeagueSchedules)
                {
                    if (!string.IsNullOrWhiteSpace(leagueId) && schedule.LeagueId != leagueId)
                    {
                        continue;
                    }

                    var total = CountPendingMatches(schedule, _range);
                    BeginLeagueProgress(schedule?.LeagueId, total);

                    var league = _worldState?.Leagues?.FirstOrDefault(l => l.Id == schedule.LeagueId);
                    if (!await SimulateLeagueAsync(league, schedule))
                    {
                        SaveSeasonState();
                        return;
                    }
                }

                SaveSeasonState();
            }
            finally
            {
                if (_simulationState != null)
                {
                    _simulationState.LeagueSimulationInProgress = false;
                }

                _range = null;
            }
        }

        private async Task<bool> SimulateLeagueAsync(League league, LeagueSchedule schedule)
        {
            if (HasConstraints())
            {
                Debug.LogWarning("[ContinueLeagueSimulationCommand] Simulation paused due to constraints.");
                return false;
            }

            if (!await SimulateRoundRobinAsync(league, schedule))
            {
                return false;
            }

            if (league != null)
            {
                _seasonProgressionService.TryGenerateQualifiers(league, schedule);
            }
            if (!await SimulateQualifiersAsync(schedule))
            {
                return false;
            }

            if (schedule.Qualifiers?.Final?.Status == MatchStatus.Completed)
            {
                schedule.ChampoinTeamId = schedule.Qualifiers.Final.WinnerTeamId;
            }

            return !HasConstraints();
        }
    }
}
