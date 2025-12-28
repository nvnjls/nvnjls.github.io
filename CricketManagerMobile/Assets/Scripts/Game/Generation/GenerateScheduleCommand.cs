using System.Collections.Generic;
using System.Linq;
using CORE.DI;
using CORE.FileIO;
using CricketSim.Model;
using CustomEvents;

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
        [Inject] private UserDataModel _userData;
        [Inject] private SimulateLeagueBetweenEvent _simulateLeagueBetweenEvent;
        [Inject] private SimulateOtherLeaguesEvent _simulateOtherLeaguesEvent;

        public void Execute(WorldState state)
        {
            if (state == null)
            {
                UnityEngine.Debug.LogWarning("[GenerateScheduleCommand] Missing world state payload.");
                return;
            }

            if (_scheduleGenerator == null || _seasonState == null || _seasonProgressionService == null || _userData == null)
            {
                UnityEngine.Debug.LogError($"[GenerateScheduleCommand] Missing dependencies. ScheduleGenerationService={_scheduleGenerator != null}, SeasonState={_seasonState != null}, SeasonProgressionService={_seasonProgressionService != null}, UserData={_userData != null}");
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

            DispatchAutoSimulation(state, schedules);
        }

        private void DispatchAutoSimulation(WorldState state, List<LeagueSchedule> schedules)
        {
            _simulateOtherLeaguesEvent?.Dispatch();

            if (_simulateLeagueBetweenEvent == null || state == null || schedules == null)
            {
                return;
            }

            var userTeamId = _userData.SelectedTeamId;
            if (string.IsNullOrWhiteSpace(userTeamId))
            {
                return;
            }

            var userLeague = state.Leagues?.FirstOrDefault(l => l.TeamIds != null && l.TeamIds.Contains(userTeamId));
            if (userLeague == null)
            {
                return;
            }

            var schedule = schedules.FirstOrDefault(s => s.LeagueId == userLeague.Id);
            if (schedule == null)
            {
                return;
            }

            MatchDetails firstMatch = null;
            MatchDetails firstUserMatch = null;
            foreach (var match in GetOrderedMatches(schedule))
            {
                if (match == null)
                {
                    continue;
                }

                if (firstMatch == null)
                {
                    firstMatch = match;
                }
                if (firstUserMatch == null && (match.TeamAId == userTeamId || match.TeamBId == userTeamId))
                {
                    firstUserMatch = match;
                    break;
                }
            }

            if (firstUserMatch == null)
            {
                return;
            }

            if (firstMatch != null && firstMatch.MatchId == firstUserMatch.MatchId)
            {
                return;
            }

            _simulateLeagueBetweenEvent.Dispatch(new SimulateBetweenRequest
            {
                LeagueId = userLeague.Id,
                FromMatchId = null,
                ToMatchId = firstUserMatch.MatchId
            });
        }

        private IEnumerable<MatchDetails> GetOrderedMatches(LeagueSchedule schedule)
        {
            if (schedule?.Rounds != null)
            {
                foreach (var round in schedule.Rounds.OrderBy(r => r.RoundNumber))
                {
                    if (round?.Matches == null)
                    {
                        continue;
                    }

                    foreach (var match in round.Matches)
                    {
                        yield return match;
                    }
                }
            }

            if (schedule?.Qualifiers == null)
            {
                yield break;
            }

            yield return schedule.Qualifiers.Qualifier1;
            yield return schedule.Qualifiers.Eliminator;
            yield return schedule.Qualifiers.Qualifier2;
            yield return schedule.Qualifiers.Final;
        }
    }
}
