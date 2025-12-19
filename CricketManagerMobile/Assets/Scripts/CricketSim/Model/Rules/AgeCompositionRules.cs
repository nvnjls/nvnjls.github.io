using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class AgeCompositionRules
    {
        public List<AgeBandDefinition> AgeBands { get; set; }
        public Dictionary<string, AgeTierRules> Tiers { get; set; }
    }
}
