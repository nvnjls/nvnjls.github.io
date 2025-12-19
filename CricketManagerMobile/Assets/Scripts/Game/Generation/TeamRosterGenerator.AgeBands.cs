using System.Collections.Generic;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public partial class TeamRosterGenerator
    {
        private Dictionary<string, AgeBandRule> BuildAgeBands()
        {
            var dict = new Dictionary<string, AgeBandRule>();
            var bands = _teamRules?.RosterRules?.AgeComposition?.AgeBands;
            if (bands != null)
            {
                foreach (var band in bands)
                {
                    dict[band.Id] = new AgeBandRule
                    {
                        Id = band.Id,
                        MinAge = band.Min,
                        MaxAge = band.Max
                    };
                }
            }

            return dict;
        }

        private AgeBandRule ResolveAgeBandRule(string id)
        {
            if (_ageBands.TryGetValue(id, out var rule))
            {
                return new AgeBandRule
                {
                    Id = rule.Id,
                    MinAge = rule.MinAge,
                    MaxAge = rule.MaxAge,
                    Target = rule.Target,
                    Min = rule.Min,
                    Max = rule.Max > 0 ? rule.Max : int.MaxValue
                };
            }

            return new AgeBandRule
            {
                Id = id,
                MinAge = _playerRules.AgeRules.InitialWorldFill.Min,
                MaxAge = _playerRules.AgeRules.InitialWorldFill.Max,
                Target = 0,
                Min = 0,
                Max = int.MaxValue
            };
        }

        private class AgeBandRule
        {
            public string Id;
            public int MinAge;
            public int MaxAge;
            public int Target;
            public int Min;
            public int Max = int.MaxValue;
        }
    }
}
