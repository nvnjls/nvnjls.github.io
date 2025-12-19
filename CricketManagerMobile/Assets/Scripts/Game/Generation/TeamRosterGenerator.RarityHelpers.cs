using System;
using System.Collections.Generic;
using System.Linq;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public partial class TeamRosterGenerator
    {
        private RarityTargets BuildRarityTargets(CricketLeagues tier)
        {
            var result = new RarityTargets();
            var rarities = Enum.GetValues(typeof(Rarity)).Cast<Rarity>();
            foreach (var rarity in rarities)
            {
                result.Targets[rarity] = 0;
            }

            var rules = _teamRules.RosterRules.RarityComposition;
            if (rules?.Tiers != null && rules.Tiers.TryGetValue(tier.ToString(), out var tierRules))
            {
                foreach (var kvp in tierRules.Targets)
                {
                    result.Targets[kvp.Key] = kvp.Value;
                }

                if (tierRules.Caps != null)
                {
                    foreach (var kvp in tierRules.Caps)
                    {
                        result.Caps[kvp.Key] = kvp.Value;
                    }
                }
            }

            return result;
        }

        private Rarity PickRarity(RarityTargets targets, RosterCounters counters)
        {
            var available = targets.Targets.Keys
                .Select(r => new
                {
                    Rarity = r,
                    Count = GetCount(counters.RarityCounts, r),
                    Target = GetFromDict(targets.Targets, r, 0),
                    Cap = GetFromDict(targets.Caps, r, int.MaxValue)
                })
                .Where(x => x.Count < x.Cap)
                .ToList();

            if (available.Count == 0)
            {
                return targets.Targets.Keys.FirstOrDefault();
            }

            var deficit = available.Where(x => x.Count < x.Target).OrderByDescending(x => x.Target - x.Count).ToList();
            if (deficit.Count > 0)
            {
                return deficit.First().Rarity;
            }

            return available[_rng.Next(0, available.Count)].Rarity;
        }

        private bool HasRarityDeficit(RosterCounters counters, RarityTargets targets) =>
            targets.Targets.Any(kvp => GetCount(counters.RarityCounts, kvp.Key) < kvp.Value && GetCount(counters.RarityCounts, kvp.Key) < GetFromDict(targets.Caps, kvp.Key, int.MaxValue));

        private class RarityTargets
        {
            public Dictionary<Rarity, int> Targets { get; } = new Dictionary<Rarity, int>();
            public Dictionary<Rarity, int> Caps { get; } = new Dictionary<Rarity, int>();
        }
    }
}
