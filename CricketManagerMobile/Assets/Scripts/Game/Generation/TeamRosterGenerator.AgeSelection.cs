using System;
using System.Collections.Generic;
using System.Linq;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public partial class TeamRosterGenerator
    {
        private AgeTargets BuildAgeTargets(CricketLeagues tier)
        {
            var result = new AgeTargets();
            if (_teamRules.RosterRules.AgeComposition?.Tiers != null &&
                _teamRules.RosterRules.AgeComposition.Tiers.TryGetValue(tier.ToString(), out var tierRules))
            {
                foreach (var kvp in tierRules.Targets)
                {
                    var bandRule = ResolveAgeBandRule(kvp.Key);
                    bandRule.Target = kvp.Value;
                    bandRule.Min = GetFromDict(tierRules.Min, kvp.Key, 0);
                    bandRule.Max = GetFromDict(tierRules.Max, kvp.Key, int.MaxValue);
                    result.Bands[kvp.Key] = bandRule;
                }
            }

            foreach (var band in _ageBands.Keys)
            {
                if (!result.Bands.ContainsKey(band))
                {
                    result.Bands[band] = ResolveAgeBandRule(band);
                }
            }

            return result;
        }

        private string PickAgeBand(AgeTargets targets, RosterCounters counters)
        {
            var available = targets.Bands
                .Select(kvp => new
                {
                    BandId = kvp.Key,
                    Target = kvp.Value.Target,
                    Count = GetCount(counters.AgeBandCounts, kvp.Key),
                    Max = kvp.Value.Max
                })
                .Where(x => x.Count < x.Max)
                .ToList();

            if (available.Count == 0)
            {
                return targets.Bands.Keys.FirstOrDefault() ?? "Prime";
            }

            var deficit = available.Where(x => x.Count < x.Target).OrderByDescending(x => x.Target - x.Count).ToList();
            if (deficit.Count > 0)
            {
                return deficit.First().BandId;
            }

            return available[_rng.Next(0, available.Count)].BandId;
        }

        private int PickExactAge(string ageBandId)
        {
            if (!_ageBands.TryGetValue(ageBandId, out var band))
            {
                return NextInclusive(_rng, _playerRules.AgeRules.InitialWorldFill.Min, _playerRules.AgeRules.InitialWorldFill.Max);
            }

            var buckets = _playerRules.AgeRules.InitialWorldFill?.BucketDistribution;
            if (buckets == null || buckets.Count == 0)
            {
                return NextInclusive(_rng, band.MinAge, band.MaxAge);
            }

            var weighted = new List<(int min, int max, float weight)>();
            foreach (var bucket in buckets)
            {
                var min = Math.Max(bucket.AgeMin, band.MinAge);
                var max = Math.Min(bucket.AgeMax, band.MaxAge);
                if (min > max) continue;
                weighted.Add((min, max, (float)bucket.Weight));
            }

            if (weighted.Count == 0)
            {
                return NextInclusive(_rng, band.MinAge, band.MaxAge);
            }

            var total = weighted.Sum(w => w.weight);
            var pick = _rng.NextDouble(0, total);
            foreach (var item in weighted)
            {
                pick -= item.weight;
                if (pick <= 0)
                {
                    return NextInclusive(_rng, item.min, item.max);
                }
            }

            var last = weighted.Last();
            return NextInclusive(_rng, last.min, last.max);
        }

        private bool HasAgeDeficit(RosterCounters counters, AgeTargets targets) =>
            targets.Bands.Any(kvp => GetCount(counters.AgeBandCounts, kvp.Key) < kvp.Value.Target);

        private class AgeTargets
        {
            public Dictionary<string, AgeBandRule> Bands { get; } = new Dictionary<string, AgeBandRule>();
        }
    }
}
