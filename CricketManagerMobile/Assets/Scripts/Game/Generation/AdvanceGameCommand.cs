using System.Collections.Generic;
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
        [Inject] private UserDataModel _userData;
        [Inject] private SeasonProgressionService _seasonProgressionService;
        [Inject] private GenerateScheduleEvent _generateScheduleEvent;
        [Inject] private SimulateLeagueBetweenEvent _simulateLeagueBetweenEvent;

        public void Execute()
        {
            if (_worldState == null || _seasonState == null || _seasonProgressionService == null || _generateScheduleEvent == null || _simulateLeagueBetweenEvent == null || _userData == null)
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
                return;
            }

            if (!IsSeasonComplete(_seasonState.LeagueSchedules))
            {
                DispatchUserLeagueSimulationBetween();
                return;
            }

            ApplyPromotionsRelegations();
            AdvanceWorldSeason();
            _seasonState.SeasonNumber = _worldState.World.GetCurrentSeason();
            _generateScheduleEvent.Dispatch(_worldState);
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

        private void DispatchUserLeagueSimulationBetween()
        {
            var userTeamId = _userData.SelectedTeamId;
            if (string.IsNullOrWhiteSpace(userTeamId))
            {
                Debug.LogWarning("[AdvanceGameCommand] User team id missing.");
                return;
            }

            var league = _worldState.Leagues?.FirstOrDefault(l => l.TeamIds != null && l.TeamIds.Contains(userTeamId));
            if (league == null)
            {
                Debug.LogWarning("[AdvanceGameCommand] User league not found.");
                return;
            }

            var schedule = _seasonState.LeagueSchedules?.FirstOrDefault(s => s.LeagueId == league.Id);
            if (schedule == null)
            {
                Debug.LogWarning("[AdvanceGameCommand] User league schedule not found.");
                return;
            }

            string lastCompletedMatchId = null;
            string nextUserMatchId = null;
            foreach (var match in GetOrderedMatches(schedule))
            {
                if (match == null)
                {
                    continue;
                }

                if (match.Status == MatchStatus.Completed)
                {
                    lastCompletedMatchId = match.MatchId;
                    continue;
                }

                if (IsUserMatch(match, userTeamId))
                {
                    nextUserMatchId = match.MatchId;
                    break;
                }
            }

            if (nextUserMatchId == null && lastCompletedMatchId == null)
            {
                return;
            }

            _simulateLeagueBetweenEvent.Dispatch(new SimulateBetweenRequest
            {
                LeagueId = league.Id,
                FromMatchId = lastCompletedMatchId,
                ToMatchId = nextUserMatchId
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

        private bool IsUserMatch(MatchDetails match, string userTeamId)
        {
            return match != null &&
                   !string.IsNullOrWhiteSpace(userTeamId) &&
                   (match.TeamAId == userTeamId || match.TeamBId == userTeamId);
        }
    }
}
