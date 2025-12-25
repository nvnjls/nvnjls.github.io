using System.Linq;
using CORE.DI;
using CORE.FileIO;
using CricketSim.Model;
using CustomEvents;
using UnityEngine;

namespace Game.Generation
{
    /// <summary>
    /// Orchestrates season advancement, schedule generation, and league simulation.
    /// </summary>
    public partial class AdvanceGameCommand : ICommand
    {
        [Inject] private WorldState _worldState;
        [Inject] private SeasonState _seasonState;
        [Inject] private SeasonProgressionService _seasonProgressionService;
        [Inject] private GenerateScheduleEvent _generateScheduleEvent;
        [Inject] private ContinueLeagueSimulationEvent _continueLeagueSimulationEvent;

        public void Execute()
        {
            if (_worldState == null || _seasonState == null || _seasonProgressionService == null || _generateScheduleEvent == null || _continueLeagueSimulationEvent == null)
            {
                Debug.LogError("[AdvanceGameCommand] Missing dependencies.");
                return;
            }

            if (_worldState.World == null)
            {
                Debug.LogWarning("[AdvanceGameCommand] World state is missing.");
                return;
            }

            var currentSeason = _worldState.World.GetCurrentSeason();
            if (!HasSchedulesForSeason(currentSeason))
            {
                _generateScheduleEvent.Dispatch(_worldState);
                _continueLeagueSimulationEvent.Dispatch(null);
                return;
            }

            if (!IsSeasonComplete(_seasonState.LeagueSchedules))
            {
                _continueLeagueSimulationEvent.Dispatch(null);
                return;
            }

            ApplyPromotionsRelegations();
            AdvanceWorldSeason();
            _seasonState.SeasonNumber = _worldState.World.GetCurrentSeason();
            _generateScheduleEvent.Dispatch(_worldState);
            _continueLeagueSimulationEvent.Dispatch(null);
        }

        private bool HasSchedulesForSeason(int season)
        {
            return _seasonState.LeagueSchedules != null &&
                   _seasonState.LeagueSchedules.Count > 0 &&
                   _seasonState.SeasonNumber == season;
        }

        private bool IsSeasonComplete(System.Collections.Generic.List<LeagueSchedule> schedules)
        {
            if (schedules == null || schedules.Count == 0)
            {
                return false;
            }

            return schedules.All(s => !string.IsNullOrWhiteSpace(s?.ChampoinTeamId));
        }

        private void AdvanceWorldSeason()
        {
            var currentDate = _worldState.World.CurrentDate;
            if (currentDate == default && _worldState.World.WorldStartDate != default)
            {
                currentDate = _worldState.World.WorldStartDate;
            }

            _worldState.World.CurrentDate = currentDate.AddYears(1);
            LocalDataIO.Save(_worldState, "Json/System", "WorldState");
        }
    }
}
