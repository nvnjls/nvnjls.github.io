using System;
using System.Collections.Generic;
using System.Linq;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public partial class TeamRosterGenerator
    {
        private Dictionary<Specialization, RoleTarget> BuildRoleTargets()
        {
            var comp = _teamRules.RosterRules.Composition;
            return new Dictionary<Specialization, RoleTarget>
            {
                { Specialization.WicketKeeper, new RoleTarget(comp.WicketKeepers.Min, comp.WicketKeepers.Preferred, comp.WicketKeepers.Max) },
                { Specialization.BatsMan, new RoleTarget(comp.SpecialistBatsmen.Min, comp.SpecialistBatsmen.Preferred, comp.SpecialistBatsmen.Max) },
                { Specialization.Bowler, new RoleTarget(comp.SpecialistBowlers.Min, comp.SpecialistBowlers.Preferred, comp.SpecialistBowlers.Max) },
                { Specialization.AllRounder, new RoleTarget(comp.AllRounders.Min, comp.AllRounders.Preferred, comp.AllRounders.Max) }
            };
        }

        private Specialization PickRoleMinDeficit(RosterCounters counters)
        {
            var candidate = _roleTargets
                .Select(kvp => new
                {
                    Role = kvp.Key,
                    Deficit = Math.Max(0, kvp.Value.Min - GetCount(counters.RoleCounts, kvp.Key)),
                    Count = GetCount(counters.RoleCounts, kvp.Key),
                    Cap = kvp.Value.Max
                })
                .Where(x => x.Deficit > 0 && x.Count < x.Cap)
                .OrderByDescending(x => x.Deficit)
                .ThenBy(x => x.Count)
                .FirstOrDefault();

            return candidate?.Role ?? PickRoleWithCapacity(counters);
        }

        private Specialization PickRoleWithCapacity(RosterCounters counters)
        {
            var ordered = _roleTargets
                .Select(kvp => new
                {
                    Role = kvp.Key,
                    Count = GetCount(counters.RoleCounts, kvp.Key),
                    Preferred = kvp.Value.Preferred,
                    Max = kvp.Value.Max
                })
                .Where(x => x.Count < x.Max)
                .OrderBy(x => x.Count < x.Preferred ? 0 : 1)
                .ThenBy(x => x.Count)
                .ToList();

            return ordered.Count > 0 ? ordered[_rng.Next(0, ordered.Count)].Role : _roleTargets.Keys.First();
        }

        private Specialization PickRoleForFill(RosterCounters counters) => PickRoleWithCapacity(counters);

        private bool HasRoleMinDeficit(RosterCounters counters) => _roleTargets.Any(kvp => GetCount(counters.RoleCounts, kvp.Key) < kvp.Value.Min);

        private class RoleTarget
        {
            public RoleTarget(int min, int preferred, int max)
            {
                Min = min;
                Preferred = preferred;
                Max = max;
            }

            public int Min;
            public int Preferred;
            public int Max;
        }
    }
}
