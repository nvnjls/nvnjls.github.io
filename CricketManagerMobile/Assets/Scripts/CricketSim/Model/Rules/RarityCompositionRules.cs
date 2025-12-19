using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RarityCompositionRules
    {
        public Dictionary<string, RarityTierRules> Tiers { get; set; }
        public RarityGuarantees Guarantees { get; set; }
    }
}
