using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class InitialFansRules
    {
        public string Mode { get; set; }
        public Dictionary<string, FanRangeRules> ByTier { get; set; }
    }
}
