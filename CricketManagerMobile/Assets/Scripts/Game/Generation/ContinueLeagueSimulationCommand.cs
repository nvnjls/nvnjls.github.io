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
    public partial class ContinueLeagueSimulationCommand : ICommandAsync<string>
    {
        [Inject] private SeasonState _seasonState;
        [Inject] private WorldState _worldState;
        [Inject] private UserDataModel _userData;
        [Inject] private SeasonProgressionService _seasonProgressionService;
        [Inject] private StartMatchSimulationEvent _startMatchSimulationEvent;
        [Inject] private LeagueSimulationProgressEvent _leagueSimulationProgressEvent;
        [Inject] private SimulationState _simulationState;

        public async Task ExecuteAsync(string leagueId)
        {
            if (_seasonState == null || _seasonProgressionService == null || _startMatchSimulationEvent == null)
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

            Debug.Log($"[ContinueLeagueSimulationCommand] Starting simulation leagueId={leagueId ?? "<all>"} schedules={_seasonState.LeagueSchedules.Count}");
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

                    var total = CountPendingMatches(schedule);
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
            }
        }

        private async Task<bool> SimulateLeagueAsync(League league, LeagueSchedule schedule)
        {
            if (HasConstraints())
            {
                Debug.LogWarning("[ContinueLeagueSimulationCommand] Simulation paused due to constraints.");
                return false;
            }

            if (!await SimulateRoundRobinAsync(schedule))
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
