using CORE.DI;
using CORE.FileIO;
using CricketSim.Model;
using System.Linq;

namespace Game.Generation
{
    /// <summary>
    /// Generates round-robin schedules for every league in the world state.
    /// </summary>
    public class GenerateScheduleCommand : ICommand<WorldState>
    {
        [Inject] private ScheduleGenerationService _scheduleGenerator;
        [Inject] private SeasonProgressionService _seasonProgressionService;
        [Inject] private SeasonState _seasonState;

        public void Execute(WorldState state)
        {
            if (state == null)
            {
                UnityEngine.Debug.LogWarning("[GenerateScheduleCommand] Missing world state payload.");
                return;
            }

            if (_scheduleGenerator == null || _seasonState == null || _seasonProgressionService == null)
            {
                UnityEngine.Debug.LogError($"[GenerateScheduleCommand] Missing dependencies. ScheduleGenerationService={_scheduleGenerator != null}, SeasonState={_seasonState != null}, SeasonProgressionService={_seasonProgressionService != null}");
                return;
            }

            var schedules = _scheduleGenerator.GenerateRoundRobinSchedules(state);
            var seasonNumber = state.World?.GetCurrentSeason() ?? 0;
            _seasonState.SeasonNumber = seasonNumber;
            _seasonState.LeagueSchedules = schedules;

            foreach (var league in state.Leagues ?? Enumerable.Empty<League>())
            {
                var schedule = schedules.FirstOrDefault(s => s.LeagueId == league.Id);
                if (schedule == null)
                {
                    continue;
                }

                _seasonProgressionService.TryGenerateQualifiers(league, schedule);
            }

            LocalDataIO.Save(_seasonState, "Json/System", "SeasonState");
            UnityEngine.Debug.Log($"[GenerateScheduleCommand] Generated schedules for {schedules.Count} leagues for season {seasonNumber}.");
        }
    }
}
