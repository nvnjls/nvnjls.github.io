using System;
using System.Collections.Generic;
using System.Linq;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public partial class TeamRosterGenerator
    {
        private void LogValidationReport(Team team, CricketLeagues tier, List<Player> players, RosterCounters counters, RarityTargets rarityTargets, AgeTargets ageTargets)
        {
            var roleReport = string.Join(", ", _roleTargets.Select(kvp =>
            {
                var count = GetCount(counters.RoleCounts, kvp.Key);
                return $"{kvp.Key}:{count} (min {kvp.Value.Min}/pref {kvp.Value.Preferred}/max {kvp.Value.Max})";
            }));

            var rarityReport = string.Join(", ", rarityTargets.Targets.Select(kvp =>
            {
                var count = GetCount(counters.RarityCounts, kvp.Key);
                var cap = GetFromDict(rarityTargets.Caps, kvp.Key, int.MaxValue);
                return $"{kvp.Key}:{count} (target {kvp.Value}, cap {cap})";
            }));

            var ageReport = string.Join(", ", ageTargets.Bands.Select(kvp =>
            {
                var count = GetCount(counters.AgeBandCounts, kvp.Key);
                return $"{kvp.Key}:{count} (target {kvp.Value.Target}, min {kvp.Value.Min}, max {kvp.Value.Max})";
            }));

            var overallAvg = players.Count > 0 ? players.Average(ComputeOverall) : 0;
            var overallMin = players.Count > 0 ? players.Min(p => ComputeOverall(p)) : 0;
            var overallMax = players.Count > 0 ? players.Max(p => ComputeOverall(p)) : 0;

            UnityEngine.Debug.Log($"[TeamRosterGenerator] Team={team.Id}, Tier={tier}, Size={players.Count}, Roles=[{roleReport}], Rarity=[{rarityReport}], AgeBands=[{ageReport}], Overall avg {overallAvg:F1} min {overallMin} max {overallMax}");

            if (tier == CricketLeagues.Premier)
            {
                var rarityBreakdown = string.Join(", ", counters.RarityCounts.OrderBy(k => k.Key).Select(kvp => $"{kvp.Key}:{kvp.Value}"));
                UnityEngine.Debug.Log($"[TeamRosterGenerator][PremierValidation] Team={team.Id}, Overall avg {overallAvg:F1} min {overallMin} max {overallMax}, RarityBreakdown=[{rarityBreakdown}]");
            }
        }

        private int ComputeOverall(Specialization role, int batting, int bowling, int fielding)
        {
            if (_playerRules.SkillRules?.RoleStatRules?.OverallRatingFormula != null &&
                _playerRules.SkillRules.RoleStatRules.OverallRatingFormula.TryGetValue(role, out var weights))
            {
                var total = (weights.Batting * batting) + (weights.Bowling * bowling) + (weights.Fielding * fielding);
                return (int)Math.Round(total, MidpointRounding.AwayFromZero);
            }

            return (batting + bowling + fielding) / 3;
        }

        private int ComputeOverall(Player player)
        {
            if (player == null) return 0;
            return ComputeOverall(player.Specialization, player.BattingRating, player.BowlingRating, player.FieldingRating);
        }
    }
}
