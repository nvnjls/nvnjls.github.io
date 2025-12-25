using System;
using System.Collections.Generic;
using System.Linq;
using CricketSim.Model;
using UnityEngine;

namespace Game.Generation
{
    public partial class AdvanceGameCommand
    {
        private void ApplyPromotionsRelegations()
        {
            if (_worldState?.Leagues == null || _seasonState?.LeagueSchedules == null)
            {
                return;
            }

            var tierOrdering = LoadTierOrdering();
            var scheduleByLeague = _seasonState.LeagueSchedules.ToDictionary(s => s.LeagueId);
            var leaguesByCountry = BuildLeagueMap();

            foreach (var kvp in leaguesByCountry)
            {
                var orderedLeagues = tierOrdering
                    .Select(tier => kvp.Value.FirstOrDefault(l => GetLeagueTier(l) == tier))
                    .Where(l => l != null)
                    .ToList();

                for (var i = 0; i < orderedLeagues.Count - 1; i++)
                {
                    var lower = orderedLeagues[i];
                    var higher = orderedLeagues[i + 1];
                    var seats = Math.Max(0, lower.NextLeagueSeats);
                    if (seats == 0)
                    {
                        continue;
                    }

                    if (!scheduleByLeague.TryGetValue(lower.Id, out var lowerSchedule) ||
                        !scheduleByLeague.TryGetValue(higher.Id, out var higherSchedule))
                    {
                        continue;
                    }

                    var promoted = GetTopTeams(lower, lowerSchedule, seats);
                    var relegated = GetBottomTeams(higher, higherSchedule, seats);
                    if (promoted.Count == 0 || relegated.Count == 0)
                    {
                        continue;
                    }

                    MoveTeams(lower, higher, promoted, relegated);
                }
            }
        }

        private List<string> GetTopTeams(League league, LeagueSchedule schedule, int count)
        {
            return GetOrderedTeamIds(league, schedule).Take(count).ToList();
        }

        private List<string> GetBottomTeams(League league, LeagueSchedule schedule, int count)
        {
            var ordered = GetOrderedTeamIds(league, schedule);
            return ordered.Skip(Math.Max(0, ordered.Count - count)).ToList();
        }

        private void MoveTeams(League lower, League higher, List<string> promoted, List<string> relegated)
        {
            if (lower?.TeamIds == null || higher?.TeamIds == null)
            {
                return;
            }

            foreach (var teamId in promoted)
            {
                lower.TeamIds.Remove(teamId);
            }

            foreach (var teamId in relegated)
            {
                higher.TeamIds.Remove(teamId);
            }

            higher.TeamIds.AddRange(promoted);
            lower.TeamIds.AddRange(relegated);

            lower.NumberOfTeams = lower.TeamIds.Count;
            higher.NumberOfTeams = higher.TeamIds.Count;

            Debug.Log($"[AdvanceGameCommand] Promoted teams to {higher.Name}: {string.Join(", ", promoted)}");
            Debug.Log($"[AdvanceGameCommand] Relegated teams to {lower.Name}: {string.Join(", ", relegated)}");
        }
    }
}
